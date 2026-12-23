using SkyEditor.Core;
using SkyEditor.CtrToolkit;
using SkyEditor.CtrToolkit.Ctr;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.ViewModels.Ctr;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Ctr
{
    public class ThreeDsRomFileType : BinaryFileTypeBase<ThreeDsRomViewModel>
    {
        private readonly SkyEditorOptions? options;

        public ThreeDsRomFileType(SkyEditorOptions? options = null)
        {
            this.options = options;
        }

        public override string Name => "Nintendo 3DS ROM";
        public override List<string> FileExtensions { get; } = ["3ds", "cci", "cia"];
        public override List<string> FileMimeTypes { get; } = ["application/x-nintendo-3ds-rom"];

        public override Task<bool> CanLoad(BinaryFile file) => ThreeDsRom.IsThreeDsRom(file);

        public override async Task<ThreeDsRomViewModel> Load(BinaryFile file)
        {
            var format = await CiaFile.IsCia(file) ? CtrRomFormat.Cia : CtrRomFormat.Ncsd;
            return new ThreeDsRomViewModel(await ThreeDsRom.LoadFromFile(file), format, options);
        }

        public override async Task<BinaryFile> SaveAsNew(ThreeDsRomViewModel file, ProgressReportToken? progressReportToken = null)
        {
            await file.PrepareForSaveAsync().ConfigureAwait(false);
            var rom = file.ToModel();
            var memFs = new InMemoryFileSystem();
            var extension = GetExtensionForFormat(file.Format);
            var path = $"/rom.{extension}";
            await rom.Save(path, file.Format, memFs, progressReportToken);
            return new BinaryFile(memFs.ReadAllBytes(path));
        }

        public override async Task SaveTo(ThreeDsRomViewModel file, BinaryFile destination, ProgressReportToken? progressReportToken = null)
        {
            await file.PrepareForSaveAsync().ConfigureAwait(false);
            await SaveToTempFileAndCopyAsync(
                destination,
                GetExtensionForFormat(file.Format),
                tempPath => file.ToModel().Save(tempPath, file.Format, progressReportToken));
        }

        public override async Task SaveToFile(ThreeDsRomViewModel file, string filename, ProgressReportToken? progressReportToken = null)
        {
            await file.PrepareForSaveAsync().ConfigureAwait(false);
            var format = GetFormatForFilename(filename, file.Format);
            await file.ToModel().Save(filename, format, progressReportToken);
        }

        private static string GetExtensionForFormat(CtrRomFormat format)
        {
            return format == CtrRomFormat.Cia ? "cia" : "3ds";
        }

        private static CtrRomFormat GetFormatForFilename(string filename, CtrRomFormat defaultFormat)
        {
            return Path.GetExtension(filename).ToLowerInvariant() switch
            {
                ".cia" => CtrRomFormat.Cia,
                ".3ds" or ".cci" => CtrRomFormat.Ncsd,
                _ => defaultFormat
            };
        }
    }
}
