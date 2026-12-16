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
    public class ModFile : IDisposable
    {
        public static Task BuildMod(string originalDirectory, IFileSystem originalFileSystem, string modifiedDirectory, IFileSystem modifiedFileSystem, string outputModFilename, IFileSystem outputFileSystem, ProgressReportToken? progressReportToken = null)
        {
            return BuildMod(originalDirectory, originalFileSystem, modifiedDirectory, modifiedFileSystem, outputModFilename, outputFileSystem, new ModMetadata(), progressReportToken);
        }

        public static async Task BuildMod(string originalDirectory, IFileSystem originalFileSystem, string modifiedDirectory, IFileSystem modifiedFileSystem, string outputModFilename, IFileSystem outputFileSystem, ModMetadata? metadata, ProgressReportToken? progressReportToken = null)
        {
            const bool supportsAdd = true;
            const bool supportsDelete = true;
            var modTempDir = outputFileSystem.GetTempDirectory();
            var progressLock = new object();
            try
            {
                var modTempFiles = Path.Combine(modTempDir, "Files");
                var modTempTools = Path.Combine(modTempDir, "Tools");

                var actions = new ModMetadata
                {
                    DependenciesBefore = metadata?.DependenciesBefore?.ToList() ?? [],
                    DependenciesAfter = metadata?.DependenciesAfter?.ToList() ?? [],
                    ID = metadata?.ID ?? string.Empty,
                    Name = metadata?.Name ?? string.Empty,
                    Version = metadata?.Version ?? string.Empty,
                    Author = metadata?.Author ?? string.Empty,
                    Description = metadata?.Description ?? string.Empty,
                    UpdateUrl = metadata?.UpdateUrl ?? string.Empty,
                    GameCodes = metadata?.GameCodes?.ToList() ?? []
                };

                if (progressReportToken != null)
                {
                    progressReportToken.Message = "Analyzing files...";
                    progressReportToken.Progress = 0;
                }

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
                    }
                    if (progressReportToken != null)
                    {
                        progressReportToken.Progress = 0.05f * (i + 1) / destFiles.Keys.Count;
                    }
                }

                if (progressReportToken != null)
                {
                    progressReportToken.Message = "Computing hashes...";
                    progressReportToken.Progress = 0.05f;
                }

                var tasks = new List<Task>();
                int completed = 0;
                int total = hashToCalcSource.Count + hashToCalcDest.Count;

                foreach (var file in hashToCalcSource)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        using (var h = MD5.Create())
                        {
                            using (var source = originalFileSystem.OpenFileReadOnly(Path.Combine(originalDirectory, file.TrimStart('\\'))))
                            {
                                sourceFiles[file] = h.ComputeHash(source);
                            }
                            var done = Interlocked.Increment(ref completed);
                            if (progressReportToken != null && total > 0)
                            {
                                lock (progressLock)
                                {
                                    progressReportToken.Progress = 0.05f + 0.35f * done / total;
                                }
                            }
                        }
                    }));
                }

                foreach (var file in hashToCalcDest)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        using (var h = MD5.Create())
                        {
                            using (var dest = modifiedFileSystem.OpenFileReadOnly(Path.Combine(modifiedDirectory, file.TrimStart('\\'))))
                            {
                                destFiles[file] = h.ComputeHash(dest);
                            }
                            var done = Interlocked.Increment(ref completed);
                            if (progressReportToken != null && total > 0)
                            {
                                lock (progressLock)
                                {
                                    progressReportToken.Progress = 0.05f + 0.35f * done / total;
                                }
                            }
                        }
                    }));
                }

                await Task.WhenAll(tasks);

                if (progressReportToken != null)
                {
                    progressReportToken.Message = "Comparing files...";
                    progressReportToken.Progress = 0.40f;
                }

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
                using (var modJsonStream = outputFileSystem.OpenFileWriteOnly(Path.Combine(modTempDir, "mod.json")))
                using (var modJsonWriter = new StreamWriter(modJsonStream))
                {
                    await modJsonWriter.WriteAsync(modJson);
                }

                if (progressReportToken != null)
                {
                    progressReportToken.Message = "Generating patch...";
                    progressReportToken.Progress = 0.45f;
                }

                var totalPatchItems = actions.ToAdd.Count + actions.ToUpdate.Count;
                var addEndProgress = totalPatchItems > 0
                    ? 0.45f + 0.50f * actions.ToAdd.Count / totalPatchItems
                    : 0.95f;

                // Copy added files
                var addCompleted = 0;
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

                    addCompleted++;
                    if (progressReportToken != null && actions.ToAdd.Count > 0)
                    {
                        progressReportToken.Progress = 0.45f + (addEndProgress - 0.45f) * addCompleted / actions.ToAdd.Count;
                    }
                }

                var f = new AsyncFor();
                if (progressReportToken != null)
                {
                    f.ProgressChanged += (sender, e) =>
                    {
                        lock (progressLock)
                        {
                            progressReportToken.Progress = addEndProgress + (0.95f - addEndProgress) * e.Progress;
                        }
                    };
                }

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
                        using var deltaFile = outputFileSystem.OpenFileWriteOnly(deltaFilePath);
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

                if (outputFileSystem.FileExists(outputModFilename))
                {
                    outputFileSystem.DeleteFile(outputModFilename);
                }

                if (progressReportToken != null)
                {
                    progressReportToken.Message = "Creating archive...";
                    progressReportToken.Progress = 0.95f;
                }

                var outputParentDir = Path.GetDirectoryName(outputModFilename);
                if (!string.IsNullOrEmpty(outputParentDir) && !outputFileSystem.DirectoryExists(outputParentDir))
                {
                    outputFileSystem.CreateDirectory(outputParentDir);
                }

                using (var zipStream = outputFileSystem.OpenFileWriteOnly(outputModFilename))
                using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
                {
                    foreach (var file in outputFileSystem.GetFiles(modTempDir, "*", topDirectoryOnly: false))
                    {
                        var entryName = Path.GetRelativePath(modTempDir, file).Replace('\\', '/');
                        var entry = archive.CreateEntry(entryName, CompressionLevel.SmallestSize);
                        using var entryStream = entry.Open();
                        using var fileStream = outputFileSystem.OpenFileReadOnly(file);
                        await fileStream.CopyToAsync(entryStream);
                    }
                }

                if (progressReportToken != null)
                {
                    progressReportToken.Message = "Complete";
                    progressReportToken.Progress = 1;
                    progressReportToken.IsCompleted = true;
                }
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

        public static Task<ModFile> LoadFromDirectory(string directory)
        {
            return LoadFromDirectory(directory, PhysicalFileSystem.Instance);
        }

        public static async Task<ModFile> LoadFromDirectory(string directory, IReadOnlyFileSystem fileSystem, params IDisposable[] ownedDisposables)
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

            var modFile = new ModFile(modMetadata, modLevelPatchers, directory, fileSystem, ownedDisposables);
            return modFile;
        }

        public static Task<ModFile> LoadFromFile(string filename)
        {
            var stream = File.OpenRead(filename);
            return LoadFromFile(stream, leaveOpen: false);
        }

        public static Task<ModFile> LoadFromFile(byte[] rawData)
        {
            var stream = new MemoryStream(rawData);
            return LoadFromFile(stream, leaveOpen: false);
        }

        public static async Task<ModFile> LoadFromFile(Stream stream, bool leaveOpen = false)
        {
            var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen);
            try
            {
                var zipFs = new ZipFileSystem(archive);
                return await LoadFromDirectory("/", zipFs, leaveOpen ? [archive] : [archive, stream]).ConfigureAwait(false);
            }
            catch
            {
                archive.Dispose();
                if (!leaveOpen)
                {
                    stream.Dispose();
                }
                throw;
            }
        }

        private ModFile(ModMetadata modMetadata, List<IFilePatcher> modLevelPatchers, string directory, IReadOnlyFileSystem fileSystem, IDisposable[] ownedDisposables)
        {
            var provider = new PhysicalFileSystem();
            ModDetails = modMetadata;
            ID = ModDetails.ID;
            Name = ModDetails.Name;
            Patched = false;
            Directory = directory;
            FileSystem = fileSystem;
            ModLevelPatchers = modLevelPatchers;
            this.ownedDisposables = ownedDisposables;
        }

        private readonly IDisposable[] ownedDisposables;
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
            List<IFilePatcher> patchers,
            ProgressReportToken? progressReportToken = null)
        {
            if (progressReportToken != null)
            {
                progressReportToken.Progress = 0;
                progressReportToken.Message = "Analyzing mod...";
            }

            var filesModified = new List<string>();
            var analysis = AnalyzeMod(romDirectory, romFileSystem, patchers);

            var totalOperations =
                (ModDetails.ToAdd?.Count ?? 0)
                + (ModDetails.ToUpdate != null ? analysis.Files.Sum(f => f.Patches.Count) : 0)
                + ((ModDetails.ToRename?.Count ?? 0) * 2)
                + (ModDetails.ToDelete?.Count ?? 0);
            var completedOperations = 0;

            void ReportProgress(string? message = null)
            {
                if (progressReportToken == null)
                {
                    return;
                }
                if (message != null)
                {
                    progressReportToken.Message = message;
                }
                if (totalOperations > 0)
                {
                    progressReportToken.Progress = (float)completedOperations / totalOperations;
                }
            }

            var renameTemp = Path.Combine(FilesPath, "dsrompatcher-renametemp");

            if (ModDetails.ToAdd != null && ModDetails.ToAdd.Count > 0)
            {
                ReportProgress("Adding files...");
                foreach (var file in ModDetails.ToAdd)
                {
                    var trimmedFile = file.Trim('\\');
                    filesModified.Add(trimmedFile);
                    using var sourceFile = FileSystem.OpenFileReadOnly(Path.Combine(Directory, "Files", trimmedFile));
                    using var outputFile = romFileSystem.OpenFileWriteOnly(Path.Combine(romDirectory, trimmedFile));
                    outputFile.SetLength(0);
                    await sourceFile.CopyToAsync(outputFile);
                    completedOperations++;
                    ReportProgress();
                }
            }

            if (ModDetails.ToUpdate != null && analysis.Files.Any(f => f.Patches.Count > 0))
            {
                ReportProgress("Applying patches...");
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

                        completedOperations++;
                        ReportProgress();
                    }
                }
            }

            if (ModDetails.ToRename != null && ModDetails.ToRename.Count > 0)
            {
                ReportProgress("Renaming files...");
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
                    completedOperations++;
                    ReportProgress();
                }

                foreach (var file in ModDetails.ToRename)
                {
                    using var sourceFile = romFileSystem.OpenFileReadOnly(Path.Combine(romDirectory, renameTemp, file.Key.Trim('\\')));
                    using var outputFile = romFileSystem.OpenFile(Path.Combine(romDirectory, file.Key.Trim('\\')));
                    outputFile.SetLength(0);
                    await sourceFile.CopyToAsync(outputFile);
                    completedOperations++;
                    ReportProgress();
                }
            }

            if (ModDetails.ToDelete != null && ModDetails.ToDelete.Count > 0)
            {
                ReportProgress("Deleting files...");
                foreach (var file in ModDetails.ToDelete)
                {
                    var fullPath = Path.Combine(romDirectory, file.Trim('\\'));
                    if (romFileSystem.FileExists(fullPath))
                    {
                        romFileSystem.DeleteFile(fullPath);
                    }
                    completedOperations++;
                    ReportProgress();
                }
            }

            if (romFileSystem.DirectoryExists(renameTemp))
            {
                romFileSystem.DeleteDirectory(renameTemp);
            }

            Patched = true;

            if (progressReportToken != null)
            {
                progressReportToken.Progress = 1;
                progressReportToken.Message = "Complete";
                progressReportToken.IsCompleted = true;
            }

            return filesModified;
        }

        public static async Task<List<string>> ApplyPatch(
            List<ModFile> mods,
            ModFile modFile,
            string tempDirectory,
            string romDirectory, IFileSystem romFileSystem,
            List<IFilePatcher> patchers,
            ProgressReportToken? progressReportToken = null)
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

                ProgressReportToken? modToken = null;
                if (progressReportToken != null)
                {
                    modToken = new ProgressReportToken();
                    modToken.ProgressChanged += (_, e) =>
                    {
                        progressReportToken.Message = e.Message;
                        progressReportToken.Progress = e.Progress;
                    };
                }

                filesModified.AddRange(await modFile.ApplyPatch(
                    tempDirectory,
                    romDirectory, romFileSystem, patchers, modToken));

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

                if (progressReportToken != null)
                {
                    progressReportToken.Progress = 1;
                    progressReportToken.Message = "Complete";
                    progressReportToken.IsCompleted = true;
                }

                return filesModified;
            }

            return new List<string>();
        }

        public static async Task<List<string>> ApplyPatches(
            List<ModFile> mods,
            List<IFilePatcher> patchers,
            string tempDirectory, IFileSystem romFileSystem,
            string romDirectory,
            ProgressReportToken? progressReportToken = null)
        {
            var filesModified = new List<string>();

            for (int i = 0; i < mods.Count; i++)
            {
                var item = mods[i];
                ProgressReportToken? modToken = null;
                if (progressReportToken != null)
                {
                    var modIndex = i;
                    modToken = new ProgressReportToken();
                    modToken.ProgressChanged += (_, e) =>
                    {
                        progressReportToken.Message = e.Message;
                        progressReportToken.Progress = (modIndex + e.Progress) / mods.Count;
                    };
                }

                filesModified.AddRange(await ApplyPatch(
                    mods, item,
                    tempDirectory, romDirectory, romFileSystem, patchers, modToken));
            }

            if (progressReportToken != null)
            {
                progressReportToken.Progress = 1;
                progressReportToken.Message = "Complete";
                progressReportToken.IsCompleted = true;
            }

            return filesModified.Distinct().ToList();
        }

        public void Dispose()
        {
            foreach (var disposable in ownedDisposables)
            {
                disposable.Dispose();
            }
            GC.SuppressFinalize(this);
        }
    }
}
