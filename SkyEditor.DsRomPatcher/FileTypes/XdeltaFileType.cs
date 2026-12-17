using SkyEditor.Core.FileTypes;
using SkyEditor.DsRomPatcher.ViewModels;
using SkyEditor.IO.Binary;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.DsRomPatcher.FileTypes
{
    public class XdeltaFileType : FileTypeBase<XdeltaPatchViewModel>
    {
        public override string Name => "xdelta Patch";
        public override List<string> FileExtensions { get; } = ["xdelta"];
        public override List<string> FileMimeTypes { get; } = ["application/octet-stream"];

        public override Task<bool> CanLoad(BinaryFile file)
        {
            return Task.FromResult(
                string.Equals(Path.GetExtension(file.Filename), ".xdelta", StringComparison.OrdinalIgnoreCase));
        }

        public override async Task<XdeltaPatchViewModel> Load(BinaryFile file)
        {
            return new XdeltaPatchViewModel(
                Path.GetFileName(file.Filename) ?? "patch.xdelta",
                await file.ReadArrayAsync(),
                file.Filename);
        }

        public override Task<BinaryFile> SaveAsNew(XdeltaPatchViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.PatchBytes));
        }
    }
}
