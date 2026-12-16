using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class DatabaseBinFileType : BinaryFileTypeBase<DatabaseBinViewModel>
    {
        public override string Name => "PSMD Database Bin";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override async Task<DatabaseBinViewModel> Load(BinaryFile file)
        {
            return new DatabaseBinViewModel(await DatabaseBin.OpenFile(file).ConfigureAwait(false));
        }
    }
}
