using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class DungeonDataInfoFileType : BinaryFileTypeBase<DungeonDataInfoViewModel>
    {
        public override string Name => "PSMD Dungeon Data Info";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "dungeon_data_info.bin");

        public override async Task<DungeonDataInfoViewModel> Load(BinaryFile file)
        {
            return new DungeonDataInfoViewModel(await DungeonDataInfo.OpenFile(file).ConfigureAwait(false));
        }
    }
}
