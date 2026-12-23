using SkyEditor.Core;
using SkyEditor.Core.FileTypes;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Rtdx;
using SkyEditor.RomEditor.ViewModels.Rtdx;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Rtdx
{
    public class RtdxRomFileType : FileTypeBase<RtdxRomViewModel>
    {
        private readonly SkyEditorOptions? options;

        public RtdxRomFileType(SkyEditorOptions? options = null)
        {
            this.options = options;
        }

        public override string Name => "Pokemon Mystery Dungeon: Rescue Team DX ROM (Directory)";
        public override List<string> FileExtensions { get; } = [];
        public override List<string> FileMimeTypes { get; } = ["inode/directory"];
        public override bool SupportsFiles => false;
        public override bool SupportsDirectories => true;

        public override Task<bool> CanLoadDirectory(string path, IFileSystem fileSystem)
        {
            return Task.FromResult(fileSystem.FileExists(Path.Combine(path, "exefs", "main")));
        }

        public override Task<RtdxRomViewModel> LoadDirectory(string path, IFileSystem fileSystem)
        {
            return Task.FromResult(new RtdxRomViewModel(new RtdxRom(path, fileSystem), fileSystem, options));
        }

        public override Task<BinaryFile> SaveAsNew(RtdxRomViewModel file, ProgressReportToken? progressReportToken = null)
        {
            throw new NotSupportedException("Saving RTDX ROM to a single BinaryFile is not supported.");
        }

        public override async Task SaveToFile(RtdxRomViewModel file, string filename, ProgressReportToken? progressReportToken = null)
        {
            await file.ToModel().Save(filename, PhysicalFileSystem.Instance).ConfigureAwait(false);
        }
    }
}
