using SkyEditor.Core;
using SkyEditor.CtrToolkit;
using SkyEditor.CtrToolkit.Ctr;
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

                await SaveToTempFileAndCopyAsync(
                    destination,
                    "nds",
                    tempPath => vm.ToModel().Save(tempPath, progressReportToken));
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

        public static FileType ThreeDsRomFileType { get; } = new FileType
        {
            Name = "Nintendo 3DS ROM",
            FileExtensions = ["3ds", "cci", "cia"],
            FileMimeTypes = ["application/x-nintendo-3ds-rom"],
            CanLoadDelegate = file => ThreeDsRom.IsThreeDsRom(file),
            LoadDelegate = async file =>
            {
                var format = await CiaFile.IsCia(file) ? CtrRomFormat.Cia : CtrRomFormat.Ncsd;
                return new ThreeDsRomViewModel(await ThreeDsRom.LoadFromFile(file), format);
            },
            SaveAsNewDelegate = async (file, progressReportToken) =>
            {
                if (file is not ThreeDsRomViewModel vm)
                {
                    throw new ArgumentException("File must be ThreeDsRomViewModel", nameof(file));
                }

                var rom = vm.ToModel();
                var memFs = new InMemoryFileSystem();
                var extension = GetExtensionForFormat(vm.Format);
                var path = $"/rom.{extension}";
                await rom.Save(path, vm.Format, memFs, progressReportToken);
                return new BinaryFile(memFs.ReadAllBytes(path));
            },
            SaveToDelegate = async (file, destination, progressReportToken) =>
            {
                if (file is not ThreeDsRomViewModel vm)
                {
                    throw new ArgumentException("File must be ThreeDsRomViewModel", nameof(file));
                }

                await SaveToTempFileAndCopyAsync(
                    destination,
                    GetExtensionForFormat(vm.Format),
                    tempPath => vm.ToModel().Save(tempPath, vm.Format, progressReportToken));
            },
            SaveToFileDelegate = async (file, filename, progressReportToken) =>
            {
                if (file is not ThreeDsRomViewModel vm)
                {
                    throw new ArgumentException("File must be ThreeDsRomViewModel", nameof(file));
                }

                var format = GetFormatForFilename(filename, vm.Format);
                await vm.ToModel().Save(filename, format, progressReportToken);
            }
        };

        public static EditorMenuItem ExtractRomMenuItem { get; } = new EditorMenuItem
        {
            Text = "Extract ROM",
            Icon = "folder_zip",
            ParentPath = ["Utilities"],
            IsVisibleDelegate = viewModel => viewModel is IUnpackableRomViewModel,
            ClickDelegate = async context =>
            {
                if (context.ViewModel is not IUnpackableRomViewModel romViewModel || context.InteractionService == null)
                {
                    return;
                }

                if (!context.InteractionService.SupportsFolderPicker)
                {
                    await context.InteractionService.ShowMessageAsync(
                        "Extract ROM",
                        "Extracting a ROM to a folder is only supported in Electron mode.");
                    return;
                }

                var directory = await context.InteractionService.PickFolderAsync("Select destination folder for extracted ROM");
                if (string.IsNullOrEmpty(directory))
                {
                    return;
                }

                await context.InteractionService.RunWithProgressAsync(
                    "Extracting ROM",
                    $"Extracting ROM to '{directory}'...",
                    token => romViewModel.Unpack(directory, token));
            }
        };

        public override IEnumerable<FileType> FileTypes { get; } = new[]
        {
            NdsRomFileType,
            ThreeDsRomFileType
        };

        public override IEnumerable<EditorMenuItem> MenuItems { get; } = new[]
        {
            ExtractRomMenuItem
        };

        private static string GetExtensionForFormat(CtrRomFormat format)
        {
            return format == CtrRomFormat.Cia ? "cia" : "3ds";
        }

        private static CtrRomFormat GetFormatForFilename(string filename, CtrRomFormat defaultFormat)
        {
            return Path.GetExtension(filename).ToLowerInvariant() switch
            {
                ".cia" => CtrRomFormat.Cia,
                ".3ds" or ".cci" => CtrRomFormat.Ncsd,
                _ => defaultFormat
            };
        }

        private static async Task SaveToTempFileAndCopyAsync(
            BinaryFile destination,
            string extension,
            Func<string, Task> saveAction)
        {
            var tempPath = Path.Combine(Path.GetTempPath(), $"SkyEditor_RomSave_{Guid.NewGuid()}.{extension}");
            try
            {
                await saveAction(tempPath);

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
        }
    }
}
