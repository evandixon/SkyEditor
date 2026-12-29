using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class ItemSPFileType : BinaryFileTypeBase<ItemSPViewModel>
    {
        public override string Name => "Explorers item_s_p.bin";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "item_s_p.bin");

        public override async Task<ItemSPViewModel> Load(BinaryFile file)
        {
            return new ItemSPViewModel(ItemSP.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)));
        }

        public override Task<BinaryFile> SaveAsNew(ItemSPViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().ToByteArray()));
        }
    }
}
