using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class FarcFat5FileType : BinaryFileTypeBase<FarcFat5ViewModel>
    {
        public override string Name => "PSMD/GTI FARC FAT5";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override async Task<FarcFat5ViewModel> Load(BinaryFile file)
        {
            return new FarcFat5ViewModel(
                await FarcFat5.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)).ConfigureAwait(false));
        }

        public override Task<BinaryFile> SaveAsNew(FarcFat5ViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().GetRawData()));
        }
    }
}
