using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Constants;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class FarcViewModel : ViewModel, IDisposable
    {
        public FarcViewModel(Farc model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
        }

        private readonly Farc model;
        public IFileSystem FileSystem => model;

        public Farc ToModel() => model;

        public override bool HideFieldNames => true;

        public static async Task<FarcViewModel> OpenFileAsync(string filename, IFileSystem provider, bool preLoadFiles = false)
        {
            if (string.IsNullOrEmpty(filename))
            {
                throw new ArgumentException("Filename cannot be null or empty.", nameof(filename));
            }
            if (provider == null)
            {
                throw new ArgumentNullException(nameof(provider));
            }

            var farc = await Farc.OpenFile(filename, provider, preLoadFiles).ConfigureAwait(false);
            var viewModel = new FarcViewModel(farc);
            await viewModel.LoadFilenamesAsync(filename, provider).ConfigureAwait(false);
            return viewModel;
        }

        public int SetFilenames(IEnumerable<string> filenames) => model.SetFilenames(filenames);

        public int SetFilenames(SAJD imageDatabase) => model.SetFilenames(imageDatabase);

        public Task<int> SetFilenamesAsync(PokemonGraphicsDatabase graphicsDatabase) => model.SetFilenamesAsync(graphicsDatabase);

        public int SetFilenamesFromList(string listContent) => model.SetFilenamesFromList(listContent);

        public async Task LoadFilenamesAsync(string filename, IFileSystem provider)
        {
            if (string.IsNullOrEmpty(filename) || provider == null || model.UsesFilenames)
            {
                return;
            }

            string? dir = Path.GetDirectoryName(filename);
            if (string.IsNullOrEmpty(dir))
            {
                return;
            }

            switch (Path.GetFileName(filename).ToLowerInvariant())
            {
                case "image_2d.bin":
                    {
                        string dbPath = Path.Combine(dir, "image_2d_database.bin");
                        if (provider.FileExists(dbPath))
                        {
                            var dbFile = await SAJD.OpenFile(dbPath, provider).ConfigureAwait(false);
                            SetFilenames(dbFile);
                        }
                        break;
                    }
                case "pokemon_graphic.bin":
                    {
                        string dbPath = Path.Combine(dir, "pokemon_graphics_database.bin");
                        if (provider.FileExists(dbPath))
                        {
                            var dbFile = await PokemonGraphicsDatabase.OpenFile(dbPath, provider).ConfigureAwait(false);
                            await SetFilenamesAsync(dbFile).ConfigureAwait(false);
                        }
                        break;
                    }
                case "message.bin":
                case "message_en.bin":
                case "message_fr.bin":
                case "message_ge.bin":
                case "message_it.bin":
                case "message_sp.bin":
                case "message_us.bin":
                case "message_debug.bin":
                case "message_debug_en.bin":
                case "message_debug_fr.bin":
                case "message_debug_ge.bin":
                case "message_debug_it.bin":
                case "message_debug_sp.bin":
                case "message_debug_us.bin":
                    {
                        string dbPath = Path.ChangeExtension(filename, ".lst");
                        if (provider.FileExists(dbPath))
                        {
                            SetFilenamesFromList(provider.ReadAllText(dbPath));
                        }
                        break;
                    }
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => FileSystem, nameof(IFileSystem));
        }

        public void Dispose()
        {
            model.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
