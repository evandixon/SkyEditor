using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class MonsterMDFileType : BinaryFileTypeBase<MonsterMDFileViewModel>
    {
        public override string Name => "Explorers monster.md";
        public override List<string> FileExtensions { get; } = ["md"];

        public override async Task<bool> CanLoad(BinaryFile file)
        {
            return file.Length >= 4 && await file.ReadInt32Async(0).ConfigureAwait(false) == 0x0000444D;
        }

        public override async Task<MonsterMDFileViewModel> Load(BinaryFile file)
        {
            return new MonsterMDFileViewModel(MonsterMDFile.FromBytes(await ReadAllBytesAsync(file).ConfigureAwait(false)));
        }
    }
}
