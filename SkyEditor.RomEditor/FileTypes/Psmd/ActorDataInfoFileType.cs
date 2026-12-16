using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class ActorDataInfoFileType : BinaryFileTypeBase<ActorDataInfoViewModel>
    {
        public override string Name => "PSMD Actor Data Info";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "pokemon_actor_data_info.bin");

        public override async Task<ActorDataInfoViewModel> Load(BinaryFile file)
        {
            return new ActorDataInfoViewModel(await ActorDataInfo.OpenFile(file).ConfigureAwait(false));
        }

        public override Task<BinaryFile> SaveAsNew(ActorDataInfoViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().ToByteArray()));
        }
    }
}
