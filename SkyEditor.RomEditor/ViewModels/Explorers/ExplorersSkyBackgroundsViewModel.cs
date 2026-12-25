using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Explorers.Structures;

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
            var allFiles = new List<string>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dirs = new Queue<string>();
            dirs.Enqueue("/");
            visited.Add("/");

            while (dirs.Count > 0)
            {
                var dir = dirs.Dequeue();
                string[] files;
                try
                {
                    files = _fileSystem.GetFiles(dir, "*", topDirectoryOnly: true);
                }
                catch
                {
                    files = [];
                }

                foreach (var file in files)
                {
                    if (file.EndsWith(".bgp", StringComparison.OrdinalIgnoreCase))
                    {
                        allFiles.Add(file);
                    }
                }

                string[] subDirs;
                try
                {
                    subDirs = _fileSystem.GetDirectories(dir, topDirectoryOnly: true);
                }
                catch
                {
                    subDirs = [];
                }

                foreach (var subDir in subDirs)
                {
                    if (visited.Add(subDir))
                    {
                        dirs.Enqueue(subDir);
                    }
                }
            }

            _backgrounds = allFiles
                .Select(p =>
                {
                    string normalized = p.Replace('\\', '/');
                    string display = normalized.StartsWith("/data/", StringComparison.OrdinalIgnoreCase)
                        ? normalized.Substring("/data/".Length)
                        : normalized.TrimStart('/');
                    return new BackgroundEntry(display, normalized);
                })
                .OrderBy(b => b.Name, StringComparer.OrdinalIgnoreCase)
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
            => AddBackground(BackFolder, fileName, data);

        public BackgroundEntry AddBackground(string directoryPath, string fileName, byte[] data)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException("File name cannot be empty.", nameof(fileName));
            }

            string dir = string.IsNullOrWhiteSpace(directoryPath) ? BackFolder : directoryPath.Replace('\\', '/').TrimEnd('/');
            if (!dir.StartsWith('/'))
            {
                dir = "/" + dir;
            }

            if (!_fileSystem.DirectoryExists(dir))
            {
                _fileSystem.CreateDirectory(dir);
            }

            var name = Path.GetFileName(fileName);
            var targetPath = $"{dir}/{name}";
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
