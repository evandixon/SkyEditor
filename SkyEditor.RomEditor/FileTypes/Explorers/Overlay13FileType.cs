using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class Overlay13FileType : BinaryFileTypeBase<Overlay13ViewModel>
    {
        public override string Name => "Explorers Overlay 13";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "overlay_0013.bin");

        public override async Task<Overlay13ViewModel> Load(BinaryFile file)
        {
            return new Overlay13ViewModel(new Overlay13(await ReadAllBytesAsync(file).ConfigureAwait(false)));
        }

        public override async Task<BinaryFile> SaveAsNew(Overlay13ViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return await SaveUsingTempFileSystemAsync((dest, fs) => file.ToModel().Save(dest, fs)).ConfigureAwait(false);
        }
    }
}
