using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class BGRSFileType : BinaryFileTypeBase<BGRSViewModel>
    {
        public override string Name => "PSMD BGRS Model/Animation";
        public override List<string> FileExtensions { get; } = ["bgrs"];

        public override Task<bool> CanLoad(BinaryFile file) => BGRS.IsOfType(file);

        public override async Task<BGRSViewModel> Load(BinaryFile file)
        {
            return new BGRSViewModel(new BGRS(await ReadAllBytesAsync(file).ConfigureAwait(false)));
        }

        public override Task<BinaryFile> SaveAsNew(BGRSViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().GetRawData()));
        }
    }
}
