using SkyEditor.Core;
using SkyEditor.DsRomPatcher.ViewModels;
using SkyEditor.IO.Binary;

namespace SkyEditor.DsRomPatcher
{
    public class DsRomPatcherModule : SkyEditorModule
    {
        public static FileType ModFileType { get; } = new FileType
        {
            Name = "DS/3DS Mod Patch",
            FileExtensions = ["zip"],
            FileMimeTypes = ["application/zip"],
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

        public override IEnumerable<FileType> FileTypes { get; } = new[]
        {
            ModFileType
        };
    }
}
