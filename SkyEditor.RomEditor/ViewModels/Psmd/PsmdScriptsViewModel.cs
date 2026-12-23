using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.Lua51;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PsmdScriptsViewModel : SectionViewModel
    {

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

        public PsmdScriptsViewModel(IFileSystem fileSystem, PsmdMessagesViewModel messages)
        {
            _fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
            _messages = messages ?? throw new ArgumentNullException(nameof(messages));
        }

        private readonly IFileSystem _fileSystem;
        private readonly PsmdMessagesViewModel _messages;
        private readonly Dictionary<string, ScriptDocument> _documents = new(StringComparer.OrdinalIgnoreCase);
        private List<ScriptTreeNode> _rootNodes = [];
        private bool _isLoaded;

        public override string? HeaderName => "Scripts";
        public override bool HideFieldNames => true;
        public PsmdScriptsViewModel Self => this;
        public PsmdMessagesViewModel Messages => _messages;

        public IReadOnlyList<ScriptTreeNode> RootNodes => _rootNodes;
        public IReadOnlyList<PsmdMessagesViewModel.LanguageOption> AvailableLanguages => _messages.AvailableLanguages;

        public async Task EnsureLoadedAsync()
        {
            if (!_isLoaded)
            {
                await RefreshAsync().ConfigureAwait(false);
            }
        }

        public async Task RefreshAsync()
        {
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

            await _messages.RefreshAsync().ConfigureAwait(false);
            _isLoaded = true;
        }

        private string? ResolveScriptRoot()
        {
            if (_fileSystem.DirectoryExists("/RomFS/script")) return "/RomFS/script";
            if (_fileSystem.DirectoryExists("/romfs/script")) return "/romfs/script";
            return null;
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

        public async Task<(IReadOnlyList<PsmdMessagesViewModel.MessageRow> Rows, string? EntryPath)> LoadScriptMessagesAsync(
            string scriptPath,
            string? languageFarcPath = null)
        {
            await EnsureLoadedAsync().ConfigureAwait(false);

            string targetEntryFileName = GetMessageEntryNameForScript(scriptPath);
            return await _messages.LoadMessagesByFileNameAsync(targetEntryFileName, languageFarcPath).ConfigureAwait(false);
        }

        public void MarkMessageModified(string languageFarcPath, string entryPath, PsmdMessagesViewModel.MessageRow row)
        {
            _messages.MarkMessageModified(languageFarcPath, entryPath, row);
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

            await _messages.CommitModifiedMessagesAsync().ConfigureAwait(false);
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(PsmdScriptsViewModel));
        }
    }
}
