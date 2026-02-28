using DotNetNdsToolkit;
using Microsoft.VisualBasic;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.Utilities.AsyncFor;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using VCDiff.Decoders;
using VCDiff.Encoders;
using VCDiff.Shared;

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
            var rom2Path = args[1];
            var outputPath = args[2];

            var rom1Data = new BinaryFile(File.ReadAllBytes(rom1Path));
            var rom1 = await NdsRom.Load(rom1Data);

            var rom2Data = new BinaryFile(File.ReadAllBytes(rom2Path));
            var rom2 = await NdsRom.Load(rom2Data);

            var fs = new PhysicalFileSystem();
            await rom1.Unpack("rom1", fs);
            await rom2.Unpack("rom2", fs);

            await BuildMod("rom1", "rom2", outputPath);
            //foreach (var file in (rom1 as IFileSystem).GetFiles("/", "*", false))
            //{
            //    Console.WriteLine(file);
            //}
        }

        private static async Task BuildMod(string originalDirectory, string modifiedDirectory, string outputModFilename)
        {
            //IsBuildComplete = false;

            var modTempFiles = Path.Combine(ModTempDir, "Files");
            var modTempTools = Path.Combine(ModTempDir, "Tools");

            //var patchers = new List<FilePatcher>();
            var actions = new ModJson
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
            foreach (var file in Directory.GetFiles(originalDirectory, "*", SearchOption.AllDirectories))
            {
                sourceFiles.Add(file.Replace(originalDirectory, "").ToLower(), Array.Empty<byte>());
            }

            // Find destination files
            var destFiles = new Dictionary<string, byte[]>();
            foreach (var file in Directory.GetFiles(modifiedDirectory, "*", SearchOption.AllDirectories))
            {
                var part = file.Replace(modifiedDirectory, "").ToLower();
                if (!file.ToLower().EndsWith(".skyproj") &&
                    !part.StartsWith("\\output") &&
                    !part.StartsWith("\\mod files"))
                {
                    destFiles.Add(part, Array.Empty<byte>());
                }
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
                        using (var source = File.OpenRead(Path.Combine(originalDirectory, file.TrimStart('\\'))))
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
                        using (var dest = File.OpenRead(Path.Combine(modifiedDirectory, file.TrimStart('\\'))))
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

                File.Copy(fileName, Path.Combine(modTempFiles, item.TrimStart('\\')), true);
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

                    using var oldFileData = File.OpenRead(oldFilePath);
                    using var newFileData = File.OpenRead(newFilePath);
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

        public class ModJson
        {
            public ModJson()
            {
                ToAdd = new List<string>();
                ToDelete = new List<string>();
                ToRename = new Dictionary<string, string>();
                ToUpdate = new List<string>();
                DependenciesBefore = new List<string>();
                DependenciesAfter = new List<string>();
            }

            public List<string> ToAdd { get; set; }
            public List<string> ToDelete { get; set; }
            public Dictionary<string, string> ToRename { get; set; }
            public List<string> ToUpdate { get; set; }

            /// <summary>
            /// Unique identifier for the mod
            /// </summary>
            public string ID { get; set; }
            public string Name { get; set; }
            public string Version { get; set; }
            public string Author { get; set; }
            public string Description { get; set; }
            public List<string> DependenciesBefore { get; set; }
            public List<string> DependenciesAfter { get; set; }
            public string UpdateUrl { get; set; }
            public string Filename { get; set; }
            public string GameCode { get; set; }

            public string GetDescription()
            {
                if (Name != null && Description != null)
                {
                    return $"Name: {Name}\nAuthor: {Author}\nDescription: {Description}";
                }
                else
                {
                    return ToString();
                }
            }

            public override string ToString()
            {
                if (string.IsNullOrEmpty(Name))
                {
                    return Path.GetFileNameWithoutExtension(Filename);
                }
                else
                {
                    return Name;
                }
            }
        }
    }
}
