using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Gti.Structures;
using SkyEditor.RomEditor.ViewModels.Gti;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Gti
{
    public class ActorDataInfoGtiFileType : BinaryFileTypeBase<ActorDataInfoGtiViewModel>
    {
        public override string Name => "GTI Actor Data Info";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override async Task<ActorDataInfoGtiViewModel> Load(BinaryFile file)
        {
            return new ActorDataInfoGtiViewModel(
                await ActorDataInfoGti.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)).ConfigureAwait(false));
        }

        public override Task<BinaryFile> SaveAsNew(ActorDataInfoGtiViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().ToByteArray()));
        }
    }
}
