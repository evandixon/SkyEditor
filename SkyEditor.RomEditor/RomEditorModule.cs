using SkyEditor.Core;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.Domain.Explorers.Script;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels;

namespace SkyEditor.RomEditor
{
    public class RomEditorModule : SkyEditorModule
    {
        private static FileType CreateUnimplementedModelFileType(string name, List<string> extensions, Func<BinaryFile, Task<bool>>? canLoadDelegate = null)
        {
            return new FileType
            {
                Name = name,
                FileExtensions = extensions,
                FileMimeTypes = ["application/octet-stream"],
                CanLoadDelegate = canLoadDelegate ?? (_ => Task.FromResult(false)),
                LoadDelegate = _ => throw new NotImplementedException("ViewModels are not implemented yet."),
                SaveAsNewDelegate = (_, _) => throw new NotImplementedException("ViewModels are not implemented yet.")
            };
        }

        public override IEnumerable<FileType> FileTypes { get; } = new[]
        {
            new FileType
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
            },
            CreateUnimplementedModelFileType("Rescue Team SBin Archive", ["sbin"]),
            CreateUnimplementedModelFileType("Explorers Script (SSB)", ["ssb"], file => Task.FromResult(Ssb.IsOfType(file.Filename))),
            CreateUnimplementedModelFileType("PSMD/GTI FARC Archive", ["bin"], file => Farc.IsOfType(file)),
            CreateUnimplementedModelFileType("PSMD/GTI FARC FAT5", ["bin"]),
            CreateUnimplementedModelFileType("PSMD BGRS Model/Animation", ["bgrs"], file => BGRS.IsOfType(file)),
            CreateUnimplementedModelFileType("PSMD Graphics Database (PGDB)", ["bin"], file => PokemonGraphicsDatabase.IsOfType(file)),
            CreateUnimplementedModelFileType("PSMD Image 2D Database (SAJD)", ["bin"], file => SAJD.IsOfType(file)),
            CreateUnimplementedModelFileType("PSMD CTE Image", ["cte"], file => CteImage.IsOfType(file)),
            CreateUnimplementedModelFileType("PSMD/GTI Message Bin", ["bin"], file => MessageBin.IsOfType(file)),
            CreateUnimplementedModelFileType("PSMD/GTI Debug Message Bin", ["bin"], file => MessageBinDebug.IsOfType(file)),
            CreateUnimplementedModelFileType("PSMD/GTI Fixed Pokemon", ["bin"], file => FixedPokemon.IsOfType(file, file.Filename)),
            CreateUnimplementedModelFileType("GTI Actor Data Info", ["bin"]),
            CreateUnimplementedModelFileType("PSMD Actor Data Info", ["bin"])
        };
    }
}
