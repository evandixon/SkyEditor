using SkyEditor.Core;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.FileTypes.Nds;
using SkyEditor.RomEditor.ViewModels.Explorers;
using SkyEditor.RomEditor.ViewModels.Nds;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class ExplorersSkyRomFileType : NdsRomFileType
    {
        public ExplorersSkyRomFileType(SkyEditorOptions? options = null) : base(options)
        {
        }

        public override string Name => "Pokemon Mystery Dungeon: Explorers of Sky ROM";

        public override bool ShouldConfirmClose(NdsRomViewModel file) =>
            file is ExplorersSkyRomViewModel sky && sky.HasUnsavedPokemonChanges;

        public override Task<bool> CanLoad(BinaryFile file) => ExplorersSkyRomViewModel.IsOfType(file);

        public override async Task<NdsRomViewModel> Load(BinaryFile file)
        {
            var vm = new ExplorersSkyRomViewModel(await NdsRom.LoadFromFile(file), Options);
            if (Options?.DeveloperMode == true)
            {
                await vm.Pokemon.EnsureLoadedAsync().ConfigureAwait(false);
            }
            return vm;
        }

        public override Task<bool> CanLoadDirectory(string path, IFileSystem fileSystem)
        {
            return Task.FromResult(ExplorersSkyRomViewModel.IsOfType(path, fileSystem));
        }

        public override async Task<NdsRomViewModel> LoadDirectory(string path, IFileSystem fileSystem)
        {
            var vm = new ExplorersSkyRomViewModel(NdsRom.LoadFromDirectory(path, fileSystem), Options);
            if (Options?.DeveloperMode == true)
            {
                await vm.Pokemon.EnsureLoadedAsync().ConfigureAwait(false);
            }
            return vm;
        }
    }
}
