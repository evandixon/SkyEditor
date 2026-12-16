using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class FarcFileType : BinaryFileTypeBase<FarcViewModel>
    {
        public override string Name => "PSMD/GTI FARC Archive";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => Farc.IsOfType(file);

        public override async Task<FarcViewModel> Load(BinaryFile file)
        {
            var bytes = await ReadAllBytesAsync(file).ConfigureAwait(false);
            var memFs = new InMemoryFileSystem();
            var path = "/" + (Path.GetFileName(file.Filename) ?? "archive.bin");
            memFs.WriteAllBytes(path, bytes);
            return new FarcViewModel(await Farc.OpenFile(path, memFs).ConfigureAwait(false));
        }

        public override async Task<BinaryFile> SaveAsNew(FarcViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return await SaveUsingTempFileSystemAsync((dest, fs) => file.ToModel().Save(dest, fs)).ConfigureAwait(false);
        }
    }
}
