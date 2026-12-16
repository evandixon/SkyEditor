using SkyEditor.Core;
using SkyEditor.CtrToolkit;
using SkyEditor.CtrToolkit.Ctr;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.Domain.Explorers.Script;
using SkyEditor.RomEditor.Domain.Explorers.Structures;
using SkyEditor.RomEditor.Domain.Gti.Structures;
using SkyEditor.RomEditor.Domain.Psmd;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using SkyEditor.RomEditor.Domain.Rescue.Structures;
using SkyEditor.RomEditor.Domain.Rtdx;
using SkyEditor.RomEditor.ViewModels;
using SkyEditor.RomEditor.ViewModels.Ctr;
using SkyEditor.RomEditor.ViewModels.Explorers;
using SkyEditor.RomEditor.ViewModels.Gti;
using SkyEditor.RomEditor.ViewModels.Nds;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.RomEditor.ViewModels.Rescue;
using SkyEditor.RomEditor.ViewModels.Rtdx;
using SkyEditor.Utilities.AsyncFor;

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
            SaveAsNewDelegate = SaveNdsRomAsNewAsync,
            SaveToDelegate = SaveNdsRomToAsync,
            SaveToFileDelegate = SaveNdsRomToFileAsync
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

        private static async Task<byte[]> ReadAllBytesAsync(BinaryFile file)
        {
            return await file.ReadArrayAsync(0, (int)file.Length).ConfigureAwait(false);
        }

        private static async Task<BinaryFile> SaveUsingTempFileSystemAsync(Func<string, IFileSystem, Task> saveAction)
        {
            var memFs = new InMemoryFileSystem();
            await saveAction("/output.bin", memFs).ConfigureAwait(false);
            return new BinaryFile(memFs.ReadAllBytes("/output.bin"));
        }

        private static FileType CreateBinaryFileType(
            string name,
            List<string> extensions,
            Func<BinaryFile, Task<object>> loadDelegate,
            Func<BinaryFile, Task<bool>>? canLoadDelegate = null,
            Func<object, ProgressReportToken?, Task<BinaryFile>>? saveAsNewDelegate = null)
        {
            return new FileType
            {
                Name = name,
                FileExtensions = extensions,
                FileMimeTypes = ["application/octet-stream"],
                CanLoadDelegate = canLoadDelegate ?? (_ => Task.FromResult(false)),
                LoadDelegate = loadDelegate,
                SaveAsNewDelegate = saveAsNewDelegate ?? ((_, _) => throw new NotSupportedException($"{name} does not support saving."))
            };
        }

        private static async Task<BinaryFile> SaveNdsRomAsNewAsync(object file, ProgressReportToken? progressReportToken)
        {
            if (file is not NdsRomViewModel vm)
            {
                throw new ArgumentException("File must be NdsRomViewModel", nameof(file));
            }

            var rom = vm.ToModel();
            var memFs = new InMemoryFileSystem();
            await rom.Save("/rom.nds", memFs, progressReportToken);
            return new BinaryFile(memFs.ReadAllBytes("/rom.nds"));
        }

        private static async Task SaveNdsRomToAsync(object file, BinaryFile destination, ProgressReportToken? progressReportToken)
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
        }

        private static async Task SaveNdsRomToFileAsync(object file, string filename, ProgressReportToken? progressReportToken)
        {
            if (file is not NdsRomViewModel vm)
            {
                throw new ArgumentException("File must be NdsRomViewModel", nameof(file));
            }

            await vm.ToModel().Save(filename, progressReportToken);
        }

        public override IEnumerable<FileType> FileTypes { get; } = new[]
        {
            new FileType
            {
                Name = "Pokemon Mystery Dungeon: Explorers of Sky ROM",
                FileExtensions = ["nds"],
                FileMimeTypes = ["application/x-nintendo-ds-rom"],
                CanLoadDelegate = async file =>
                {
                    if (!await NdsRom.IsOfType(file).ConfigureAwait(false) || file.Length < 0x10)
                    {
                        return false;
                    }

                    var headerBytes = await file.ReadArrayAsync(0, 0x10).ConfigureAwait(false);
                    var gameTitle = System.Text.Encoding.ASCII.GetString(headerBytes, 0, 12).TrimEnd('\0').Trim();
                    var gameCode = System.Text.Encoding.ASCII.GetString(headerBytes, 12, 4).TrimEnd('\0').Trim();
                    return string.Equals(gameCode, ExplorersSkyRomViewModel.ExpectedGameCode, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(gameTitle, ExplorersSkyRomViewModel.ExpectedGameTitle, StringComparison.OrdinalIgnoreCase);
                },
                LoadDelegate = async file => new ExplorersSkyRomViewModel(await NdsRom.LoadFromFile(file)),
                SaveAsNewDelegate = SaveNdsRomAsNewAsync,
                SaveToDelegate = SaveNdsRomToAsync,
                SaveToFileDelegate = SaveNdsRomToFileAsync
            },
            NdsRomFileType,
            new FileType
            {
                Name = "Pokemon Mystery Dungeon: Rescue Team DX ROM (Directory)",
                FileExtensions = [],
                FileMimeTypes = ["inode/directory"],
                CanLoadDirectoryDelegate = (path, fs) => Task.FromResult(fs.FileExists(Path.Combine(path, "exefs", "main"))),
                LoadDirectoryDelegate = (path, fs) => Task.FromResult<object>(new RtdxRomViewModel(new RtdxRom(path, fs), fs)),
                SaveAsNewDelegate = (_, _) => throw new NotSupportedException("Saving RTDX ROM to a single BinaryFile is not supported."),
                SaveToFileDelegate = async (file, directory, progressReportToken) =>
                {
                    if (file is not RtdxRomViewModel vm)
                    {
                        throw new ArgumentException("File must be RtdxRomViewModel", nameof(file));
                    }
                    await vm.ToModel().Save(directory, PhysicalFileSystem.Instance).ConfigureAwait(false);
                }
            },
            new FileType
            {
                Name = "Pokemon Super Mystery Dungeon ROM (Directory / 3DS)",
                FileExtensions = ["3ds", "cia"],
                FileMimeTypes = ["application/x-nintendo-3ds-rom"],
                CanLoadDelegate = file => ThreeDsRom.IsThreeDsRom(file),
                LoadDelegate = async file => new PsmdRomViewModel(new PsmdRom(await ThreeDsRom.Load(file).ConfigureAwait(false))),
                CanLoadDirectoryDelegate = (path, fs) => Task.FromResult(
                    fs.FileExists(Path.Combine(path, "ExeFS", "code.bin")) ||
                    fs.FileExists(Path.Combine(path, "RomFS", "pokemon_graphics_database.bin"))),
                LoadDirectoryDelegate = (path, fs) => Task.FromResult<object>(new PsmdRomViewModel(new PsmdRom(path, fs), fs)),
                SaveAsNewDelegate = (_, _) => throw new NotSupportedException("Saving PSMD ROM to a single BinaryFile is not supported.")
            },
            ThreeDsRomFileType,
            CreateBinaryFileType(
                "Rescue Team ARM9 Binary (US)",
                ["bin"],
                async file => new BlueNorthAmericanArm9BinViewModel(new BlueNorthAmericanArm9Bin(new BinaryFile(await ReadAllBytesAsync(file).ConfigureAwait(false)))),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "arm9.bin", StringComparison.OrdinalIgnoreCase) && file.Length > 0xC0B78),
                async (vm, _) =>
                {
                    var typed = (BlueNorthAmericanArm9BinViewModel)vm;
                    return await SaveUsingTempFileSystemAsync((dest, fs) => typed.ToModel().Save(dest, fs)).ConfigureAwait(false);
                }),
            CreateBinaryFileType(
                "Rescue Team SBin Archive",
                ["sbin"],
                async file =>
                {
                    var bytes = await ReadAllBytesAsync(file).ConfigureAwait(false);
                    var memFs = new InMemoryFileSystem();
                    memFs.WriteAllBytes("/file.sbin", bytes);
                    return new SBinViewModel(await SBin.OpenFile("/file.sbin", memFs).ConfigureAwait(false));
                },
                saveAsNewDelegate: (vm, _) => Task.FromResult(new BinaryFile(((SBinViewModel)vm).ToModel().GetBytes()))),
            CreateBinaryFileType(
                "Explorers item_p.bin",
                ["bin"],
                async file => new ItemPViewModel(ItemP.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false))),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "item_p.bin", StringComparison.OrdinalIgnoreCase)),
                (vm, _) => Task.FromResult(new BinaryFile(((ItemPViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "Explorers item_s_p.bin",
                ["bin"],
                async file => new ItemSPViewModel(ItemSP.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false))),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "item_s_p.bin", StringComparison.OrdinalIgnoreCase)),
                (vm, _) => Task.FromResult(new BinaryFile(((ItemSPViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "Explorers Language String (text_*.str)",
                ["str"],
                async file => new LanguageStringViewModel(LanguageString.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false))),
                saveAsNewDelegate: (vm, _) => Task.FromResult(new BinaryFile(((LanguageStringViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "Explorers mappa_s.bin",
                ["bin"],
                async file => new MappaViewModel(await Mappa.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)).ConfigureAwait(false)),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "mappa_s.bin", StringComparison.OrdinalIgnoreCase)),
                (vm, _) => Task.FromResult(new BinaryFile(((MappaViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "Explorers monster.md",
                ["md"],
                async file => new MonsterMDFileViewModel(MonsterMDFile.FromBytes(await ReadAllBytesAsync(file).ConfigureAwait(false))),
                async file => file.Length >= 4 && await file.ReadInt32Async(0).ConfigureAwait(false) == 0x0000444D),
            CreateBinaryFileType(
                "Explorers Overlay 13",
                ["bin"],
                async file => new Overlay13ViewModel(new Overlay13(await ReadAllBytesAsync(file).ConfigureAwait(false))),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "overlay_0013.bin", StringComparison.OrdinalIgnoreCase)),
                async (vm, _) => await SaveUsingTempFileSystemAsync((dest, fs) => ((Overlay13ViewModel)vm).ToModel().Save(dest, fs)).ConfigureAwait(false)),
            CreateBinaryFileType(
                "Explorers TableDat Item List",
                ["dat"],
                async file => new TableDatItemListViewModel(await TableDatItemList.OpenFile(file).ConfigureAwait(false)),
                saveAsNewDelegate: async (vm, _) => await SaveUsingTempFileSystemAsync((dest, fs) => ((TableDatItemListViewModel)vm).ToModel().Save(dest, fs)).ConfigureAwait(false)),
            CreateBinaryFileType(
                "Explorers waza_p.bin",
                ["bin"],
                async file => new WazaPViewModel(await WazaP.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)).ConfigureAwait(false)),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "waza_p.bin", StringComparison.OrdinalIgnoreCase))),
            CreateBinaryFileType(
                "Explorers Script (SSB)",
                ["ssb"],
                async file => new SsbViewModel(await Ssb.OpenFile(file).ConfigureAwait(false)),
                file => Task.FromResult(Ssb.IsOfType(file.Filename)),
                (vm, _) => Task.FromResult(new BinaryFile(((SsbViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "Explorers Background Image (BGP)",
                ["bgp"],
                async file => await Bgp.OpenFile(file).ConfigureAwait(false),
                file => Bgp.IsOfType(file),
                (vm, _) => Task.FromResult(new BinaryFile(((Bgp)vm).ToBytes()))),
            CreateBinaryFileType(
                "GTI Actor Data Info",
                ["bin"],
                async file => new ActorDataInfoGtiViewModel(await ActorDataInfoGti.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)).ConfigureAwait(false)),
                saveAsNewDelegate: (vm, _) => Task.FromResult(new BinaryFile(((ActorDataInfoGtiViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "GTI code.bin (US)",
                ["bin"],
                async file => new CodeBinGtiUSViewModel(new CodeBinGtiUS(new BinaryFile(await ReadAllBytesAsync(file).ConfigureAwait(false)))),
                saveAsNewDelegate: async (vm, _) =>
                {
                    var model = await ((CodeBinGtiUSViewModel)vm).ApplyToModelAsync().ConfigureAwait(false);
                    return await SaveUsingTempFileSystemAsync((dest, fs) => model.Save(dest, fs)).ConfigureAwait(false);
                }),
            CreateBinaryFileType(
                "PSMD/GTI FARC Archive",
                ["bin"],
                async file =>
                {
                    var bytes = await ReadAllBytesAsync(file).ConfigureAwait(false);
                    var memFs = new InMemoryFileSystem();
                    var path = "/" + (Path.GetFileName(file.Filename) ?? "archive.bin");
                    memFs.WriteAllBytes(path, bytes);
                    return new FarcViewModel(await Farc.OpenFile(path, memFs).ConfigureAwait(false));
                },
                file => Farc.IsOfType(file),
                async (vm, _) => await SaveUsingTempFileSystemAsync((dest, fs) => ((FarcViewModel)vm).ToModel().Save(dest, fs)).ConfigureAwait(false)),
            CreateBinaryFileType(
                "PSMD/GTI FARC FAT5",
                ["bin"],
                async file => new FarcFat5ViewModel(await FarcFat5.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)).ConfigureAwait(false)),
                saveAsNewDelegate: (vm, _) => Task.FromResult(new BinaryFile(((FarcFat5ViewModel)vm).ToModel().GetRawData()))),
            CreateBinaryFileType(
                "PSMD BGRS Model/Animation",
                ["bgrs"],
                async file => new BGRSViewModel(new BGRS(await ReadAllBytesAsync(file).ConfigureAwait(false))),
                file => BGRS.IsOfType(file),
                (vm, _) => Task.FromResult(new BinaryFile(((BGRSViewModel)vm).ToModel().GetRawData()))),
            CreateBinaryFileType(
                "PSMD Graphics Database (PGDB)",
                ["bin"],
                async file => new PokemonGraphicsDatabaseViewModel(new PokemonGraphicsDatabase(await ReadAllBytesAsync(file).ConfigureAwait(false))),
                file => PokemonGraphicsDatabase.IsOfType(file),
                (vm, _) => Task.FromResult(new BinaryFile(((PokemonGraphicsDatabaseViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "PSMD Image 2D Database (SAJD)",
                ["bin"],
                async file => new SAJDViewModel(await SAJD.OpenFile(file).ConfigureAwait(false)),
                file => SAJD.IsOfType(file),
                (vm, _) => Task.FromResult(new BinaryFile(((SAJDViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "PSMD CTE Image",
                ["cte"],
                async file => new CteImageViewModel(await CteImage.OpenFile(file).ConfigureAwait(false)),
                file => CteImage.IsOfType(file),
                async (vm, _) => await SaveUsingTempFileSystemAsync((dest, fs) => ((CteImageViewModel)vm).ToModel().Save(dest, fs)).ConfigureAwait(false)),
            CreateBinaryFileType(
                "PSMD/GTI Message Bin",
                ["bin"],
                async file => new MessageBinViewModel(await MessageBin.OpenFile(file).ConfigureAwait(false)),
                file => MessageBin.IsOfType(file),
                (vm, _) => Task.FromResult(new BinaryFile(((MessageBinViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "PSMD/GTI Debug Message Bin",
                ["bin"],
                async file => new MessageBinViewModel(await MessageBinDebug.OpenFile(file).ConfigureAwait(false)),
                file => MessageBinDebug.IsOfType(file),
                (vm, _) => Task.FromResult(new BinaryFile(((MessageBinViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "PSMD/GTI Fixed Pokemon",
                ["bin"],
                async file => new FixedPokemonViewModel(await FixedPokemon.OpenFile(file).ConfigureAwait(false)),
                file => FixedPokemon.IsOfType(file, file.Filename),
                (vm, _) => Task.FromResult(new BinaryFile(((FixedPokemonViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "PSMD Actor Data Info",
                ["bin"],
                async file => new ActorDataInfoViewModel(await ActorDataInfo.OpenFile(file).ConfigureAwait(false)),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "pokemon_actor_data_info.bin", StringComparison.OrdinalIgnoreCase)),
                (vm, _) => Task.FromResult(new BinaryFile(((ActorDataInfoViewModel)vm).ToModel().ToByteArray()))),
            CreateBinaryFileType(
                "PSMD Act Data Info",
                ["bin"],
                async file => new ActDataInfoViewModel(await ActDataInfo.OpenFile(file).ConfigureAwait(false)),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "act_data_info.bin", StringComparison.OrdinalIgnoreCase))),
            CreateBinaryFileType(
                "PSMD Act Hit Count Table",
                ["bin"],
                async file => new ActHitCountTableDataInfoViewModel(await ActHitCountTableDataInfo.OpenFile(file).ConfigureAwait(false)),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "act_hit_count_table_data_info.bin", StringComparison.OrdinalIgnoreCase))),
            CreateBinaryFileType(
                "PSMD Act XL Waza",
                ["bin"],
                async file => new ActXlWazaViewModel(await ActXlWaza.OpenFile(file).ConfigureAwait(false))),
            CreateBinaryFileType(
                "PSMD Database Bin",
                ["bin"],
                async file => new DatabaseBinViewModel(await DatabaseBin.OpenFile(file).ConfigureAwait(false))),
            CreateBinaryFileType(
                "PSMD Dungeon Data Info",
                ["bin"],
                async file => new DungeonDataInfoViewModel(await DungeonDataInfo.OpenFile(file).ConfigureAwait(false)),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "dungeon_data_info.bin", StringComparison.OrdinalIgnoreCase))),
            CreateBinaryFileType(
                "PSMD Experience Table",
                ["bin"],
                async file => new ExperienceViewModel(await Experience.OpenFile(file).ConfigureAwait(false))),
            CreateBinaryFileType(
                "PSMD Flow Data",
                ["bin"],
                async file => new FlowDataViewModel(await FlowData.OpenFile(file).ConfigureAwait(false))),
            CreateBinaryFileType(
                "PSMD Item Data Info",
                ["bin"],
                async file => new ItemDataInfoViewModel(await ItemDataInfo.OpenFile(file).ConfigureAwait(false)),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "item_data_info.bin", StringComparison.OrdinalIgnoreCase))),
            CreateBinaryFileType(
                "PSMD Jukebox Bin",
                ["bin"],
                async file => new JukeboxBinViewModel(await JukeboxBin.OpenFile(file).ConfigureAwait(false)),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "jukebox.bin", StringComparison.OrdinalIgnoreCase))),
            CreateBinaryFileType(
                "PSMD Waza Data Info",
                ["bin"],
                async file => new WazaDataInfoViewModel(await WazaDataInfo.OpenFile(file).ConfigureAwait(false)),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "waza_data_info.bin", StringComparison.OrdinalIgnoreCase))),
            CreateBinaryFileType(
                "PSMD Pokemon Data Info",
                ["bin"],
                async file => new PokemonDataInfoViewModel(new PokemonDataInfo(await ReadAllBytesAsync(file).ConfigureAwait(false))),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "pokemon_data_info.bin", StringComparison.OrdinalIgnoreCase))),
            CreateBinaryFileType(
                "PSMD Pokemon Form Database",
                ["bin"],
                async file => new PokemonFormDatabaseViewModel(new PokemonFormDatabase(await ReadAllBytesAsync(file).ConfigureAwait(false))),
                file => Task.FromResult(string.Equals(Path.GetFileName(file.Filename), "pokemon_form_database.bin", StringComparison.OrdinalIgnoreCase)))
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
