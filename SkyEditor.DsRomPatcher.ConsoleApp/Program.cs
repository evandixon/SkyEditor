using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.Utilities.AsyncFor;
using System.IO.Compression;
using VCDiff.Decoders;
using VCDiff.Includes;

namespace SkyEditor.DsRomPatcher.ConsoleApp
{
    internal class Program
    {
        static async Task<int> Main(string[] args)
        {
            if (args.Length != 3)
            {
                PrintUsage();
                return 1;
            }

            var firstPath = args[0];
            var secondPath = args[1];
            var thirdPath = args[2];

            if (!File.Exists(firstPath))
            {
                Console.Error.WriteLine($"Error: File not found: '{firstPath}'");
                return 1;
            }

            if (!File.Exists(secondPath))
            {
                Console.Error.WriteLine($"Error: File not found: '{secondPath}'");
                return 1;
            }

            if (!await IsNdsRomAsync(firstPath))
            {
                Console.Error.WriteLine($"Error: '{firstPath}' is not a valid NDS ROM.");
                return 1;
            }

            if (await IsNdsRomAsync(secondPath))
            {
                return await CreatePatchAsync(firstPath, secondPath, thirdPath);
            }
            else
            {
                return await ApplyPatchAsync(firstPath, secondPath, thirdPath);
            }
        }

        private static void PrintUsage()
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("  SkyEditor.DsRomPatcher.ConsoleApp <Source ROM> <Modified ROM> <Patch File>");
            Console.WriteLine("      Creates a DS patch from two ROMs.");
            Console.WriteLine("  SkyEditor.DsRomPatcher.ConsoleApp <Source ROM> <Patch File> <Modified ROM>");
            Console.WriteLine("      Applies a DS patch or xdelta/vcdiff patch to a ROM.");
        }

        private static async Task<bool> IsNdsRomAsync(string filePath)
        {
            using var file = new BinaryFile(filePath);
            return await NdsRom.IsOfType(file);
        }

        private static bool IsDsPatch(string filePath)
        {
            try
            {
                using var stream = File.OpenRead(filePath);
                using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
                return archive.GetEntry("mod.json") != null;
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        private static async Task<int> CreatePatchAsync(string sourceRomPath, string modifiedRomPath, string patchFilePath)
        {
            Console.WriteLine("Loading ROMs...");
            var sourceRom = await NdsRom.LoadFromFile(sourceRomPath);
            var modifiedRom = await NdsRom.LoadFromFile(modifiedRomPath);

            var progressToken = CreateConsoleProgressToken();
            await ModFile.BuildMod("/", sourceRom.FileSystem, "/", modifiedRom.FileSystem, patchFilePath, PhysicalFileSystem.Instance, progressToken);

            Console.WriteLine($"Patch created: {patchFilePath}");
            return 0;
        }

        private static async Task<int> ApplyPatchAsync(string sourceRomPath, string patchFilePath, string outputRomPath)
        {
            if (IsDsPatch(patchFilePath))
            {
                Console.WriteLine("Loading ROM and DS patch...");
                var rom = await NdsRom.LoadFromFile(sourceRomPath);

                using var modZipStream = File.OpenRead(patchFilePath);
                using var modZip = new ZipArchive(modZipStream, ZipArchiveMode.Read);
                var modZipFs = new ZipFileSystem(modZip);
                var modFile = await ModFile.Load("/", modZipFs);

                var applyProgressToken = CreateConsoleProgressToken();
                await modFile.ApplyPatch(Path.GetTempPath(), "/", rom.FileSystem, [], applyProgressToken);

                var saveProgressToken = CreateConsoleProgressToken("Saving ROM...");
                await rom.Save(outputRomPath, PhysicalFileSystem.Instance, saveProgressToken);

                Console.WriteLine($"Patched ROM saved: {outputRomPath}");
                return 0;
            }
            else
            {
                return await ApplyVcDiffPatchAsync(sourceRomPath, patchFilePath, outputRomPath);
            }
        }

        private static async Task<int> ApplyVcDiffPatchAsync(string sourceRomPath, string patchFilePath, string outputRomPath)
        {
            Console.WriteLine("Applying xdelta/vcdiff patch...");

            VCDiffResult result;
            long bytesWritten;
            using (var sourceStream = File.OpenRead(sourceRomPath))
            using (var patchStream = File.OpenRead(patchFilePath))
            using (var outputStream = File.Create(outputRomPath))
            using (var decoder = new VcDecoder(sourceStream, patchStream, outputStream, int.MaxValue, disableChecksums: true))
            {
                (result, bytesWritten) = await decoder.DecodeAsync();
            }

            if (result == VCDiffResult.SUCCESS)
            {
                Console.WriteLine($"Patch applied successfully! Bytes written: {bytesWritten}. Saved to: {outputRomPath}");
                return 0;
            }

            if (File.Exists(outputRomPath))
            {
                File.Delete(outputRomPath);
            }

            Console.Error.WriteLine($"Patch failed with result: {result:F}");
            return 1;
        }

        private static ProgressReportToken CreateConsoleProgressToken(string? initialMessage = null)
        {
            var token = new ProgressReportToken();
            if (!string.IsNullOrEmpty(initialMessage))
            {
                token.Message = initialMessage;
            }

            var consoleLock = new object();
            string? lastMessage = null;
            int lastPercent = -1;
            bool lineWritten = false;

            token.ProgressChanged += (_, e) =>
            {
                lock (consoleLock)
                {
                    var message = string.IsNullOrEmpty(e.Message) ? initialMessage ?? "Working..." : e.Message;
                    var percent = Math.Clamp((int)Math.Round(e.Progress * 100), 0, 100);

                    if (message == lastMessage && percent == lastPercent)
                    {
                        return;
                    }

                    var line = $"[{percent,3}%] {message}";
                    if (Console.IsOutputRedirected)
                    {
                        Console.WriteLine(line);
                    }
                    else
                    {
                        Console.Write($"\r{line,-60}");
                        lineWritten = true;
                    }

                    lastMessage = message;
                    lastPercent = percent;
                }
            };

            token.Completed += (_, _) =>
            {
                lock (consoleLock)
                {
                    if (!Console.IsOutputRedirected && lineWritten)
                    {
                        Console.WriteLine();
                        lineWritten = false;
                    }
                }
            };

            return token;
        }
    }
}
