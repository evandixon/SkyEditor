using SkyEditor.DsRomPatcher.ConsoleApp.Analysis;
using SkyEditor.DsRomPatcher.ConsoleApp.FilePatchers;
using SkyEditor.IO.FileSystem;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using VCDiff.Encoders;

namespace SkyEditor.DsRomPatcher.ConsoleApp
{
    public class ModFile
    {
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
