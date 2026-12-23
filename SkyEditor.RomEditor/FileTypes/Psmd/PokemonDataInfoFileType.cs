using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class PokemonDataInfoFileType : BinaryFileTypeBase<PokemonDataInfoViewModel>
    {
        public override string Name => "PSMD Pokemon Data Info";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "pokemon_data_info.bin");

        public override async Task<PokemonDataInfoViewModel> Load(BinaryFile file)
        {
            return new PokemonDataInfoViewModel(new PokemonDataInfo(await ReadAllBytesAsync(file).ConfigureAwait(false)));
        }
    }
}
