using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class PokemonFormDatabaseFileType : BinaryFileTypeBase<PokemonFormDatabaseViewModel>
    {
        public override string Name => "PSMD Pokemon Form Database";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "pokemon_form_database.bin");

        public override async Task<PokemonFormDatabaseViewModel> Load(BinaryFile file)
        {
            return new PokemonFormDatabaseViewModel(new PokemonFormDatabase(await ReadAllBytesAsync(file).ConfigureAwait(false)));
        }
    }
}
