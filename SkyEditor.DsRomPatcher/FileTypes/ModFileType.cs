using SkyEditor.Core.FileTypes;
using SkyEditor.DsRomPatcher.ViewModels;
using SkyEditor.IO.Binary;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.DsRomPatcher.FileTypes
{
    public class ModFileType : FileTypeBase<ModFileViewModel>
    {
        public override string Name => "SkyEditor Mod Patch";
        public override List<string> FileExtensions { get; } = ["skymod"];
        public override List<string> FileMimeTypes { get; } = ["application/skymod"];

        public override Task<bool> CanLoad(BinaryFile file)
        {
            return RomPatcherService.IsDsPatchAsync(file);
        }

        public override async Task<ModFileViewModel> Load(BinaryFile file)
        {
            var bytes = await file.ReadArrayAsync();
            return await ModFileViewModel.LoadAsync(bytes);
        }

        public override async Task<BinaryFile> SaveAsNew(ModFileViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return new BinaryFile(await file.GetBytesAsync());
        }
    }
}
