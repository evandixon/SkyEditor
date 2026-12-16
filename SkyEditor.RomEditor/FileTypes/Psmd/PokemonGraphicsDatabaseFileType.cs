using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class PokemonGraphicsDatabaseFileType : BinaryFileTypeBase<PokemonGraphicsDatabaseViewModel>
    {
        public override string Name => "PSMD Graphics Database (PGDB)";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => PokemonGraphicsDatabase.IsOfType(file);

        public override async Task<PokemonGraphicsDatabaseViewModel> Load(BinaryFile file)
        {
            return new PokemonGraphicsDatabaseViewModel(
                new PokemonGraphicsDatabase(await ReadAllBytesAsync(file).ConfigureAwait(false)));
        }

        public override Task<BinaryFile> SaveAsNew(PokemonGraphicsDatabaseViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().ToByteArray()));
        }
    }
}
