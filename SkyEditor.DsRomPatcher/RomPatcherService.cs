using SkyEditor.CtrToolkit;
using SkyEditor.CtrToolkit.Ctr;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.Utilities.AsyncFor;
using System.IO.Compression;
using VCDiff.Decoders;
using VCDiff.Includes;

namespace SkyEditor.DsRomPatcher
{
    public enum RomType
    {
        None,
        Nds,
        ThreeDs
    }

    public static class RomPatcherService
    {
        public static async Task<RomType> DetectRomTypeAsync(string filePath)
        {
            using var file = new BinaryFile(filePath);
            return await DetectRomTypeAsync(file);
        }

        public static async Task<RomType> DetectRomTypeAsync(BinaryFile file)
        {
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

        public static string GetGameCode(NdsRom rom)
        {
            return rom.Header?.GameCode?.TrimEnd('\0') ?? string.Empty;
        }

        public static string GetGameCode(ThreeDsRom rom)
        {
            var programId = rom.GetPartitionOrDefault(0)?.Header?.ProgramId;
            return programId.HasValue ? programId.Value.ToString("X16") : string.Empty;
        }

        public static async Task<string> GetGameCodeAsync(string filePath)
        {
            using var file = new BinaryFile(filePath);
            return await GetGameCodeAsync(file);
        }

        public static async Task<string> GetGameCodeAsync(BinaryFile file)
        {
            var romType = await DetectRomTypeAsync(file);
            switch (romType)
            {
                case RomType.Nds:
                    using (var ndsRom = await NdsRom.LoadFromFile(file))
                    {
                        return GetGameCode(ndsRom);
                    }
                case RomType.ThreeDs:
                    using (var threeDsRom = await ThreeDsRom.LoadFromFile(file))
                    {
                        return GetGameCode(threeDsRom);
                    }
                default:
                    return string.Empty;
            }
        }

        public static async Task<CtrRomFormat> DetectCtrFormatAsync(string filePath)
        {
            using var file = new BinaryFile(filePath);
            return await DetectCtrFormatAsync(file);
        }

        public static async Task<CtrRomFormat> DetectCtrFormatAsync(BinaryFile file)
        {
            return await CiaFile.IsCia(file) ? CtrRomFormat.Cia : CtrRomFormat.Ncsd;
        }

        public static async Task<CtrRomFormat> GetOutputFormatAsync(string sourceRomPath, string outputRomPath, CtrRomFormat? explicitFormat)
        {
            if (explicitFormat.HasValue)
            {
                return explicitFormat.Value;
            }

            return Path.GetExtension(outputRomPath).ToLowerInvariant() switch
            {
                ".cia" => CtrRomFormat.Cia,
                ".3ds" or ".cci" => CtrRomFormat.Ncsd,
                _ => await DetectCtrFormatAsync(sourceRomPath)
            };
        }

        public static async Task<CtrRomFormat> GetOutputFormatAsync(BinaryFile sourceFile, string outputRomPath, CtrRomFormat? explicitFormat)
        {
            if (explicitFormat.HasValue)
            {
                return explicitFormat.Value;
            }

            return Path.GetExtension(outputRomPath).ToLowerInvariant() switch
            {
                ".cia" => CtrRomFormat.Cia,
                ".3ds" or ".cci" => CtrRomFormat.Ncsd,
                _ => await DetectCtrFormatAsync(sourceFile)
            };
        }

        public static bool IsDsPatch(string filePath)
        {
            try
            {
                using var stream = File.OpenRead(filePath);
                return IsDsPatch(stream);
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        public static bool IsDsPatch(Stream stream)
        {
            try
            {
                using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
                return archive.GetEntry("mod.json") != null;
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        public static async Task<bool> IsDsPatchAsync(BinaryFile file)
        {
            var data = await file.ReadArrayAsync();
            using var stream = new MemoryStream(data);
            return IsDsPatch(stream);
        }

        public static async Task CreateModFromRomsAsync(
            string sourceRomPath,
            string modifiedRomPath,
            string patchFilePath,
            ModMetadata metadata,
            ProgressReportToken? progressReportToken = null)
        {
            var sourceType = await DetectRomTypeAsync(sourceRomPath);
            var modifiedType = await DetectRomTypeAsync(modifiedRomPath);

            if (sourceType == RomType.None || sourceType != modifiedType)
            {
                throw new InvalidOperationException("Source and modified files must be valid ROMs of the same type.");
            }

            if (sourceType == RomType.Nds)
            {
                var sourceRom = await NdsRom.LoadFromFile(sourceRomPath);
                var modifiedRom = await NdsRom.LoadFromFile(modifiedRomPath);
                if (string.IsNullOrEmpty(metadata.GameCode))
                {
                    metadata.GameCode = GetGameCode(sourceRom);
                }
                await ModFile.BuildMod("/", sourceRom.FileSystem, "/", modifiedRom.FileSystem, patchFilePath, PhysicalFileSystem.Instance, metadata, progressReportToken);
            }
            else
            {
                using var sourceRom = await ThreeDsRom.LoadFromFile(sourceRomPath);
                using var modifiedRom = await ThreeDsRom.LoadFromFile(modifiedRomPath);
                if (string.IsNullOrEmpty(metadata.GameCode))
                {
                    metadata.GameCode = GetGameCode(sourceRom);
                }
                await ModFile.BuildMod("/", sourceRom.FileSystem, "/", modifiedRom.FileSystem, patchFilePath, PhysicalFileSystem.Instance, metadata, progressReportToken);
            }
        }

        public static async Task CreateModFromRomsAsync(
            BinaryFile sourceRomFile,
            BinaryFile modifiedRomFile,
            string outputModFilename,
            IFileSystem outputFileSystem,
            ModMetadata metadata,
            ProgressReportToken? progressReportToken = null)
        {
            var sourceType = await DetectRomTypeAsync(sourceRomFile);
            var modifiedType = await DetectRomTypeAsync(modifiedRomFile);

            if (sourceType == RomType.None || sourceType != modifiedType)
            {
                throw new InvalidOperationException("Source and modified files must be valid ROMs of the same type.");
            }

            if (sourceType == RomType.Nds)
            {
                var sourceRom = await NdsRom.LoadFromFile(sourceRomFile);
                var modifiedRom = await NdsRom.LoadFromFile(modifiedRomFile);
                if (string.IsNullOrEmpty(metadata.GameCode))
                {
                    metadata.GameCode = GetGameCode(sourceRom);
                }
                await ModFile.BuildMod("/", sourceRom.FileSystem, "/", modifiedRom.FileSystem, outputModFilename, outputFileSystem, metadata, progressReportToken);
            }
            else
            {
                using var sourceRom = await ThreeDsRom.LoadFromFile(sourceRomFile);
                using var modifiedRom = await ThreeDsRom.LoadFromFile(modifiedRomFile);
                if (string.IsNullOrEmpty(metadata.GameCode))
                {
                    metadata.GameCode = GetGameCode(sourceRom);
                }
                await ModFile.BuildMod("/", sourceRom.FileSystem, "/", modifiedRom.FileSystem, outputModFilename, outputFileSystem, metadata, progressReportToken);
            }
        }

        public static async Task ApplyModToRomAsync(
            string sourceRomPath,
            string patchFilePath,
            string outputRomPath,
            CtrRomFormat? outputFormat = null,
            ProgressReportToken? applyProgressToken = null,
            ProgressReportToken? saveProgressToken = null)
        {
            using var modZipStream = File.OpenRead(patchFilePath);
            using var modZip = new ZipArchive(modZipStream, ZipArchiveMode.Read);
            var modZipFs = new ZipFileSystem(modZip);
            var modFile = await ModFile.Load("/", modZipFs);

            var romType = await DetectRomTypeAsync(sourceRomPath);
            if (romType == RomType.Nds)
            {
                var rom = await NdsRom.LoadFromFile(sourceRomPath);
                await modFile.ApplyPatch(Path.GetTempPath(), "/", rom.FileSystem, [], applyProgressToken);
                await rom.Save(outputRomPath, PhysicalFileSystem.Instance, saveProgressToken);
            }
            else if (romType == RomType.ThreeDs)
            {
                var format = await GetOutputFormatAsync(sourceRomPath, outputRomPath, outputFormat);
                using var rom = await ThreeDsRom.LoadFromFile(sourceRomPath);
                await modFile.ApplyPatch(Path.GetTempPath(), "/", rom.FileSystem, [], applyProgressToken);
                await rom.Save(outputRomPath, format, PhysicalFileSystem.Instance, saveProgressToken);
            }
            else
            {
                throw new InvalidOperationException($"'{sourceRomPath}' is not a valid NDS or 3DS ROM.");
            }
        }

        public static async Task ApplyModToRomAsync(
            BinaryFile sourceRomFile,
            ModFile modFile,
            string outputRomFilename,
            IFileSystem outputFileSystem,
            CtrRomFormat? outputFormat = null,
            ProgressReportToken? applyProgressToken = null,
            ProgressReportToken? saveProgressToken = null)
        {
            var romType = await DetectRomTypeAsync(sourceRomFile);
            if (romType == RomType.Nds)
            {
                var rom = await NdsRom.LoadFromFile(sourceRomFile);
                await modFile.ApplyPatch(Path.GetTempPath(), "/", rom.FileSystem, [], applyProgressToken);
                await rom.Save(outputRomFilename, outputFileSystem, saveProgressToken);
            }
            else if (romType == RomType.ThreeDs)
            {
                var format = await GetOutputFormatAsync(sourceRomFile, outputRomFilename, outputFormat);
                using var rom = await ThreeDsRom.LoadFromFile(sourceRomFile);
                await modFile.ApplyPatch(Path.GetTempPath(), "/", rom.FileSystem, [], applyProgressToken);
                await rom.Save(outputRomFilename, format, outputFileSystem, saveProgressToken);
            }
            else
            {
                throw new InvalidOperationException("The selected file is not a valid NDS or 3DS ROM.");
            }
        }

        public static async Task<IReadOnlyList<string>> ApplyModToLayeredFsAsync(
            BinaryFile sourceRomFile,
            ModFile modFile,
            IFileSystem targetFileSystem,
            string targetDirectory,
            ProgressReportToken? applyProgressToken = null)
        {
            var romType = await DetectRomTypeAsync(sourceRomFile);
            if (romType != RomType.ThreeDs)
            {
                throw new InvalidOperationException("LayeredFS output is only supported for 3DS ROMs.");
            }

            using var rom = await ThreeDsRom.LoadFromFile(sourceRomFile);
            var modifiedFiles = await modFile.ApplyPatch(Path.GetTempPath(), "/", rom.FileSystem, [], applyProgressToken);
            var allChangedFiles = (modFile.ModDetails.ToAdd ?? [])
                .Concat(modifiedFiles)
                .Select(p => p.Replace('\\', '/').TrimStart('/'))
                .Where(p => !string.IsNullOrEmpty(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            await ExportLayeredFsAsync(rom.FileSystem, allChangedFiles, targetFileSystem, targetDirectory);
            return allChangedFiles;
        }

        public static async Task ExportLayeredFsAsync(
            IFileSystem romFileSystem,
            IEnumerable<string> relativePaths,
            IFileSystem targetFileSystem,
            string targetDirectory)
        {
            if (!targetFileSystem.DirectoryExists(targetDirectory))
            {
                targetFileSystem.CreateDirectory(targetDirectory);
            }

            foreach (var relativePath in relativePaths)
            {
                var normalized = relativePath.Replace('\\', '/').TrimStart('/');
                var sourcePath = "/" + normalized;
                if (!romFileSystem.FileExists(sourcePath))
                {
                    continue;
                }

                var destPath = Path.Combine(targetDirectory, normalized);
                var destDir = Path.GetDirectoryName(destPath);
                if (!string.IsNullOrEmpty(destDir) && !targetFileSystem.DirectoryExists(destDir))
                {
                    targetFileSystem.CreateDirectory(destDir);
                }

                using var sourceStream = romFileSystem.OpenFileReadOnly(sourcePath);
                using var destStream = targetFileSystem.OpenFileWriteOnly(destPath);
                destStream.SetLength(0);
                await sourceStream.CopyToAsync(destStream);
            }
        }

        public static async Task<(VCDiffResult Result, long BytesWritten)> ApplyVcDiffAsync(
            Stream sourceStream,
            Stream patchStream,
            Stream outputStream)
        {
            using var decoder = new VcDecoder(sourceStream, patchStream, outputStream, int.MaxValue, disableChecksums: true);
            return await decoder.DecodeAsync();
        }
    }
}
