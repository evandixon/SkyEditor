using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Rescue.Structures;
using SkyEditor.RomEditor.ViewModels.Rescue;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Rescue
{
    public class BlueNorthAmericanArm9BinFileType : BinaryFileTypeBase<BlueNorthAmericanArm9BinViewModel>
    {
        public override string Name => "Rescue Team ARM9 Binary (US)";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file)
        {
            return Task.FromResult(
                string.Equals(Path.GetFileName(file.Filename), "arm9.bin", StringComparison.OrdinalIgnoreCase) &&
                file.Length > 0xC0B78);
        }

        public override async Task<BlueNorthAmericanArm9BinViewModel> Load(BinaryFile file)
        {
            return new BlueNorthAmericanArm9BinViewModel(
                new BlueNorthAmericanArm9Bin(new BinaryFile(await ReadAllBytesAsync(file).ConfigureAwait(false))));
        }

        public override async Task<BinaryFile> SaveAsNew(BlueNorthAmericanArm9BinViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return await SaveUsingTempFileSystemAsync((dest, fs) => file.ToModel().Save(dest, fs)).ConfigureAwait(false);
        }
    }
}
