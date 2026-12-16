using SkyEditor.CtrToolkit;
using SkyEditor.Utilities.AsyncFor;
using VCDiff.Includes;

namespace SkyEditor.DsRomPatcher.ConsoleApp
{
    internal class Program
    {
        static async Task<int> Main(string[] args)
        {
            if (!TryParseArguments(args, out var positionalArgs, out var outputFormat, out var metadata, out var hasMetadataOptions, out var showHelp, out var parseError))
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

            var firstType = await RomPatcherService.DetectRomTypeAsync(firstPath);
            if (firstType == RomType.None)
            {
                Console.Error.WriteLine($"Error: '{firstPath}' is not a valid NDS or 3DS ROM.");
                return 1;
            }

            var secondType = await RomPatcherService.DetectRomTypeAsync(secondPath);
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

                return await CreatePatchAsync(firstPath, secondPath, thirdPath, metadata);
            }
            else
            {
                if (hasMetadataOptions)
                {
                    Console.Error.WriteLine("Error: Metadata options are only supported when creating a patch.");
                    return 1;
                }

                return await ApplyPatchAsync(firstPath, secondPath, thirdPath, firstType, outputFormat);
            }
        }

        private static bool TryParseArguments(
            string[] args,
            out List<string> positionalArgs,
            out CtrRomFormat? outputFormat,
            out ModMetadata metadata,
            out bool hasMetadataOptions,
            out bool showHelp,
            out string? error)
        {
            positionalArgs = [];
            outputFormat = null;
            metadata = new ModMetadata();
            hasMetadataOptions = false;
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

                if (TryReadOption(args, ref i, "-f", "--format", out var formatValue, out var missingFormat))
                {
                    if (missingFormat)
                    {
                        error = $"Missing value for '{arg}'.";
                        return false;
                    }

                    if (!TryParseCtrRomFormat(formatValue!, out var parsedFormat))
                    {
                        error = $"Unsupported output format '{formatValue}'. Expected cci, ncsd, 3ds, or cia.";
                        return false;
                    }

                    outputFormat = parsedFormat;
                    continue;
                }

                if (TryReadOption(args, ref i, null, "--id", out var idValue, out var missingId))
                {
                    if (missingId) { error = $"Missing value for '{arg}'."; return false; }
                    metadata.ID = idValue;
                    hasMetadataOptions = true;
                    continue;
                }

                if (TryReadOption(args, ref i, null, "--name", out var nameValue, out var missingName))
                {
                    if (missingName) { error = $"Missing value for '{arg}'."; return false; }
                    metadata.Name = nameValue;
                    hasMetadataOptions = true;
                    continue;
                }

                if (TryReadOption(args, ref i, null, "--version", out var versionValue, out var missingVersion))
                {
                    if (missingVersion) { error = $"Missing value for '{arg}'."; return false; }
                    metadata.Version = versionValue;
                    hasMetadataOptions = true;
                    continue;
                }

                if (TryReadOption(args, ref i, null, "--author", out var authorValue, out var missingAuthor))
                {
                    if (missingAuthor) { error = $"Missing value for '{arg}'."; return false; }
                    metadata.Author = authorValue;
                    hasMetadataOptions = true;
                    continue;
                }

                if (TryReadOption(args, ref i, null, "--description", out var descValue, out var missingDesc))
                {
                    if (missingDesc) { error = $"Missing value for '{arg}'."; return false; }
                    metadata.Description = descValue;
                    hasMetadataOptions = true;
                    continue;
                }

                if (TryReadOption(args, ref i, null, "--update-url", out var urlValue, out var missingUrl))
                {
                    if (missingUrl) { error = $"Missing value for '{arg}'."; return false; }
                    metadata.UpdateUrl = urlValue;
                    hasMetadataOptions = true;
                    continue;
                }

                if (TryReadOption(args, ref i, null, "--depends-before", out var depBeforeValue, out var missingDepBefore))
                {
                    if (missingDepBefore) { error = $"Missing value for '{arg}'."; return false; }
                    AddCsvValues(metadata.DependenciesBefore, depBeforeValue!);
                    hasMetadataOptions = true;
                    continue;
                }

                if (TryReadOption(args, ref i, null, "--depends-after", out var depAfterValue, out var missingDepAfter))
                {
                    if (missingDepAfter) { error = $"Missing value for '{arg}'."; return false; }
                    AddCsvValues(metadata.DependenciesAfter, depAfterValue!);
                    hasMetadataOptions = true;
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

        private static bool TryReadOption(
            string[] args,
            ref int index,
            string? shortName,
            string longName,
            out string? value,
            out bool missingValue)
        {
            var arg = args[index];
            missingValue = false;
            value = null;

            if ((shortName != null && arg.Equals(shortName, StringComparison.OrdinalIgnoreCase)) ||
                arg.Equals(longName, StringComparison.OrdinalIgnoreCase))
            {
                if (index + 1 >= args.Length)
                {
                    missingValue = true;
                    return true;
                }

                value = args[++index];
                return true;
            }

            if (shortName != null && arg.StartsWith(shortName + "=", StringComparison.OrdinalIgnoreCase))
            {
                value = arg[(shortName.Length + 1)..];
                return true;
            }

            if (arg.StartsWith(longName + "=", StringComparison.OrdinalIgnoreCase))
            {
                value = arg[(longName.Length + 1)..];
                return true;
            }

            return false;
        }

        private static void AddCsvValues(List<string> target, string rawValue)
        {
            foreach (var item in rawValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (!string.IsNullOrEmpty(item))
                {
                    target.Add(item);
                }
            }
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
            Console.WriteLine("  SkyEditor.DsRomPatcher.ConsoleApp <Source ROM> <Modified ROM> <Patch File> [metadata options]");
            Console.WriteLine("      Creates a DS/3DS patch from two ROMs.");
            Console.WriteLine("  SkyEditor.DsRomPatcher.ConsoleApp <Source ROM> <Patch File> <Modified ROM> [--format <cci|ncsd|3ds|cia>]");
            Console.WriteLine("      Applies a DS/3DS patch or xdelta/vcdiff patch to a ROM.");
            Console.WriteLine();
            Console.WriteLine("Create Patch Options:");
            Console.WriteLine("  --id <id>                Unique identifier for the mod.");
            Console.WriteLine("  --name <name>            Display name of the mod.");
            Console.WriteLine("  --version <version>      Version string (e.g., 1.0.0).");
            Console.WriteLine("  --author <author>        Mod author.");
            Console.WriteLine("  --description <text>     Mod description.");
            Console.WriteLine("  --update-url <url>       URL for mod updates.");
            Console.WriteLine("  --depends-before <id>    Mod ID that must load before this mod (repeatable or comma-separated).");
            Console.WriteLine("  --depends-after <id>     Mod ID that must load after this mod (repeatable or comma-separated).");
            Console.WriteLine();
            Console.WriteLine("Apply Patch Options:");
            Console.WriteLine("  -f, --format <format>    Output format for 3DS ROMs: cci (or ncsd, 3ds) or cia.");
            Console.WriteLine("                           Defaults to the output file extension (.3ds, .cci, .cia),");
            Console.WriteLine("                           or the source ROM format if unspecified.");
            Console.WriteLine("  -h, --help               Show this help message.");
        }

        private static async Task<int> CreatePatchAsync(string sourceRomPath, string modifiedRomPath, string patchFilePath, ModMetadata metadata)
        {
            Console.WriteLine("Loading ROMs and building patch...");
            var progressToken = CreateConsoleProgressToken();
            await RomPatcherService.CreateModFromRomsAsync(sourceRomPath, modifiedRomPath, patchFilePath, metadata, progressToken);

            Console.WriteLine($"Patch created: {patchFilePath} (GameCodes: {string.Join(", ", metadata.GameCodes)})");
            return 0;
        }

        private static async Task<int> ApplyPatchAsync(string sourceRomPath, string patchFilePath, string outputRomPath, RomType romType, CtrRomFormat? outputFormat)
        {
            if (!RomPatcherService.IsDsPatch(patchFilePath))
            {
                if (outputFormat.HasValue)
                {
                    Console.Error.WriteLine("Error: Output format option cannot be used with xdelta/vcdiff patches.");
                    return 1;
                }

                return await ApplyVcDiffPatchAsync(sourceRomPath, patchFilePath, outputRomPath);
            }

            if (romType == RomType.Nds && outputFormat.HasValue)
            {
                Console.Error.WriteLine("Error: Output format option is only supported when saving a 3DS ROM.");
                return 1;
            }

            Console.WriteLine(romType == RomType.Nds ? "Loading NDS ROM and patch..." : "Loading 3DS ROM and patch...");
            var applyProgressToken = CreateConsoleProgressToken();
            var saveProgressToken = CreateConsoleProgressToken("Saving ROM...");
            await RomPatcherService.ApplyModToRomAsync(sourceRomPath, patchFilePath, outputRomPath, outputFormat, applyProgressToken, saveProgressToken);

            Console.WriteLine($"Patched ROM saved: {outputRomPath}");
            return 0;
        }

        private static async Task<int> ApplyVcDiffPatchAsync(string sourceRomPath, string patchFilePath, string outputRomPath)
        {
            Console.WriteLine("Applying xdelta/vcdiff patch...");

            VCDiffResult result;
            long bytesWritten;
            using (var sourceStream = File.OpenRead(sourceRomPath))
            using (var patchStream = File.OpenRead(patchFilePath))
            using (var outputStream = File.Create(outputRomPath))
            {
                (result, bytesWritten) = await RomPatcherService.ApplyVcDiffAsync(sourceStream, patchStream, outputStream);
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
