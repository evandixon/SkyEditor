using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Structures;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PsmdMessagesViewModel : SectionViewModel, IDisposable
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

        public sealed record LanguageOption(string Name, string FarcPath);

        public sealed class MessageRow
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
        private readonly Dictionary<string, LoadedMessageArchive> _messageArchives = new(StringComparer.OrdinalIgnoreCase);
        private List<LanguageOption> _availableLanguages = [];
        private bool _isLoaded;

        public PsmdMessagesViewModel(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
        }

        public override string? HeaderName => "Messages";
        public override bool HideFieldNames => true;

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
            _availableLanguages = DiscoverLanguages();
            _isLoaded = true;
            return Task.CompletedTask;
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

        private async Task<(LoadedMessageArchive? Archive, string? FarcPath)> GetOrOpenArchiveAsync(string? languageFarcPath)
        {
            await EnsureLoadedAsync().ConfigureAwait(false);

            string? targetFarcPath = languageFarcPath ?? _availableLanguages.FirstOrDefault()?.FarcPath;
            if (string.IsNullOrEmpty(targetFarcPath) || !_fileSystem.FileExists(targetFarcPath))
            {
                return (null, null);
            }

            if (!_messageArchives.TryGetValue(targetFarcPath, out var archive))
            {
                var farcVm = await FarcViewModel.OpenFileAsync(targetFarcPath, _fileSystem).ConfigureAwait(false);
                archive = new LoadedMessageArchive { Farc = farcVm };
                _messageArchives[targetFarcPath] = archive;
            }

            return (archive, targetFarcPath);
        }

        public async Task<IReadOnlyList<string>> GetMessageEntriesAsync(string? languageFarcPath = null)
        {
            var (archive, _) = await GetOrOpenArchiveAsync(languageFarcPath).ConfigureAwait(false);
            if (archive == null)
            {
                return [];
            }

            return archive.Farc.FileSystem
                .GetFiles("/", "*", topDirectoryOnly: false)
                .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public async Task<IReadOnlyList<MessageRow>> LoadMessagesAsync(string entryPath, string? languageFarcPath = null)
        {
            if (string.IsNullOrWhiteSpace(entryPath))
            {
                throw new ArgumentException("Entry path cannot be empty.", nameof(entryPath));
            }

            var (archive, _) = await GetOrOpenArchiveAsync(languageFarcPath).ConfigureAwait(false);
            if (archive == null || !archive.Farc.FileSystem.FileExists(entryPath))
            {
                return [];
            }

            if (!archive.LoadedBins.TryGetValue(entryPath, out var binEntry))
            {
                var msgBin = await MessageBin.OpenFile(entryPath, archive.Farc.FileSystem).ConfigureAwait(false);
                binEntry = (msgBin, false);
                archive.LoadedBins[entryPath] = binEntry;
            }

            return binEntry.Bin.Strings
                .Select(s => new MessageRow
                {
                    Hash = s.Hash,
                    Entry = s.Entry,
                    Unknown = s.Unknown,
                    Model = s
                })
                .ToList();
        }

        public async Task<(IReadOnlyList<MessageRow> Rows, string? EntryPath)> LoadMessagesByFileNameAsync(
            string entryFileName,
            string? languageFarcPath = null)
        {
            if (string.IsNullOrWhiteSpace(entryFileName))
            {
                return ([], null);
            }

            var (archive, targetFarcPath) = await GetOrOpenArchiveAsync(languageFarcPath).ConfigureAwait(false);
            if (archive == null || targetFarcPath == null)
            {
                return ([], null);
            }

            string? matchedEntryPath = archive.Farc.FileSystem
                .GetFiles("/", "*", topDirectoryOnly: false)
                .FirstOrDefault(p => string.Equals(Path.GetFileName(p), entryFileName, StringComparison.OrdinalIgnoreCase));

            if (matchedEntryPath == null)
            {
                return ([], null);
            }

            var rows = await LoadMessagesAsync(matchedEntryPath, targetFarcPath).ConfigureAwait(false);
            return (rows, matchedEntryPath);
        }

        public void MarkMessageModified(string languageFarcPath, string entryPath, MessageRow row)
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

        public async Task CommitModifiedMessagesAsync()
        {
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
