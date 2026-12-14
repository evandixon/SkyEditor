using SkyEditor.Core;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.ViewModels;

namespace SkyEditor.RomEditor
{
    public class RomEditorModule : SkyEditorModule
    {
        public static FileType NdsRomFileType { get; } = new FileType
            {
                Name = "Nintendo DS ROM",
                FileExtensions = ["nds"],
                FileMimeTypes = ["application/x-nintendo-ds-rom"],
                CanLoadDelegate = file => NdsRom.IsOfType(file),
                LoadDelegate = async file => new NdsRomViewModel(await NdsRom.LoadFromFile(file)),
                SaveAsNewDelegate = async (file, progressReportToken) =>
                {
                    if (file is not NdsRomViewModel vm)
                    {
                        throw new ArgumentException("File must be NdsRomViewModel", nameof(file));
                    }

                    var rom = vm.ToModel();
                    var memFs = new InMemoryFileSystem();
                    await rom.Save("/rom.nds", memFs, progressReportToken);
                    return new BinaryFile(memFs.ReadAllBytes("/rom.nds"));
                },
                SaveToDelegate = async (file, destination, progressReportToken) =>
                {
                    if (file is not NdsRomViewModel vm)
                    {
                        throw new ArgumentException("File must be NdsRomViewModel", nameof(file));
                    }

                    var tempPath = Path.Combine(Path.GetTempPath(), $"SkyEditor_RomSave_{Guid.NewGuid()}.nds");
                    try
                    {
                        await vm.ToModel().Save(tempPath, progressReportToken);

                        using var fs = File.OpenRead(tempPath);
                        destination.SetLength(fs.Length);
                        var buffer = new byte[81920];
                        long offset = 0;
                        int bytesRead;
                        while ((bytesRead = await fs.ReadAsync(buffer)) > 0)
                        {
                            await destination.WriteAsync(offset, buffer.AsMemory(0, bytesRead));
                            offset += bytesRead;
                        }
                    }
                    finally
                    {
                        if (File.Exists(tempPath))
                        {
                            File.Delete(tempPath);
                        }
                    }
                },
                SaveToFileDelegate = async (file, filename, progressReportToken) =>
                {
                    if (file is not NdsRomViewModel vm)
                    {
                        throw new ArgumentException("File must be NdsRomViewModel", nameof(file));
                    }

                    await vm.ToModel().Save(filename, progressReportToken);
                }
        };

        public override IEnumerable<FileType> FileTypes { get; } = new[]
        {
            NdsRomFileType
        };
    }
}
