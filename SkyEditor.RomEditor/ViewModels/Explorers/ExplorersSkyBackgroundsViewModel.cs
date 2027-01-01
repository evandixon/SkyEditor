using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Explorers;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class ExplorersSkyBackgroundsViewModel : SectionViewModel
    {
        private const string DataPrefix = "/data/";
        private const string BackFolder = "/data/BACK";

        public sealed record BackgroundEntry(string Name, string FullPath);

        public sealed class BackgroundTreeNode
        {
            public required string Name { get; init; }
            public required string FullPath { get; init; }
            public bool IsDirectory { get; init; }
            public BackgroundEntry? Entry { get; init; }
            public List<BackgroundTreeNode> Children { get; } = [];
        }

        private readonly IFileSystem _fileSystem;
        private List<BackgroundEntry> _backgrounds = [];
        private List<BackgroundTreeNode> _rootNodes = [];

        public ExplorersSkyBackgroundsViewModel(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
            Refresh();
        }

        public override string? HeaderName => "Backgrounds";

        public override bool HideFieldNames => true;

        public IReadOnlyList<BackgroundEntry> Backgrounds => _backgrounds;

        public IReadOnlyList<BackgroundTreeNode> RootNodes => _rootNodes;

        public BackgroundTreeNode? SelectedNode { get; private set; }

        public BackgroundEntry? SelectedEntry { get; private set; }

        public Bgp? SelectedBgp { get; private set; }

        public string? ErrorMessage { get; set; }

        public bool IsBusy { get; private set; }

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
                    string display = normalized.StartsWith(DataPrefix, StringComparison.OrdinalIgnoreCase)
                        ? normalized.Substring(DataPrefix.Length)
                        : normalized.TrimStart('/');
                    return new BackgroundEntry(display, normalized);
                })
                .OrderBy(b => b.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            _rootNodes = BuildTree(_backgrounds);

            if (SelectedEntry != null && !_backgrounds.Any(b => string.Equals(b.FullPath, SelectedEntry.FullPath, StringComparison.OrdinalIgnoreCase)))
            {
                ClearSelection();
            }
        }

        public BackgroundTreeNode? FindNodeByPath(string fullPath)
            => FindNodeByPath(_rootNodes, fullPath);

        public async Task SelectNodeAsync(BackgroundTreeNode? node)
        {
            SelectedNode = node;
            ErrorMessage = null;
            SelectedBgp = null;
            SelectedEntry = null;

            if (node == null || node.IsDirectory || node.Entry == null)
            {
                return;
            }

            SelectedEntry = node.Entry;
            IsBusy = true;
            try
            {
                SelectedBgp = await OpenBackgroundAsync(node.Entry).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to open '{node.Entry.Name}': {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task SaveSelectedBackgroundAsync(Bgp bgp)
        {
            if (SelectedEntry == null || bgp == null)
            {
                return;
            }

            await SaveBackgroundAsync(SelectedEntry, bgp).ConfigureAwait(false);
        }

        public async Task AddBackgroundAndSelectAsync(string directoryPath, string fileName, byte[] data)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var added = AddBackground(directoryPath, fileName, data);
                var addedNode = FindNodeByPath(added.FullPath);
                if (addedNode != null)
                {
                    await SelectNodeAsync(addedNode).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to add file: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void RemoveSelectedBackground()
        {
            if (SelectedEntry == null)
            {
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var entry = SelectedEntry;
                ClearSelection();
                RemoveBackground(entry);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to delete: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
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

        private void ClearSelection()
        {
            SelectedEntry = null;
            SelectedNode = null;
            SelectedBgp = null;
        }

        private static List<BackgroundTreeNode> BuildTree(IReadOnlyList<BackgroundEntry> backgrounds)
        {
            var roots = new List<BackgroundTreeNode>();
            var dirMap = new Dictionary<string, BackgroundTreeNode>(StringComparer.OrdinalIgnoreCase);

            BackgroundTreeNode GetOrCreateDir(string relativeDir, string rootPrefix)
            {
                string key = $"{rootPrefix}{relativeDir}";
                if (dirMap.TryGetValue(key, out var existing))
                {
                    return existing;
                }

                var parts = relativeDir.Split('/', StringSplitOptions.RemoveEmptyEntries);
                List<BackgroundTreeNode> targetList = roots;
                string currentRel = string.Empty;

                foreach (var part in parts)
                {
                    currentRel = string.IsNullOrEmpty(currentRel) ? part : $"{currentRel}/{part}";
                    string fullDir = $"{rootPrefix}{currentRel}";
                    if (!dirMap.TryGetValue(fullDir, out var dirNode))
                    {
                        dirNode = new BackgroundTreeNode
                        {
                            Name = part,
                            FullPath = fullDir,
                            IsDirectory = true
                        };
                        dirMap[fullDir] = dirNode;
                        targetList.Add(dirNode);
                    }
                    targetList = dirNode.Children;
                }

                return dirMap[key];
            }

            foreach (var entry in backgrounds)
            {
                string rel = entry.Name.Replace('\\', '/');
                int slash = rel.LastIndexOf('/');
                List<BackgroundTreeNode> parentChildren;
                string fileName;
                if (slash > 0)
                {
                    string relDir = rel.Substring(0, slash);
                    fileName = rel.Substring(slash + 1);
                    string rootPrefix = entry.FullPath.StartsWith(DataPrefix, StringComparison.OrdinalIgnoreCase)
                        ? DataPrefix
                        : "/";
                    parentChildren = GetOrCreateDir(relDir, rootPrefix).Children;
                }
                else
                {
                    fileName = rel;
                    parentChildren = roots;
                }

                parentChildren.Add(new BackgroundTreeNode
                {
                    Name = fileName,
                    FullPath = entry.FullPath,
                    IsDirectory = false,
                    Entry = entry
                });
            }

            return roots;
        }

        private static BackgroundTreeNode? FindNodeByPath(IEnumerable<BackgroundTreeNode> nodes, string fullPath)
        {
            foreach (var node in nodes)
            {
                if (!node.IsDirectory && string.Equals(node.FullPath, fullPath, StringComparison.OrdinalIgnoreCase))
                {
                    return node;
                }

                var child = FindNodeByPath(node.Children, fullPath);
                if (child != null)
                {
                    return child;
                }
            }

            return null;
        }
    }
}
