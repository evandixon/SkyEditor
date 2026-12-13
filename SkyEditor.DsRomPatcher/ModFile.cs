using SkyEditor.DsRomPatcher.Analysis;
using SkyEditor.DsRomPatcher.FilePatchers;
using SkyEditor.IO.FileSystem;
using SkyEditor.Utilities.AsyncFor;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using VCDiff.Encoders;

namespace SkyEditor.DsRomPatcher
{
    public class ModFile
    {
        public static async Task BuildMod(string originalDirectory, IFileSystem originalFileSystem, string modifiedDirectory, IFileSystem modifiedFileSystem, string outputModFilename, IFileSystem outputFileSystem)
        {
            const bool supportsAdd = true;
            const bool supportsDelete = true;
            var modTempDir = outputFileSystem.GetTempDirectory();
            try
            {

                //IsBuildComplete = false;

                var modTempFiles = Path.Combine(modTempDir, "Files");
                var modTempTools = Path.Combine(modTempDir, "Tools");

                //var patchers = new List<FilePatcher>();
                var actions = new ModMetadata
                {
                    DependenciesBefore = [],// ModDependenciesBefore,
                    DependenciesAfter = [],// ModDependenciesAfter,
                    ID = "test",
                    Name = "test",
                    Version = "0.0.0",
                    Author = "test",
                    Description = "test",
                    UpdateUrl = "",
                    GameCode = "test"
                };

                //BuildProgress = 0;
                //BuildStatusMessage = My.Resources.Language.LoadingAnalzingFiles;

                // Find source files
                var sourceFiles = new Dictionary<string, byte[]>();
                foreach (var file in originalFileSystem.GetFiles(originalDirectory, "*", topDirectoryOnly: false))
                {
                    sourceFiles.Add(Path.GetRelativePath(originalDirectory, file).Replace('\\', '/'), Array.Empty<byte>());
                }

                // Find destination files
                var destFiles = new Dictionary<string, byte[]>();
                foreach (var file in modifiedFileSystem.GetFiles(modifiedDirectory, "*", topDirectoryOnly: false))
                {
                    destFiles.Add(Path.GetRelativePath(modifiedDirectory, file).Replace('\\', '/'), Array.Empty<byte>());
                }

                // Determine which files need hashing
                var hashToCalcSource = new List<string>();
                var hashToCalcDest = new List<string>();

                for (int i = 0; i < destFiles.Keys.Count; i++)
                {
                    var destFile = destFiles.Keys.ElementAt(i);
                    if (sourceFiles.ContainsKey(destFile))
                    {
                        hashToCalcSource.Add(destFile);
                        hashToCalcDest.Add(destFile);
                        //BuildProgress = (double)i / destFiles.Keys.Count;
                    }
                }

                //BuildProgress = 0;
                //BuildStatusMessage = My.Resources.Language.LoadingComputingHashes;

                var tasks = new List<Task>();
                int completed = 0;
                int total = hashToCalcSource.Count + hashToCalcDest.Count;

                foreach (var file in hashToCalcSource)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        using (var h = MD5.Create())
                        {
                            //BuildProgress = (double)completed / total;
                            using (var source = originalFileSystem.OpenFileReadOnly(Path.Combine(originalDirectory, file.TrimStart('\\'))))
                            {
                                sourceFiles[file] = h.ComputeHash(source);
                            }
                            Interlocked.Increment(ref completed);
                        }
                    }));
                }

                foreach (var file in hashToCalcDest)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        using (var h = MD5.Create())
                        {
                            //BuildProgress = (double)completed / total;
                            using (var dest = modifiedFileSystem.OpenFileReadOnly(Path.Combine(modifiedDirectory, file.TrimStart('\\'))))
                            {
                                destFiles[file] = h.ComputeHash(dest);
                            }
                            Interlocked.Increment(ref completed);
                        }
                    }));
                }

                await Task.WhenAll(tasks);

                //BuildProgress = 0;
                //BuildStatusMessage = My.Resources.Language.LoadingComparingFiles;

                foreach (var item in destFiles.Keys)
                {
                    bool existsSource = sourceFiles.ContainsKey(item);

                    if (existsSource)
                    {
                        if (!sourceFiles[item].SequenceEqual(destFiles[item]))
                        {
                            if (DictionaryContainsValue(sourceFiles, destFiles[item]))
                            {
                                var renameSource = sourceFiles
                                    .Where(s => s.Value.SequenceEqual(destFiles[item]))
                                    .Select(s => s.Key)
                                    .First();

                                actions.ToRename.Add(item, renameSource);
                            }
                            else
                            {
                                actions.ToUpdate.Add(item);
                            }
                        }
                    }
                    else
                    {
                        if (DictionaryContainsValue(sourceFiles, destFiles[item]))
                        {
                            var renameSource = sourceFiles
                                .Where(s => s.Value.SequenceEqual(destFiles[item]))
                                .Select(s => s.Key)
                                .First();

                            actions.ToRename.Add(item, renameSource);
                        }
                        else if (supportsAdd)
                        {
                            actions.ToAdd.Add(item);
                        }
                    }
                }

                if (supportsDelete)
                {
                    foreach (var item in sourceFiles.Keys)
                    {
                        if (!destFiles.ContainsKey(item))
                        {
                            actions.ToDelete.Add(item);
                        }
                    }
                }

                outputFileSystem.CreateDirectory(modTempDir);

                var modJson = JsonSerializer.Serialize(actions);
                File.WriteAllText(Path.Combine(modTempDir, "mod.json"), modJson);

                //BuildProgress = 0;
                //BuildStatusMessage = My.Resources.Language.LoadingGeneratingPatch;

                // Copy added files
                foreach (var item in actions.ToAdd)
                {
                    var itemTrimmed = item.Trim('\\');
                    var fileName = Path.Combine(modifiedDirectory, itemTrimmed);

                    var parentDir = Path.GetDirectoryName(Path.Combine(modTempFiles, itemTrimmed));
                    if (!string.IsNullOrEmpty(parentDir) && !outputFileSystem.DirectoryExists(parentDir))
                    {
                        outputFileSystem.CreateDirectory(parentDir);
                    }

                    using var sourceFile = modifiedFileSystem.OpenFileReadOnly(fileName);

                    var outputPath = Path.Combine(modTempFiles, item.TrimStart('\\'));
                    var outputDirectory = Path.GetDirectoryName(outputPath);
                    if (!string.IsNullOrEmpty(outputDirectory) && !outputFileSystem.DirectoryExists(outputDirectory))
                    {
                        outputFileSystem.CreateDirectory(outputDirectory);
                    }
                    using var outputFile = outputFileSystem.OpenFileWriteOnly(outputPath);
                    await sourceFile.CopyToAsync(outputFile);
                }

                var f = new AsyncFor();
                //f.ProgressChanged += (sender, e) => { BuildProgress = e.Progress; };

                await f.RunForEach(actions.ToUpdate, async (Item) =>
                {
                    var itemTrimmed = Item.Trim('\\');
                    bool patchMade = false;

                    var parentDir = Path.GetDirectoryName(Path.Combine(modTempFiles, itemTrimmed));
                    if (!string.IsNullOrEmpty(parentDir) && !outputFileSystem.DirectoryExists(parentDir))
                    {
                        outputFileSystem.CreateDirectory(parentDir);
                    }

                    //foreach (var patcher in CustomFilePatchers)
                    //{
                    //    var reg = new Regex(patcher.SerializableInfo.FilePath, RegexOptions.IgnoreCase);

                    //    if (reg.IsMatch(Item))
                    //    {
                    //        if (patcher != null && !patchers.Contains(patcher))
                    //        {
                    //            patchers.Add(patcher);
                    //        }

                    //        string oldF = Path.Combine(originalDirectory, itemTrimmed);
                    //        string newF = Path.Combine(modifiedDirectory, itemTrimmed);
                    //        string patchFile = Path.Combine(
                    //            modTempFiles,
                    //            itemTrimmed + "." + patcher.SerializableInfo.PatchExtension.Trim('*').Trim('.'));

                    //        await ProcessHelper.RunProgram(
                    //            patcher.GetCreatePatchProgramPath,
                    //            string.Format(patcher.SerializableInfo.CreatePatchArguments, oldF, newF, patchFile)
                    //        ).ConfigureAwait(false);

                    //        patchMade = true;
                    //        break;
                    //    }
                    //}

                    if (!patchMade)
                    {
                        string oldFilePath = Path.Combine(originalDirectory, itemTrimmed);
                        string newFilePath = Path.Combine(modifiedDirectory, itemTrimmed);
                        string deltaFilePath = Path.Combine(modTempFiles, itemTrimmed + ".xdelta");

                        using var oldFileData = originalFileSystem.OpenFileReadOnly(oldFilePath);
                        using var newFileData = modifiedFileSystem.OpenFileReadOnly(newFilePath);
                        using var deltaFile = File.OpenWrite(deltaFilePath);
                        using var vcEncoder = new VcEncoder(oldFileData, newFileData, deltaFile);
                        await vcEncoder.EncodeAsync();
                    }
                });

                if (!outputFileSystem.DirectoryExists(modTempTools))
                {
                    outputFileSystem.CreateDirectory(modTempTools);
                }

                //foreach (var item in patchers)
                //{
                //    item?.CopyToolsToDirectory(modTempTools);
                //}

                //FilePatcher.SerializePatherListToFile(
                //    patchers,
                //    Path.Combine(modTempTools, "patchers.json"),
                //    provider);

                if (File.Exists(outputModFilename))
                {
                    File.Delete(outputModFilename);
                }

                ZipFile.CreateFromDirectory(modTempDir, outputModFilename, CompressionLevel.SmallestSize, false);
                //_modTempDir = null;

                //BuildProgress = 1;
                //BuildStatusMessage = My.Resources.Language.Complete;
                //IsBuildComplete = true;
            }
            finally
            {
                if (outputFileSystem.DirectoryExists(modTempDir))
                {
                    outputFileSystem.DeleteDirectory(modTempDir);
                }
            }
        }

        private static bool DictionaryContainsValue(Dictionary<string, byte[]> dictionary, byte[] value)
        {
            return dictionary.Values.Any(v => v.SequenceEqual(value));
        }

        public static async Task<ModFile> Load(string directory, IReadOnlyFileSystem fileSystem)
        {
            var modMetadataJson = await fileSystem.ReadAllTextAsync(Path.Combine(directory, "mod.json")).ConfigureAwait(false);
            var modMetadata = JsonSerializer.Deserialize<ModMetadata>(modMetadataJson);
            if (modMetadata == null)
            {
                throw new ArgumentException("Could not load mod.json from directory. Got null after deserialization");
            }

            // Load patchers.json
            var toolsDir = Path.Combine(directory, "Tools");
            var patchersPath = Path.Combine(toolsDir, "patchers.json");
            var modLevelPatchers = new List<IFilePatcher>();
            //if (fileSystem.FileExists(patchersPath))
            //{
            //    modLevelPatchers = FilePatcher.DeserializePatcherList(patchersPath, toolsDir);
            //}

            var modFile = new ModFile(modMetadata, modLevelPatchers, directory, fileSystem);
            return modFile;
        }

        private ModFile(ModMetadata modMetadata, List<IFilePatcher> modLevelPatchers, string directory, IReadOnlyFileSystem fileSystem)
        {
            var provider = new PhysicalFileSystem();
            ModDetails = modMetadata;
            ID = ModDetails.ID;
            Name = ModDetails.Name;
            Patched = false;
            Directory = directory;
            FileSystem = fileSystem;
            ModLevelPatchers = modLevelPatchers;
        }

        private readonly bool tempFileInMemory = true;

        public ModMetadata ModDetails { get; set; }
        public string? ID { get; set; }
        public string? Name { get; set; }
        public bool Patched { get; set; }
        private string Directory { get; set; }
        private IReadOnlyFileSystem FileSystem { get; set; }
        public List<IFilePatcher> ModLevelPatchers { get; set; }

        private string FilesPath =>
            Path.Combine(Directory, "Files");

        public ModAnalysisResult AnalyzeMod(
            string romDirectory, IFileSystem romFileSystem,
            List<IFilePatcher> patchers)
        {
            var modResult = new ModAnalysisResult();
            var xdeltaPatcher = new VcDiffFilePatcher();

            if (ModDetails.ToUpdate != null)
            {
                foreach (var file in ModDetails.ToUpdate)
                {
                    var fileTrimmed = file.TrimStart('\\');

                    if (romFileSystem.FileExists(Path.Combine(romDirectory, fileTrimmed)))
                    {
                        var fileResults = new FilePatchAnalysisResult
                        {
                            SourceFile = fileTrimmed
                        };

                        var fileDirectory = Path.GetDirectoryName(Path.Combine(FilesPath, fileTrimmed));
                        if (fileDirectory == null)
                        {
                            throw new InvalidOperationException($"Could not get directory for '{Path.Combine(FilesPath, fileTrimmed)}'");
                        }
                        var patches = FileSystem.GetFiles(
                            fileDirectory,
                            Path.GetFileName(fileTrimmed) + "*",
                            topDirectoryOnly: true);

                        foreach (var patchFile in patches)
                        {
                            var relativePath = Path.GetRelativePath(FilesPath.TrimStart('/'), patchFile);

                            var possiblePatchers = new List<IFilePatcher>();
                            IFilePatcher? chosenPatcher = null;

                            // Pack-level patchers
                            foreach (var p in patchers)
                            {
                                if (p.SupportsFilePath(patchFile))
                                {
                                    possiblePatchers.Add(p);
                                }
                            }

                            // Mod-level patchers
                            if (ModLevelPatchers != null)
                            {
                                foreach (var p in ModLevelPatchers)
                                {
                                    if (p.SupportsFilePath(patchFile))
                                    {
                                        possiblePatchers.Add(p);
                                    }
                                }
                            }

                            if (possiblePatchers.Count == 0)
                            {
                                if (Path.GetExtension(patchFile) == ".xdelta")
                                {
                                    chosenPatcher = xdeltaPatcher;
                                }
                            }
                            else
                            {
                                chosenPatcher = possiblePatchers.First();
                            }

                            if (chosenPatcher != null)
                            {
                                fileResults.Patches.Add(relativePath, chosenPatcher);
                            }
                            else
                            {
                                fileResults.MissingPatchers.Add(relativePath);
                            }
                        }

                        modResult.Files.Add(fileResults);
                    }
                }
            }

            return modResult;
        }

        public async Task<List<string>> ApplyPatch(
            string tempDirectory,
            string romDirectory, IFileSystem romFileSystem,
            List<IFilePatcher> patchers)
        {
            var filesModified = new List<string>();
            var analysis = AnalyzeMod(romDirectory, romFileSystem, patchers);

            var renameTemp = Path.Combine(FilesPath, "dsrompatcher-renametemp");

            if (ModDetails.ToAdd != null)
            {
                foreach (var file in ModDetails.ToAdd)
                {
                    using var sourceFile = FileSystem.OpenFileReadOnly(Path.Combine(Directory, "Files", file.Trim('\\')));
                    using var outputFile = romFileSystem.OpenFileWriteOnly(Path.Combine(romDirectory, file.Trim('\\')));
                    outputFile.SetLength(0);
                    await sourceFile.CopyToAsync(outputFile);
                }
            }

            if (ModDetails.ToUpdate != null)
            {
                foreach (var fileAnalysis in analysis.Files)
                {
                    var sourceFile = fileAnalysis.SourceFile;
                    if (string.IsNullOrEmpty(sourceFile))
                    {
                        continue;
                    }
                    filesModified.Add(sourceFile);

                    foreach (var patch in fileAnalysis.Patches)
                    {
                        var patchFile = Path.Combine(FilesPath, patch.Key);
                        var patcher = patch.Value;
                        var tempFilename = Path.Combine(tempDirectory, "tempFile");

                        using var inputFile = romFileSystem.OpenFile(Path.Combine(romDirectory, sourceFile));
                        using var deltaFileZipped = FileSystem.OpenFileReadOnly(patchFile);
                        using var deltaFile = new MemoryStream();
                        await deltaFileZipped.CopyToAsync(deltaFile); // Turn the stream into something more seekable and supported
                        deltaFile.Position = 0;
                        using Stream tempFile = tempFileInMemory ? new MemoryStream() : File.OpenWrite(tempFilename);

                        await patch.Value.ApplyPatch(inputFile, deltaFile, tempFile).ConfigureAwait(false);

                        tempFile.Seek(0, SeekOrigin.Begin);
                        inputFile.Seek(0, SeekOrigin.Begin);
                        inputFile.SetLength(0);
                        await tempFile.CopyToAsync(inputFile).ConfigureAwait(false);
                    }
                }
            }

            if (ModDetails.ToRename != null)
            {
                if (!romFileSystem.DirectoryExists(renameTemp))
                {
                    romFileSystem.CreateDirectory(renameTemp);
                }

                foreach (var file in ModDetails.ToRename)
                {
                    using var sourceFile = romFileSystem.OpenFileReadOnly(Path.Combine(romDirectory, file.Key.Trim('\\')));
                    using var outputFile = romFileSystem.OpenFile(Path.Combine(romDirectory, renameTemp, file.Key.Trim('\\')));
                    outputFile.SetLength(0);
                    await sourceFile.CopyToAsync(outputFile);
                }

                foreach (var file in ModDetails.ToRename)
                {
                    using var sourceFile = romFileSystem.OpenFileReadOnly(Path.Combine(romDirectory, renameTemp, file.Key.Trim('\\')));
                    using var outputFile = romFileSystem.OpenFile(Path.Combine(romDirectory, file.Key.Trim('\\')));
                    outputFile.SetLength(0);
                    await sourceFile.CopyToAsync(outputFile);
                }
            }

            if (ModDetails.ToDelete != null)
            {
                foreach (var file in ModDetails.ToDelete)
                {
                    var fullPath = Path.Combine(romDirectory, file.Trim('\\'));
                    if (romFileSystem.FileExists(fullPath))
                    {
                        romFileSystem.DeleteFile(fullPath);
                    }
                }
            }

            if (romFileSystem.DirectoryExists(renameTemp))
            {
                romFileSystem.DeleteDirectory(renameTemp);
            }

            Patched = true;

            return filesModified;
        }

        public static async Task<List<string>> ApplyPatch(
            List<ModFile> mods,
            ModFile modFile,
            string tempDirectory,
            string romDirectory, IFileSystem romFileSystem,
            List<IFilePatcher> patchers)
        {
            if (!modFile.Patched)
            {
                var filesModified = new List<string>();

                if (modFile.ModDetails.DependenciesBefore != null)
                {
                    foreach (var item in modFile.ModDetails.DependenciesBefore)
                    {
                        var q = mods.Where(m =>
                            m.ID == item &&
                            !string.IsNullOrEmpty(m.ID));

                        foreach (var d in q)
                        {
                            filesModified.AddRange(await ApplyPatch(
                                mods, d,
                                tempDirectory, romDirectory, romFileSystem, patchers));
                        }
                    }
                }

                filesModified.AddRange(await modFile.ApplyPatch(
                    tempDirectory,
                    romDirectory, romFileSystem, patchers));

                if (modFile.ModDetails.DependenciesAfter != null)
                {
                    foreach (var item in modFile.ModDetails.DependenciesAfter)
                    {
                        var q = mods.Where(m =>
                            m.ID == item &&
                            !string.IsNullOrEmpty(m.ID));

                        foreach (var d in q)
                        {
                            filesModified.AddRange(await ApplyPatch(
                                mods, d,
                                tempDirectory, romDirectory, romFileSystem, patchers));
                        }
                    }
                }

                return filesModified;
            }

            return new List<string>();
        }

        public static async Task<List<string>> ApplyPatches(
            List<ModFile> mods,
            List<IFilePatcher> patchers,
            string tempDirectory, IFileSystem romFileSystem,
            string romDirectory)
        {
            var filesModified = new List<string>();

            foreach (var item in mods)
            {
                filesModified.AddRange(await ApplyPatch(
                    mods, item,
                    tempDirectory, romDirectory, romFileSystem, patchers));
            }

            return filesModified.Distinct().ToList();
        }
    }
}
