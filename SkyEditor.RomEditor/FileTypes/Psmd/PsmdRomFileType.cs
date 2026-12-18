using SkyEditor.Core;
using SkyEditor.Core.FileTypes;
using SkyEditor.CtrToolkit;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class PsmdRomFileType : FileTypeBase<PsmdRomViewModel>
    {
        private readonly SkyEditorOptions? options;

        public PsmdRomFileType(SkyEditorOptions? options = null)
        {
            this.options = options;
        }

        public override string Name => "Pokemon Super Mystery Dungeon ROM (Directory / 3DS)";
        public override List<string> FileExtensions { get; } = ["3ds", "cia"];
        public override List<string> FileMimeTypes { get; } = ["application/x-nintendo-3ds-rom"];
        public override bool SupportsDirectories => true;

        public override Task<bool> CanLoad(BinaryFile file) => ThreeDsRom.IsThreeDsRom(file);

        public override async Task<PsmdRomViewModel> Load(BinaryFile file)
        {
            return new PsmdRomViewModel(new PsmdRom(await ThreeDsRom.Load(file).ConfigureAwait(false)), options: options);
        }

        public override Task<bool> CanLoadDirectory(string path, IFileSystem fileSystem)
        {
            return Task.FromResult(
                fileSystem.FileExists(Path.Combine(path, "ExeFS", "code.bin")) ||
                fileSystem.FileExists(Path.Combine(path, "RomFS", "pokemon_graphics_database.bin")));
        }

        public override Task<PsmdRomViewModel> LoadDirectory(string path, IFileSystem fileSystem)
        {
            return Task.FromResult(new PsmdRomViewModel(new PsmdRom(path, fileSystem), fileSystem, options));
        }

        public override Task<BinaryFile> SaveAsNew(PsmdRomViewModel file, ProgressReportToken? progressReportToken = null)
        {
            throw new NotSupportedException("Saving PSMD ROM to a single BinaryFile is not supported.");
        }
    }
}
