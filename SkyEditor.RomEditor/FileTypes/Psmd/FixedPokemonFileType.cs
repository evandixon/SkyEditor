using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class FixedPokemonFileType : BinaryFileTypeBase<FixedPokemonViewModel>
    {
        public override string Name => "PSMD/GTI Fixed Pokemon";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => FixedPokemon.IsOfType(file, file.Filename);

        public override async Task<FixedPokemonViewModel> Load(BinaryFile file)
        {
            return new FixedPokemonViewModel(await FixedPokemon.OpenFile(file).ConfigureAwait(false));
        }

        public override Task<BinaryFile> SaveAsNew(FixedPokemonViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().ToByteArray()));
        }
    }
}
