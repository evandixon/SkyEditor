using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.Lua51;
using SkyEditor.RomEditor.Models.Psmd.Structures;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PsmdScriptsViewModel : SectionViewModel, IDisposable
    {
        public static readonly string[] KnownLanguageFiles =
        [
            "/RomFS/message_us.bin",
            "/RomFS/message_en.bin",
            "/RomFS/message_fr.bin",
            "/RomFS/message_ge.bin",
            "/RomFS/message_it.bin",
            "/RomFS/message_sp.bin",
            "/RomFS/message.bin"
        ];

        public sealed class ScriptTreeNode
        {
            public required string Name { get; init; }
            public required string FullPath { get; init; }
            public required string RelativePath { get; init; }
            public bool IsDirectory { get; init; }
            public bool IsExpanded { get; set; }
            public List<ScriptTreeNode> Children { get; } = [];
        }

        public sealed class ScriptDocument : ViewModel
        {
            public required string FullPath { get; init; }
            public required string RelativePath { get; init; }
            public string OriginalSource { get; set; } = string.Empty;
            public string CurrentSource { get; set; } = string.Empty;
            public string? DecompileError { get; init; }
            public bool IsModified => DecompileError == null && !string.Equals(OriginalSource, CurrentSource, StringComparison.Ordinal);

            public override bool HideFieldNames => true;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new TextFieldDefinition(() => CurrentSource)
                {
                    TextType = TextType.Code,
                    CodeLanguage = "lua"
                };
            }
        }

        public sealed record LanguageOption(string Name, string FarcPath);

        public sealed class ScriptMessageRow
        {
            public uint Hash { get; init; }
            public int HashSigned => unchecked((int)Hash);
            public string Entry { get; set; } = string.Empty;
            public uint Unknown { get; init; }
            internal MessageBinStringEntry? Model { get; init; }
        }

        private sealed class LoadedMessageArchive : IDisposable
        {
            public required FarcViewModel Farc { get; init; }
            public Dictionary<string, (MessageBin Bin, bool IsDirty)> LoadedBins { get; } = new(StringComparer.OrdinalIgnoreCase);

            public void Dispose() => Farc.Dispose();
        }

        private readonly IFileSystem _fileSystem;
        private readonly Dictionary<string, ScriptDocument> _documents = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, LoadedMessageArchive> _messageArchives = new(StringComparer.OrdinalIgnoreCase);
        private List<ScriptTreeNode> _rootNodes = [];
        private List<LanguageOption> _availableLanguages = [];
        private bool _isLoaded;

        public PsmdScriptsViewModel(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
        }

        public override string? HeaderName => "Scripts";
        public override bool HideFieldNames => true;
        public PsmdScriptsViewModel Self => this;

        public IReadOnlyList<ScriptTreeNode> RootNodes => _rootNodes;
        public IReadOnlyList<LanguageOption> AvailableLanguages => _availableLanguages;

        public async Task EnsureLoadedAsync()
        {
            if (!_isLoaded)
            {
                await RefreshAsync().ConfigureAwait(false);
            }
        }

        public Task RefreshAsync()
        {
            DisposeMessageArchives();
            _documents.Clear();

            string? scriptRoot = ResolveScriptRoot();
            if (scriptRoot == null)
            {
                _rootNodes = [];
            }
            else
            {
                var files = _fileSystem.GetFiles(scriptRoot, "*.lua", topDirectoryOnly: false)
                    .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
                    .ToList();
                _rootNodes = BuildTree(scriptRoot, files);
            }

            _availableLanguages = DiscoverLanguages();
            _isLoaded = true;
            return Task.CompletedTask;
        }

        private string? ResolveScriptRoot()
        {
            if (_fileSystem.DirectoryExists("/RomFS/script")) return "/RomFS/script";
            if (_fileSystem.DirectoryExists("/romfs/script")) return "/romfs/script";
            return null;
        }

        private List<LanguageOption> DiscoverLanguages()
        {
            var languages = new List<LanguageOption>();
            foreach (var path in KnownLanguageFiles)
            {
                if (_fileSystem.FileExists(path))
                {
                    var name = Path.GetFileName(path);
                    languages.Add(new LanguageOption(name, path));
                }
            }
            return languages;
        }

        private static List<ScriptTreeNode> BuildTree(string scriptRoot, IEnumerable<string> filePaths)
        {
            var rootChildren = new List<ScriptTreeNode>();
            var dirNodes = new Dictionary<string, ScriptTreeNode>(StringComparer.OrdinalIgnoreCase);

            string normalizedRoot = scriptRoot.TrimEnd('/') + "/";

            foreach (var fullPath in filePaths)
            {
                string normalizedFull = fullPath.Replace('\\', '/');
                string relative = normalizedFull.StartsWith(normalizedRoot, StringComparison.OrdinalIgnoreCase)
                    ? normalizedFull[normalizedRoot.Length..]
                    : normalizedFull.TrimStart('/');

                string[] parts = relative.Split('/', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) continue;

                List<ScriptTreeNode> currentList = rootChildren;
                string currentDirPath = scriptRoot.TrimEnd('/');
                string currentRelDir = string.Empty;

                for (int i = 0; i < parts.Length - 1; i++)
                {
                    string folderName = parts[i];
                    currentDirPath = $"{currentDirPath}/{folderName}";
                    currentRelDir = string.IsNullOrEmpty(currentRelDir) ? folderName : $"{currentRelDir}/{folderName}";

                    if (!dirNodes.TryGetValue(currentDirPath, out var dirNode))
                    {
                        dirNode = new ScriptTreeNode
                        {
                            Name = folderName,
                            FullPath = currentDirPath,
                            RelativePath = currentRelDir,
                            IsDirectory = true
                        };
                        dirNodes[currentDirPath] = dirNode;
                        currentList.Add(dirNode);
                    }
                    currentList = dirNode.Children;
                }

                currentList.Add(new ScriptTreeNode
                {
                    Name = parts[^1],
                    FullPath = normalizedFull,
                    RelativePath = relative,
                    IsDirectory = false
                });
            }

            SortTree(rootChildren);
            return rootChildren;
        }

        private static void SortTree(List<ScriptTreeNode> nodes)
        {
            nodes.Sort((a, b) =>
            {
                int dirCmp = b.IsDirectory.CompareTo(a.IsDirectory);
                return dirCmp != 0 ? dirCmp : StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name);
            });
            foreach (var node in nodes)
            {
                if (node.Children.Count > 0)
                {
                    SortTree(node.Children);
                }
            }
        }

        public async Task<ScriptDocument> LoadScriptAsync(string scriptPath)
        {
            if (string.IsNullOrWhiteSpace(scriptPath))
            {
                throw new ArgumentException("Script path cannot be empty.", nameof(scriptPath));
            }

            await EnsureLoadedAsync().ConfigureAwait(false);

            if (_documents.TryGetValue(scriptPath, out var cached))
            {
                return cached;
            }

            byte[] compiled = _fileSystem.ReadAllBytes(scriptPath);
            string relativePath = scriptPath.Replace('\\', '/');
            string? scriptRoot = ResolveScriptRoot();
            if (scriptRoot != null)
            {
                string prefix = scriptRoot.TrimEnd('/') + "/";
                if (relativePath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    relativePath = relativePath[prefix.Length..];
                }
            }

            ScriptDocument doc;
            try
            {
                string decompiled = LuaDecompiler.Decompile(compiled);
                doc = new ScriptDocument
                {
                    FullPath = scriptPath,
                    RelativePath = relativePath,
                    OriginalSource = decompiled,
                    CurrentSource = decompiled
                };
            }
            catch (Exception ex)
            {
                doc = new ScriptDocument
                {
                    FullPath = scriptPath,
                    RelativePath = relativePath,
                    DecompileError = ex.Message
                };
            }

            _documents[scriptPath] = doc;
            return doc;
        }

        public static string GetMessageEntryNameForScript(string scriptPath)
        {
            string scriptName = Path.GetFileNameWithoutExtension(scriptPath);
            if (scriptName.Contains("_common", StringComparison.OrdinalIgnoreCase))
            {
                scriptName = "common";
            }
            return $"{scriptName}.bin";
        }

        public async Task<(IReadOnlyList<ScriptMessageRow> Rows, string? EntryPath)> LoadScriptMessagesAsync(
            string scriptPath,
            string? languageFarcPath = null)
        {
            await EnsureLoadedAsync().ConfigureAwait(false);

            string? targetFarcPath = languageFarcPath ?? _availableLanguages.FirstOrDefault()?.FarcPath;
            if (string.IsNullOrEmpty(targetFarcPath) || !_fileSystem.FileExists(targetFarcPath))
            {
                return ([], null);
            }

            if (!_messageArchives.TryGetValue(targetFarcPath, out var archive))
            {
                var farcVm = await FarcViewModel.OpenFileAsync(targetFarcPath, _fileSystem).ConfigureAwait(false);
                archive = new LoadedMessageArchive { Farc = farcVm };
                _messageArchives[targetFarcPath] = archive;
            }

            string targetEntryFileName = GetMessageEntryNameForScript(scriptPath);
            string? matchedEntryPath = archive.Farc.FileSystem
                .GetFiles("/", "*", topDirectoryOnly: false)
                .FirstOrDefault(p => string.Equals(Path.GetFileName(p), targetEntryFileName, StringComparison.OrdinalIgnoreCase));

            if (matchedEntryPath == null)
            {
                return ([], null);
            }

            if (!archive.LoadedBins.TryGetValue(matchedEntryPath, out var binEntry))
            {
                var msgBin = await MessageBin.OpenFile(matchedEntryPath, archive.Farc.FileSystem).ConfigureAwait(false);
                binEntry = (msgBin, false);
                archive.LoadedBins[matchedEntryPath] = binEntry;
            }

            var rows = binEntry.Bin.Strings
                .Select(s => new ScriptMessageRow
                {
                    Hash = s.Hash,
                    Entry = s.Entry,
                    Unknown = s.Unknown,
                    Model = s
                })
                .ToList();

            return (rows, matchedEntryPath);
        }

        public void MarkMessageModified(string languageFarcPath, string entryPath, ScriptMessageRow row)
        {
            if (row.Model != null)
            {
                row.Model.Entry = row.Entry;
            }

            if (_messageArchives.TryGetValue(languageFarcPath, out var archive) &&
                archive.LoadedBins.TryGetValue(entryPath, out var binEntry))
            {
                archive.LoadedBins[entryPath] = (binEntry.Bin, true);
            }
        }

        public async Task CommitModifiedScriptsAsync()
        {
            foreach (var doc in _documents.Values)
            {
                if (!doc.IsModified)
                {
                    continue;
                }

                byte[] compiled = LuaCompiler.Compile(doc.CurrentSource, $"@{doc.RelativePath}");
                _fileSystem.WriteAllBytes(doc.FullPath, compiled);
                doc.OriginalSource = doc.CurrentSource;
            }

            foreach (var (farcPath, archive) in _messageArchives)
            {
                bool anyBinDirty = false;
                foreach (var (entryPath, (bin, isDirty)) in archive.LoadedBins.ToList())
                {
                    if (!isDirty) continue;

                    await bin.Save(entryPath, archive.Farc.FileSystem).ConfigureAwait(false);
                    archive.LoadedBins[entryPath] = (bin, false);
                    anyBinDirty = true;
                }

                if (anyBinDirty)
                {
                    await archive.Farc.ToModel().Save(farcPath, _fileSystem).ConfigureAwait(false);
                }
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(PsmdScriptsViewModel));
        }

        private void DisposeMessageArchives()
        {
            foreach (var archive in _messageArchives.Values)
            {
                archive.Dispose();
            }
            _messageArchives.Clear();
        }

        public void Dispose()
        {
            DisposeMessageArchives();
            GC.SuppressFinalize(this);
        }
    }
}
