using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class MappaFileType : BinaryFileTypeBase<MappaViewModel>
    {
        public override string Name => "Explorers mappa_s.bin";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "mappa_s.bin");

        public override async Task<MappaViewModel> Load(BinaryFile file)
        {
            return new MappaViewModel(await Mappa.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)).ConfigureAwait(false));
        }

        public override Task<BinaryFile> SaveAsNew(MappaViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().ToByteArray()));
        }
    }
}
