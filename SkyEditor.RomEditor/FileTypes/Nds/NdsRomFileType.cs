using SkyEditor.Core;
using SkyEditor.Core.FileTypes;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.ViewModels.Nds;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Nds
{
    public class NdsRomFileType : BinaryFileTypeBase<NdsRomViewModel>
    {
        public NdsRomFileType(SkyEditorOptions? options = null)
        {
            Options = options;
        }

        protected SkyEditorOptions? Options { get; }

        public override string Name => "Nintendo DS ROM";
        public override List<string> FileExtensions { get; } = ["nds"];
        public override List<string> FileMimeTypes { get; } = ["application/nds"];
        public override bool SupportsDirectories => true;

        public override bool CanSave(FileViewModel file) => file.BinaryFile != null;
        public override bool CanSaveAs(FileViewModel file) => true;

        public override Task<bool> CanLoad(BinaryFile file) => NdsRom.IsOfType(file);

        public override async Task<NdsRomViewModel> Load(BinaryFile file)
        {
            return new NdsRomViewModel(await NdsRom.LoadFromFile(file), Options);
        }

        public override Task<bool> CanLoadDirectory(string path, IFileSystem fileSystem)
        {
            return Task.FromResult(fileSystem.FileExists(Path.Combine(path, "header.bin")));
        }

        public override Task<NdsRomViewModel> LoadDirectory(string path, IFileSystem fileSystem)
        {
            return Task.FromResult(new NdsRomViewModel(NdsRom.LoadFromDirectory(path, fileSystem), Options));
        }

        public override async Task<BinaryFile> SaveAsNew(NdsRomViewModel file, ProgressReportToken? progressReportToken = null)
        {
            var rom = file.ToModel();
            var memFs = new InMemoryFileSystem();
            await rom.Save("/rom.nds", memFs, progressReportToken);
            return new BinaryFile(memFs.ReadAllBytes("/rom.nds"));
        }

        public override async Task SaveTo(NdsRomViewModel file, BinaryFile destination, ProgressReportToken? progressReportToken = null)
        {
            await SaveToTempFileAndCopyAsync(
                destination,
                "nds",
                tempPath => file.ToModel().Save(tempPath, progressReportToken));
        }

        public override async Task SaveToFile(NdsRomViewModel file, string filename, ProgressReportToken? progressReportToken = null)
        {
            await file.ToModel().Save(filename, progressReportToken);
        }
    }
}
