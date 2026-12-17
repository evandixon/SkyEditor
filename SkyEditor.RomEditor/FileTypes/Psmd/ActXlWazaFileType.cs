using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class ActXlWazaFileType : BinaryFileTypeBase<ActXlWazaViewModel>
    {
        public override string Name => "PSMD Act XL Waza";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override async Task<ActXlWazaViewModel> Load(BinaryFile file)
        {
            return new ActXlWazaViewModel(await ActXlWaza.OpenFile(file).ConfigureAwait(false));
        }
    }
}
