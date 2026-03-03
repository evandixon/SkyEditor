using DotNetNdsToolkit;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.Utilities.AsyncFor;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using VCDiff.Encoders;

namespace SkyEditor.DsRomPatcher.ConsoleApp
{
    internal class Program
    {
        private static readonly string ModTempDir = "temp";
        private static readonly bool SupportsAdd = true;
        private static readonly bool SupportsDelete = true;

        static async Task Main(string[] args)
        {
            var rom1Path = args[0];
            var rom1Data = new BinaryFile(File.ReadAllBytes(rom1Path));
            var rom1 = await NdsRom.LoadFromFile(rom1Data);
            await rom1.Save("romrepacktest.nds");

            var rom2 = await NdsRom.LoadFromFile(new BinaryFile(File.ReadAllBytes("romrepacktest.nds")));
            await rom2.Unpack("romrepacktest");

            var rom3 = NdsRom.LoadFromDirectory("romrepacktest");
            await rom3.Save("directoryrepack.nds");

            //using var temp = await NdsRom.Load(new BinaryFile(File.ReadAllBytes("testpatchapplied.nds")));
            //await temp.Unpack("testpatchapplied-extracted", PhysicalFileSystem.Instance);
            //return;

            //var rom1Path = args[0];
            //var rom2Path = args[1];
            //var outputPath = args[2];

            //var rom1Data = new BinaryFile(File.ReadAllBytes(rom1Path));
            //var rom1 = await NdsRom.Load(rom1Data);

            //var rom2Data = new BinaryFile(File.ReadAllBytes(rom2Path));
            //var rom2 = await NdsRom.Load(rom2Data);

            //await BuildMod("/", rom1, "/", rom2, outputPath, PhysicalFileSystem.Instance);

            //using var modZipStream = File.OpenRead(outputPath);
            //using var modZip = new ZipArchive(modZipStream);
            //var modZipFs = new ZipFileSystem(modZip);
            //var modFile = await ModFile.Load("/", modZipFs);
            //await modFile.ApplyPatch("temp", "/", rom1, []);
            //await rom1.Save("testpatchapplied.nds", PhysicalFileSystem.Instance);
        }

        private static async Task BuildMod(string originalDirectory, IFileSystem originalFileSystem, string modifiedDirectory, IFileSystem modifiedFileSystem, string outputModFilename, IFileSystem outputFileSystem)
        {
            //IsBuildComplete = false;

            var modTempFiles = Path.Combine(ModTempDir, "Files");
            var modTempTools = Path.Combine(ModTempDir, "Tools");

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
                    else if (SupportsAdd)
                    {
                        actions.ToAdd.Add(item);
                    }
                }
            }

            if (SupportsDelete)
            {
                foreach (var item in sourceFiles.Keys)
                {
                    if (!destFiles.ContainsKey(item))
                    {
                        actions.ToDelete.Add(item);
                    }
                }
            }

            Directory.CreateDirectory(ModTempDir);

            var modJson = JsonSerializer.Serialize(actions);
            File.WriteAllText(Path.Combine(ModTempDir, "mod.json"), modJson);

            //BuildProgress = 0;
            //BuildStatusMessage = My.Resources.Language.LoadingGeneratingPatch;

            // Copy added files
            foreach (var item in actions.ToAdd)
            {
                var itemTrimmed = item.Trim('\\');
                var fileName = Path.Combine(modifiedDirectory, itemTrimmed);

                var parentDir = Path.GetDirectoryName(Path.Combine(modTempFiles, itemTrimmed));
                if (!Directory.Exists(parentDir))
                {
                    Directory.CreateDirectory(parentDir);
                }

                using var sourceFile = modifiedFileSystem.OpenFileReadOnly(fileName);

                var outputPath = Path.Combine(modTempFiles, item.TrimStart('\\'));
                var outputDirectory = Path.GetDirectoryName(outputPath);
                if (!Directory.Exists(outputDirectory))
                {
                    Directory.CreateDirectory(outputDirectory);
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
                if (!Directory.Exists(parentDir))
                {
                    Directory.CreateDirectory(parentDir);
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

            if (!Directory.Exists(modTempTools))
            {
                Directory.CreateDirectory(modTempTools);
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

            ZipFile.CreateFromDirectory(ModTempDir, outputModFilename, CompressionLevel.SmallestSize, false);

            Directory.Delete(ModTempDir, true);
            //_modTempDir = null;

            //BuildProgress = 1;
            //BuildStatusMessage = My.Resources.Language.Complete;
            //IsBuildComplete = true;
        }

        private static bool DictionaryContainsValue(Dictionary<string, byte[]> dictionary, byte[] value)
        {
            return dictionary.Values.Any(v => v.SequenceEqual(value));
        }
    }
}
