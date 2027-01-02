using SkyEditor.Core;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.ViewModels.Nds;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class ExplorersSkyRomViewModel : NdsRomViewModel
    {
        public const string ExpectedGameCode = "C2SE";
        public const string ExpectedEuGameCode = "C2SP";
        public const string ExpectedGameTitle = "POKEDUN SORA";

        private readonly SkyEditorOptions? _options;

        private ExplorersSkyRomViewModel(NdsRom model, SkyEditorOptions? options = null) : base(model, options)
        {
            _options = options;
            Backgrounds = new ExplorersSkyBackgroundsViewModel(model.FileSystem);
        }

        public ExplorersSkyBackgroundsViewModel Backgrounds { get; }
        public ExplorersTextStringsTabViewModel TextStrings { get; private set; } = null!;

        public ExplorersRomRegion RomRegion =>
            string.Equals(model.Header?.GameCode?.TrimEnd('\0').Trim(), ExpectedEuGameCode, StringComparison.OrdinalIgnoreCase)
                ? ExplorersRomRegion.Europe
                : ExplorersRomRegion.US;

        public string GameVersionName => RomRegion == ExplorersRomRegion.Europe ? "EoS_EU" : "EoS_NA";

        public static async Task<ExplorersSkyRomViewModel> LoadAsync(NdsRom model, SkyEditorOptions? options = null)
        {
            var vm = new ExplorersSkyRomViewModel(model, options);
            await vm.LoadDataAsync().ConfigureAwait(false);
            return vm;
        }

        public Dictionary<string, LanguageString> Languages { get; } = new(StringComparer.OrdinalIgnoreCase);

        private async Task LoadDataAsync()
        {
            var fs = model.FileSystem;

            foreach (var (langKey, fileName) in GetCandidateLanguageFiles())
            {
                string langPath = $"/data/MESSAGE/{fileName}";
                if (fs.FileExists(langPath))
                {
                    Languages[langKey] = await LanguageString.OpenFile(langPath, fs).ConfigureAwait(false);
                }
            }

            TextStrings = new ExplorersTextStringsTabViewModel(Languages);

            if (_options?.DeveloperMode == true)
            {
                Tabs.Add(Backgrounds);
                Tabs.Add(TextStrings);
            }
        }

        public LanguageString? PrimaryLanguage =>
            Languages.TryGetValue("English", out var en) ? en : Languages.Values.FirstOrDefault();

        public IEnumerable<(string Key, string FileName)> GetCandidateLanguageFiles()
        {
            if (RomRegion == ExplorersRomRegion.Europe)
            {
                return
                [
                    ("English", "text_e.str"),
                    ("French", "text_f.str"),
                    ("German", "text_g.str"),
                    ("Italian", "text_i.str"),
                    ("Spanish", "text_s.str")
                ];
            }

            return [("English", "text_e.str")];
        }

        public override NdsRom ToModel()
        {
            SaveLanguageFiles();
            return base.ToModel();
        }

        private void SaveLanguageFiles()
        {
            var fs = model.FileSystem;

            foreach (var (langKey, fileName) in GetCandidateLanguageFiles())
            {
                if (Languages.TryGetValue(langKey, out var langStr))
                {
                    fs.WriteAllBytes($"/data/MESSAGE/{fileName}", langStr.ToByteArray());
                }
            }
        }

        public static bool IsOfType(NdsRom rom)
        {
            if (rom?.Header == null)
            {
                return false;
            }

            return IsGameCodeOfType(rom.Header.GameTitle, rom.Header.GameCode);
        }

        private static bool IsHeaderOfType(ReadOnlySpan<byte> headerBytes)
        {
            if (headerBytes.Length < 0x10)
            {
                return false;
            }

            var gameTitle = System.Text.Encoding.ASCII.GetString(headerBytes[..12]);
            var gameCode = System.Text.Encoding.ASCII.GetString(headerBytes.Slice(12, 4));
            return IsGameCodeOfType(gameTitle, gameCode);
        }

        public static async Task<bool> IsOfType(BinaryFile file)
        {
            if (!await NdsRom.IsOfType(file).ConfigureAwait(false) || file.Length < 0x10)
            {
                return false;
            }

            var headerBytes = await file.ReadArrayAsync(0, 0x10).ConfigureAwait(false);
            return IsHeaderOfType(headerBytes);
        }

        public static bool IsOfType(string directoryPath, IFileSystem fileSystem)
        {
            var headerPath = Path.Combine(directoryPath, "header.bin");
            if (!fileSystem.FileExists(headerPath))
            {
                return false;
            }

            return IsHeaderOfType(fileSystem.ReadAllBytes(headerPath));
        }

        private static bool IsGameCodeOfType(string gameTitle, string gameCode)
        {
            string trimmedCode = gameCode.TrimEnd('\0').Trim();
            bool validCode = string.Equals(trimmedCode, ExpectedGameCode, StringComparison.OrdinalIgnoreCase)
                || string.Equals(trimmedCode, ExpectedEuGameCode, StringComparison.OrdinalIgnoreCase);
            return validCode
                && string.Equals(gameTitle.TrimEnd('\0').Trim(), ExpectedGameTitle, StringComparison.OrdinalIgnoreCase);
        }
    }
}
