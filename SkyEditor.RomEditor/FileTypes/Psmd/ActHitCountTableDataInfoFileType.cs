using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class ActHitCountTableDataInfoFileType : BinaryFileTypeBase<ActHitCountTableDataInfoViewModel>
    {
        public override string Name => "PSMD Act Hit Count Table";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "act_hit_count_table_data_info.bin");

        public override async Task<ActHitCountTableDataInfoViewModel> Load(BinaryFile file)
        {
            return new ActHitCountTableDataInfoViewModel(await ActHitCountTableDataInfo.OpenFile(file).ConfigureAwait(false));
        }
    }
}
