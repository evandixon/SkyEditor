using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class ExplorersSkyBackgroundsViewModel : SectionViewModel
    {
        private const string BackFolder = "/data/BACK";

        public sealed record BackgroundEntry(string Name, string FullPath);

        private readonly IFileSystem _fileSystem;
        private List<BackgroundEntry> _backgrounds = [];

        public ExplorersSkyBackgroundsViewModel(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
            Refresh();
        }

        public override string? HeaderName => "Backgrounds";

        public override bool HideFieldNames => true;

        public IReadOnlyList<BackgroundEntry> Backgrounds => _backgrounds;

        public ExplorersSkyBackgroundsViewModel Self => this;

        public void Refresh()
        {
            if (!_fileSystem.DirectoryExists(BackFolder))
            {
                _backgrounds = [];
                return;
            }

            _backgrounds = _fileSystem.GetFiles(BackFolder, "*", topDirectoryOnly: true)
                .OrderBy(p => Path.GetFileName(p), StringComparer.OrdinalIgnoreCase)
                .Select(p => new BackgroundEntry(Path.GetFileName(p) ?? p, p))
                .ToList();
        }

        public async Task<Bgp> OpenBackgroundAsync(BackgroundEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }

            return await Bgp.OpenFile(entry.FullPath, _fileSystem).ConfigureAwait(false);
        }

        public async Task SaveBackgroundAsync(BackgroundEntry entry, Bgp bgp)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }
            if (bgp == null)
            {
                throw new ArgumentNullException(nameof(bgp));
            }

            await bgp.Save(entry.FullPath, _fileSystem).ConfigureAwait(false);
        }

        public BackgroundEntry AddBackground(string fileName, byte[] data)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException("File name cannot be empty.", nameof(fileName));
            }

            if (!_fileSystem.DirectoryExists(BackFolder))
            {
                _fileSystem.CreateDirectory(BackFolder);
            }

            var name = Path.GetFileName(fileName);
            var targetPath = $"{BackFolder}/{name}";
            _fileSystem.WriteAllBytes(targetPath, data);
            Refresh();
            return _backgrounds.First(b => string.Equals(b.FullPath, targetPath, StringComparison.OrdinalIgnoreCase));
        }

        public void RemoveBackground(BackgroundEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }

            _fileSystem.DeleteFile(entry.FullPath);
            Refresh();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(ExplorersSkyBackgroundsViewModel));
        }
    }
}
