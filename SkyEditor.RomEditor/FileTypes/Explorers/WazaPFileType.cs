using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class WazaPFileType : BinaryFileTypeBase<WazaPViewModel>
    {
        public override string Name => "Explorers waza_p.bin";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "waza_p.bin");

        public override async Task<WazaPViewModel> Load(BinaryFile file)
        {
            return new WazaPViewModel(await WazaP.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)).ConfigureAwait(false));
        }
    }
}
