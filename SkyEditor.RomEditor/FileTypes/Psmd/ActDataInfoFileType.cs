using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class ActDataInfoFileType : BinaryFileTypeBase<ActDataInfoViewModel>
    {
        public override string Name => "PSMD Act Data Info";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "act_data_info.bin");

        public override async Task<ActDataInfoViewModel> Load(BinaryFile file)
        {
            return new ActDataInfoViewModel(await ActDataInfo.OpenFile(file).ConfigureAwait(false));
        }
    }
}
