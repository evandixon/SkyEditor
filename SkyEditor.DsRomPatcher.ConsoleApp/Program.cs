using SkyEditor.CtrToolkit;
using SkyEditor.CtrToolkit.Ctr;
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
        private enum RomType
        {
            None,
            Nds,
            ThreeDs
        }

        static async Task<int> Main(string[] args)
        {
            if (!TryParseArguments(args, out var positionalArgs, out var outputFormat, out var showHelp, out var parseError))
            {
                Console.Error.WriteLine($"Error: {parseError}");
                PrintUsage();
                return 1;
            }

            if (showHelp)
            {
                PrintUsage();
                return 0;
            }

            if (positionalArgs.Count != 3)
            {
                PrintUsage();
                return 1;
            }

            var firstPath = positionalArgs[0];
            var secondPath = positionalArgs[1];
            var thirdPath = positionalArgs[2];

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

            var firstType = await DetectRomTypeAsync(firstPath);
            if (firstType == RomType.None)
            {
                Console.Error.WriteLine($"Error: '{firstPath}' is not a valid NDS or 3DS ROM.");
                return 1;
            }

            var secondType = await DetectRomTypeAsync(secondPath);
            if (secondType != RomType.None)
            {
                if (firstType != secondType)
                {
                    Console.Error.WriteLine($"Error: Source ROM ('{firstPath}') and modified ROM ('{secondPath}') must be the same ROM type.");
                    return 1;
                }

                if (outputFormat.HasValue)
                {
                    Console.Error.WriteLine("Error: Output format option is only supported when applying a patch to a 3DS ROM.");
                    return 1;
                }

                return await CreatePatchAsync(firstPath, secondPath, thirdPath, firstType);
            }
            else
            {
                return await ApplyPatchAsync(firstPath, secondPath, thirdPath, firstType, outputFormat);
            }
        }

        private static bool TryParseArguments(
            string[] args,
            out List<string> positionalArgs,
            out CtrRomFormat? outputFormat,
            out bool showHelp,
            out string? error)
        {
            positionalArgs = [];
            outputFormat = null;
            showHelp = false;
            error = null;

            for (int i = 0; i < args.Length; i++)
            {
                var arg = args[i];
                if (arg is "-h" or "--help")
                {
                    showHelp = true;
                    return true;
                }

                if (arg is "-f" or "--format")
                {
                    if (i + 1 >= args.Length)
                    {
                        error = $"Missing value for '{arg}'.";
                        return false;
                    }

                    if (!TryParseCtrRomFormat(args[++i], out var parsedFormat))
                    {
                        error = $"Unsupported output format '{args[i]}'. Expected cci, ncsd, 3ds, or cia.";
                        return false;
                    }

                    outputFormat = parsedFormat;
                    continue;
                }

                if (arg.StartsWith("--format=", StringComparison.OrdinalIgnoreCase) ||
                    arg.StartsWith("-f=", StringComparison.OrdinalIgnoreCase))
                {
                    var value = arg[(arg.IndexOf('=') + 1)..];
                    if (!TryParseCtrRomFormat(value, out var parsedFormat))
                    {
                        error = $"Unsupported output format '{value}'. Expected cci, ncsd, 3ds, or cia.";
                        return false;
                    }

                    outputFormat = parsedFormat;
                    continue;
                }

                if (arg.StartsWith("-", StringComparison.Ordinal))
                {
                    error = $"Unknown option '{arg}'.";
                    return false;
                }

                positionalArgs.Add(arg);
            }

            return true;
        }

        private static bool TryParseCtrRomFormat(string value, out CtrRomFormat format)
        {
            switch (value.Trim().ToLowerInvariant())
            {
                case "cci":
                case ".cci":
                case "ncsd":
                case "3ds":
                case ".3ds":
                    format = CtrRomFormat.Ncsd;
                    return true;
                case "cia":
                case ".cia":
                    format = CtrRomFormat.Cia;
                    return true;
                default:
                    format = default;
                    return false;
            }
        }

        private static void PrintUsage()
        {
            Console.WriteLine("Usage:");
            Console.WriteLine("  SkyEditor.DsRomPatcher.ConsoleApp <Source ROM> <Modified ROM> <Patch File>");
            Console.WriteLine("      Creates a DS/3DS patch from two ROMs.");
            Console.WriteLine("  SkyEditor.DsRomPatcher.ConsoleApp <Source ROM> <Patch File> <Modified ROM> [--format <cci|ncsd|3ds|cia>]");
            Console.WriteLine("      Applies a DS/3DS patch or xdelta/vcdiff patch to a ROM.");
            Console.WriteLine();
            Console.WriteLine("Options:");
            Console.WriteLine("  -f, --format <format>    Output format for 3DS ROMs: cci (or ncsd, 3ds) or cia.");
            Console.WriteLine("                           Defaults to the output file extension (.3ds, .cci, .cia),");
            Console.WriteLine("                           or the source ROM format if unspecified.");
            Console.WriteLine("  -h, --help               Show this help message.");
        }

        private static async Task<RomType> DetectRomTypeAsync(string filePath)
        {
            using var file = new BinaryFile(filePath);
            if (await NdsRom.IsOfType(file))
            {
                return RomType.Nds;
            }

            if (await ThreeDsRom.IsThreeDsRom(file))
            {
                return RomType.ThreeDs;
            }

            return RomType.None;
        }

        private static async Task<CtrRomFormat> GetOutputFormatAsync(string sourceRomPath, string outputRomPath, CtrRomFormat? explicitFormat)
        {
            if (explicitFormat.HasValue)
            {
                return explicitFormat.Value;
            }

            return Path.GetExtension(outputRomPath).ToLowerInvariant() switch
            {
                ".cia" => CtrRomFormat.Cia,
                ".3ds" or ".cci" => CtrRomFormat.Ncsd,
                _ => await DetectCtrSourceFormatAsync(sourceRomPath)
            };
        }

        private static async Task<CtrRomFormat> DetectCtrSourceFormatAsync(string sourceRomPath)
        {
            using var file = new BinaryFile(sourceRomPath);
            return await CiaFile.IsCia(file) ? CtrRomFormat.Cia : CtrRomFormat.Ncsd;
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

        private static async Task<int> CreatePatchAsync(string sourceRomPath, string modifiedRomPath, string patchFilePath, RomType romType)
        {
            Console.WriteLine("Loading ROMs...");
            if (romType == RomType.Nds)
            {
                var sourceRom = await NdsRom.LoadFromFile(sourceRomPath);
                var modifiedRom = await NdsRom.LoadFromFile(modifiedRomPath);
                await BuildModAsync(sourceRom.FileSystem, modifiedRom.FileSystem, patchFilePath);
            }
            else
            {
                using var sourceRom = await ThreeDsRom.LoadFromFile(sourceRomPath);
                using var modifiedRom = await ThreeDsRom.LoadFromFile(modifiedRomPath);
                await BuildModAsync(sourceRom.FileSystem, modifiedRom.FileSystem, patchFilePath);
            }

            Console.WriteLine($"Patch created: {patchFilePath}");
            return 0;
        }

        private static async Task BuildModAsync(IFileSystem sourceFileSystem, IFileSystem modifiedFileSystem, string patchFilePath)
        {
            var progressToken = CreateConsoleProgressToken();
            await ModFile.BuildMod("/", sourceFileSystem, "/", modifiedFileSystem, patchFilePath, PhysicalFileSystem.Instance, progressToken);
        }

        private static async Task<int> ApplyPatchAsync(string sourceRomPath, string patchFilePath, string outputRomPath, RomType romType, CtrRomFormat? outputFormat)
        {
            if (!IsDsPatch(patchFilePath))
            {
                if (outputFormat.HasValue)
                {
                    Console.Error.WriteLine("Error: Output format option cannot be used with xdelta/vcdiff patches.");
                    return 1;
                }

                return await ApplyVcDiffPatchAsync(sourceRomPath, patchFilePath, outputRomPath);
            }

            if (romType == RomType.Nds)
            {
                if (outputFormat.HasValue)
                {
                    Console.Error.WriteLine("Error: Output format option is only supported when saving a 3DS ROM.");
                    return 1;
                }

                Console.WriteLine("Loading NDS ROM and patch...");
                var rom = await NdsRom.LoadFromFile(sourceRomPath);
                await ApplyModFileAsync(patchFilePath, rom.FileSystem);

                var saveProgressToken = CreateConsoleProgressToken("Saving ROM...");
                await rom.Save(outputRomPath, PhysicalFileSystem.Instance, saveProgressToken);
            }
            else
            {
                var format = await GetOutputFormatAsync(sourceRomPath, outputRomPath, outputFormat);

                Console.WriteLine("Loading 3DS ROM and patch...");
                using var rom = await ThreeDsRom.LoadFromFile(sourceRomPath);
                await ApplyModFileAsync(patchFilePath, rom.FileSystem);

                var saveProgressToken = CreateConsoleProgressToken($"Saving 3DS ROM ({format})...");
                await rom.Save(outputRomPath, format, PhysicalFileSystem.Instance, saveProgressToken);
            }

            Console.WriteLine($"Patched ROM saved: {outputRomPath}");
            return 0;
        }

        private static async Task ApplyModFileAsync(string patchFilePath, IFileSystem romFileSystem)
        {
            using var modZipStream = File.OpenRead(patchFilePath);
            using var modZip = new ZipArchive(modZipStream, ZipArchiveMode.Read);
            var modZipFs = new ZipFileSystem(modZip);
            var modFile = await ModFile.Load("/", modZipFs);

            var applyProgressToken = CreateConsoleProgressToken();
            await modFile.ApplyPatch(Path.GetTempPath(), "/", romFileSystem, [], applyProgressToken);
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
