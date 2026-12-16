using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class WazaDataInfoFileType : BinaryFileTypeBase<WazaDataInfoViewModel>
    {
        public override string Name => "PSMD Waza Data Info";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "waza_data_info.bin");

        public override async Task<WazaDataInfoViewModel> Load(BinaryFile file)
        {
            return new WazaDataInfoViewModel(await WazaDataInfo.OpenFile(file).ConfigureAwait(false));
        }
    }
}
