using SkyEditor.Core;
using SkyEditor.DsRomPatcher.ViewModels;
using SkyEditor.IO.Binary;

namespace SkyEditor.DsRomPatcher
{
    public class DsRomPatcherModule : SkyEditorModule
    {
        public static FileType ModFileType { get; } = new FileType
        {
            Name = "SkyEditor Mod Patch",
            FileExtensions = ["skymod"],
            FileMimeTypes = ["application/skymod"],
            CanLoadDelegate = file => RomPatcherService.IsDsPatchAsync(file),
            LoadDelegate = async file =>
            {
                var bytes = await file.ReadArrayAsync();
                return await ModFileViewModel.LoadAsync(bytes);
            },
            SaveAsNewDelegate = async (file, _) =>
            {
                if (file is not ModFileViewModel vm)
                {
                    throw new ArgumentException("File must be ModFileViewModel", nameof(file));
                }

                return new BinaryFile(await vm.GetBytesAsync());
            }
        };

        public static FileType XdeltaFileType { get; } = new FileType
        {
            Name = "xdelta Patch",
            FileExtensions = ["xdelta"],
            FileMimeTypes = ["application/octet-stream"],
            CanLoadDelegate = file => Task.FromResult(
                string.Equals(Path.GetExtension(file.Filename), ".xdelta", StringComparison.OrdinalIgnoreCase)),
            LoadDelegate = async file => new XdeltaPatchViewModel(
                Path.GetFileName(file.Filename) ?? "patch.xdelta",
                await file.ReadArrayAsync(),
                file.Filename),
            SaveAsNewDelegate = (file, _) =>
            {
                if (file is not XdeltaPatchViewModel vm)
                {
                    throw new ArgumentException("File must be XdeltaPatchViewModel", nameof(file));
                }

                return Task.FromResult(new BinaryFile(vm.PatchBytes));
            }
        };

        public override IEnumerable<FileType> FileTypes { get; } = new[]
        {
            ModFileType,
            XdeltaFileType
        };
    }
}
