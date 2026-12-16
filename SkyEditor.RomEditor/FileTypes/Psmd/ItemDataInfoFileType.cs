using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class ItemDataInfoFileType : BinaryFileTypeBase<ItemDataInfoViewModel>
    {
        public override string Name => "PSMD Item Data Info";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "item_data_info.bin");

        public override async Task<ItemDataInfoViewModel> Load(BinaryFile file)
        {
            return new ItemDataInfoViewModel(await ItemDataInfo.OpenFile(file).ConfigureAwait(false));
        }
    }
}
