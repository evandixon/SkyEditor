using Mimeo.DynamicUI;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Structures;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PsmdBackgroundsViewModel : SectionViewModel, IDisposable
    {
        public const string Image2dPath = "/RomFS/image_2d.bin";
        public const string Image2dDatabasePath = "/RomFS/image_2d_database.bin";

        public sealed record BackgroundEntry(string Name, string FullPath);

        private readonly IFileSystem _fileSystem;
        private FarcViewModel? _farcViewModel;
        private List<BackgroundEntry> _backgrounds = [];
        private bool _isLoaded;

        public PsmdBackgroundsViewModel(IFileSystem fileSystem)
        {
            _fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
        }

        public override string? HeaderName => "Backgrounds";

        public override bool HideFieldNames => true;

        public IReadOnlyList<BackgroundEntry> Backgrounds => _backgrounds;

        public PsmdBackgroundsViewModel Self => this;

        /// <summary>
        /// Loading backgrounds is deferred to keep the initial ROM load light.
        /// This method triggers the actual load of the backgrounds.
        /// </summary>
        public async Task EnsureLoadedAsync()
        {
            if (!_isLoaded)
            {
                await RefreshAsync().ConfigureAwait(false);
            }
        }

        public async Task RefreshAsync()
        {
            _farcViewModel?.Dispose();
            _farcViewModel = null;

            if (!_fileSystem.FileExists(Image2dPath))
            {
                _backgrounds = [];
                _isLoaded = true;
                return;
            }

            var farc = await Farc.OpenFile(Image2dPath, _fileSystem).ConfigureAwait(false);
            var farcViewModel = new FarcViewModel(farc);

            if (_fileSystem.FileExists(Image2dDatabasePath))
            {
                var database = await SAJD.OpenFile(Image2dDatabasePath, _fileSystem).ConfigureAwait(false);
                farcViewModel.SetFilenames(database);
            }

            _farcViewModel = farcViewModel;
            UpdateBackgroundList();
            _isLoaded = true;
        }

        private void UpdateBackgroundList()
        {
            if (_farcViewModel == null)
            {
                _backgrounds = [];
                return;
            }

            _backgrounds = _farcViewModel.FileSystem.GetFiles("/", "*", topDirectoryOnly: true)
                .OrderBy(p => Path.GetFileName(p), StringComparer.OrdinalIgnoreCase)
                .Select(p => new BackgroundEntry(Path.GetFileName(p) ?? p, p))
                .ToList();
        }

        public async Task<CteImage?> OpenBackgroundAsync(BackgroundEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }

            await EnsureLoadedAsync().ConfigureAwait(false);
            var farcFs = _farcViewModel?.FileSystem
                ?? throw new FileNotFoundException("Could not open image_2d.bin.", Image2dPath);

            using var file = new BinaryFile(entry.FullPath, farcFs);
            if (!await CteImage.IsOfType(file).ConfigureAwait(false))
            {
                return null;
            }

            return await CteImage.OpenFile(file).ConfigureAwait(false);
        }

        public async Task<byte[]> ReadBackgroundBytesAsync(BackgroundEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }

            await EnsureLoadedAsync().ConfigureAwait(false);
            var farcFs = _farcViewModel?.FileSystem
                ?? throw new FileNotFoundException("Could not open image_2d.bin.", Image2dPath);

            return farcFs.ReadAllBytes(entry.FullPath);
        }

        public async Task SaveBackgroundAsync(BackgroundEntry entry, CteImage image)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }
            if (image == null)
            {
                throw new ArgumentNullException(nameof(image));
            }

            await EnsureLoadedAsync().ConfigureAwait(false);
            if (_farcViewModel == null)
            {
                throw new FileNotFoundException("Could not open image_2d.bin.", Image2dPath);
            }

            await image.Save(entry.FullPath, _farcViewModel.FileSystem).ConfigureAwait(false);
            await _farcViewModel.ToModel().Save(Image2dPath, _fileSystem).ConfigureAwait(false);
        }

        public async Task<BackgroundEntry> AddBackgroundAsync(string fileName, byte[] data)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException("File name cannot be empty.", nameof(fileName));
            }

            await EnsureLoadedAsync().ConfigureAwait(false);
            if (_farcViewModel == null)
            {
                throw new FileNotFoundException("Could not open image_2d.bin.", Image2dPath);
            }

            var name = Path.GetFileName(fileName);
            var targetPath = $"/{name}";
            _farcViewModel.FileSystem.WriteAllBytes(targetPath, data);
            await _farcViewModel.ToModel().Save(Image2dPath, _fileSystem).ConfigureAwait(false);
            UpdateBackgroundList();
            return _backgrounds.First(b => string.Equals(b.FullPath, targetPath, StringComparison.OrdinalIgnoreCase));
        }

        public async Task RemoveBackgroundAsync(BackgroundEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }

            await EnsureLoadedAsync().ConfigureAwait(false);
            if (_farcViewModel == null)
            {
                throw new FileNotFoundException("Could not open image_2d.bin.", Image2dPath);
            }

            _farcViewModel.FileSystem.DeleteFile(entry.FullPath);
            await _farcViewModel.ToModel().Save(Image2dPath, _fileSystem).ConfigureAwait(false);
            UpdateBackgroundList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(PsmdBackgroundsViewModel));
        }

        public void Dispose()
        {
            _farcViewModel?.Dispose();
            _farcViewModel = null;
            GC.SuppressFinalize(this);
        }
    }
}
