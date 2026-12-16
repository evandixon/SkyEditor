using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Rescue.Structures;
using SkyEditor.RomEditor.ViewModels.Rescue;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Rescue
{
    public class SBinFileType : BinaryFileTypeBase<SBinViewModel>
    {
        public override string Name => "Rescue Team SBin Archive";
        public override List<string> FileExtensions { get; } = ["sbin"];

        public override async Task<SBinViewModel> Load(BinaryFile file)
        {
            var bytes = await ReadAllBytesAsync(file).ConfigureAwait(false);
            var memFs = new InMemoryFileSystem();
            memFs.WriteAllBytes("/file.sbin", bytes);
            return new SBinViewModel(await SBin.OpenFile("/file.sbin", memFs).ConfigureAwait(false));
        }

        public override Task<BinaryFile> SaveAsNew(SBinViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().GetBytes()));
        }
    }
}
