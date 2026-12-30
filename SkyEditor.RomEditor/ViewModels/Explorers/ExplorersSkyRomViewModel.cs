using Newtonsoft.Json;
using SkyEditor.Core;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon;
using SkyEditor.RomEditor.ViewModels.Nds;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class ExplorersSkyRomViewModel : NdsRomViewModel
    {
        public const string ExpectedGameCode = "C2SE";
        public const string ExpectedEuGameCode = "C2SP";
        public const string ExpectedGameTitle = "POKEDUN SORA";

        private const string Arm9Path = "/arm9.bin";
        private const string Overlay11Path = "/overlay/overlay_0011.bin";
        private const string MonsterMdPath = "/data/BALANCE/monster.md";
        private const string MLevelPath = "/data/BALANCE/m_level.bin";
        private const string WazaPPath = "/data/BALANCE/waza_p.bin";
        private const string WazaP2Path = "/data/BALANCE/waza_p2.bin";
        private const string MdEvoPath = "/data/BALANCE/md_evo.bin";
        private const string TblTalkPath = "/data/MESSAGE/tbl_talk.tlk";
        private const string KaoPath = "/data/FONT/kaomado.kao";
        private const string MonsterBinPath = "/data/MONSTER/monster.bin";
        private const string MGroundBinPath = "/data/MONSTER/m_ground.bin";
        private const string MAttackBinPath = "/data/MONSTER/m_attack.bin";
        private const string SprConfPath = "/data/MONSTER/sprconf.json";

        private readonly SkyEditorOptions? _options;

        private ExplorersSkyRomViewModel(NdsRom model, SkyEditorOptions? options = null) : base(model, options)
        {
            _options = options;
            Backgrounds = new ExplorersSkyBackgroundsViewModel(model.FileSystem);
        }

        public ExplorersSkyBackgroundsViewModel Backgrounds { get; }
        public ExplorersSkyPokemonViewModel Pokemon { get; private set; } = null!;
        public PokemonDataTabViewModel PokemonData { get; private set; } = null!;
        public PersonalityGroupsTabViewModel PersonalityGroups { get; private set; } = null!;
        public SpecialPersonalitiesTabViewModel SpecialPersonalities { get; private set; } = null!;
        public ExplorersTextStringsTabViewModel TextStrings { get; private set; } = null!;

        public ExplorersRomRegion RomRegion =>
            string.Equals(model.Header?.GameCode?.TrimEnd('\0').Trim(), ExpectedEuGameCode, StringComparison.OrdinalIgnoreCase)
                ? ExplorersRomRegion.Europe
                : ExplorersRomRegion.US;

        public string GameVersionName => RomRegion == ExplorersRomRegion.Europe ? "EoS_EU" : "EoS_NA";

        public static async Task<ExplorersSkyRomViewModel> LoadAsync(NdsRom model, SkyEditorOptions? options = null)
        {
            var vm = new ExplorersSkyRomViewModel(model, options);
            await vm.LoadPokemonDataAsync().ConfigureAwait(false);
            return vm;
        }

        public bool HasExpandPokeList => Arm9.HasExpandPokeList;
        public bool HasSpriteSizeInMonsterData => Arm9.HasSpriteSizeInMonsterData;
        public bool HasChangePokemonGroundAnim => Overlay11.HasChangePokemonGroundAnim;

        public ExplorersArm9 Arm9 { get; private set; } = null!;
        public ExplorersOverlay11 Overlay11 { get; private set; } = null!;
        public Overlay11MonsterGroundIdleAnim? GroundIdleAnims => Overlay11.GroundIdleAnims;
        public MonsterMDFile MonsterMd { get; private set; } = null!;
        public MLevel MLevel { get; private set; } = null!;
        public WazaP WazaP { get; private set; } = null!;
        public WazaP WazaP2 { get; private set; } = null!;
        public MdEvo? MdEvo { get; private set; }
        public TblTalk TblTalk { get; private set; } = null!;
        public Kao Kao { get; private set; } = null!;
        public BinPack MonsterBin { get; private set; } = null!;
        public BinPack MGroundBin { get; private set; } = null!;
        public BinPack MAttackBin { get; private set; } = null!;
        public Dictionary<string, Dictionary<string, List<string>>> SprConf { get; private set; } = new();
        public Dictionary<string, LanguageString> Languages { get; } = new(StringComparer.OrdinalIgnoreCase);

        private async Task LoadPokemonDataAsync()
        {
            var fs = model.FileSystem;

            Arm9 = await ExplorersArm9.OpenFile(Arm9Path, fs, RomRegion).ConfigureAwait(false);
            Overlay11 = await ExplorersOverlay11.OpenFile(Overlay11Path, fs, RomRegion).ConfigureAwait(false);

            MonsterMd = await MonsterMDFile.OpenFile(MonsterMdPath, fs).ConfigureAwait(false);
            MLevel = await MLevel.OpenFile(MLevelPath, fs).ConfigureAwait(false);
            WazaP = await WazaP.OpenFile(WazaPPath, fs).ConfigureAwait(false);
            WazaP2 = await WazaP.OpenFile(WazaP2Path, fs).ConfigureAwait(false);

            if (fs.FileExists(MdEvoPath))
            {
                MdEvo = await MdEvo.OpenFile(MdEvoPath, fs).ConfigureAwait(false);
            }

            TblTalk = await TblTalk.OpenFile(TblTalkPath, fs).ConfigureAwait(false);

            foreach (var (langKey, fileName) in GetCandidateLanguageFiles())
            {
                string langPath = $"/data/MESSAGE/{fileName}";
                if (fs.FileExists(langPath))
                {
                    Languages[langKey] = await LanguageString.OpenFile(langPath, fs).ConfigureAwait(false);
                }
            }

            Kao = await Kao.OpenFile(KaoPath, fs).ConfigureAwait(false);
            MonsterBin = await BinPack.OpenFile(MonsterBinPath, fs).ConfigureAwait(false);
            MGroundBin = await BinPack.OpenFile(MGroundBinPath, fs).ConfigureAwait(false);
            MAttackBin = await BinPack.OpenFile(MAttackBinPath, fs).ConfigureAwait(false);

            if (fs.FileExists(SprConfPath))
            {
                var json = System.Text.Encoding.UTF8.GetString(await fs.ReadAllBytesAsync(SprConfPath).ConfigureAwait(false));
                SprConf = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, List<string>>>>(json) ?? new();
            }

            PersonalityGroups = new PersonalityGroupsTabViewModel(TblTalk, Languages);
            PersonalityGroups.Initialize();
            SpecialPersonalities = new SpecialPersonalitiesTabViewModel(TblTalk);
            SpecialPersonalities.Initialize();
            Pokemon = new ExplorersSkyPokemonViewModel(
                Arm9,
                Overlay11,
                MonsterMd,
                MLevel,
                WazaP,
                MdEvo,
                TblTalk,
                Kao,
                MonsterBin,
                MGroundBin,
                MAttackBin,
                SprConf,
                Languages);
            PokemonData = new PokemonDataTabViewModel(
                GameVersionName,
                MonsterMd,
                Arm9.HasExpandPokeList,
                Languages,
                MLevel,
                WazaP,
                WazaP2,
                Kao,
                TblTalk,
                Overlay11.GroundIdleAnims,
                () =>
                {
                    Pokemon.CommitPendingEdits();
                    PersonalityGroups.CommitToModel();
                    SpecialPersonalities.CommitToModel();
                },
                () =>
                {
                    PersonalityGroups.Initialize();
                    SpecialPersonalities.Initialize();
                    Pokemon.RebuildTree();
                    if (Pokemon.SelectedMdIndex is int selectedMdIndex)
                    {
                        Pokemon.SelectForm(selectedMdIndex);
                    }
                });
            Pokemon.PokemonData = PokemonData;
            TextStrings = new ExplorersTextStringsTabViewModel(Languages);

            if (_options?.DeveloperMode == true)
            {
                Tabs.Add(Backgrounds);
                Tabs.Add(Pokemon);
                Tabs.Add(PersonalityGroups);
                Tabs.Add(SpecialPersonalities);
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

        public (string M2N, string N2M)? GetSortListFilenames(string languageKey)
        {
            if (RomRegion == ExplorersRomRegion.US)
            {
                return ("st_m2n_j.bin", "st_n2m_j.bin");
            }

            return languageKey switch
            {
                "English" => ("st_m2n_e.bin", "st_n2m_e.bin"),
                "French" => ("st_m2n_f.bin", "st_n2m_f.bin"),
                "German" => ("st_m2n_g.bin", "st_n2m_g.bin"),
                "Italian" => ("st_m2n_i.bin", "st_n2m_i.bin"),
                "Spanish" => ("st_m2n_s.bin", "st_n2m_s.bin"),
                _ => null
            };
        }

        public override NdsRom ToModel()
        {
            Pokemon.CommitPendingEdits();
            PersonalityGroups.CommitToModel();
            SpecialPersonalities.CommitToModel();
            SavePokemonFiles();

            return base.ToModel();
        }

        private void SavePokemonFiles()
        {
            var fs = model.FileSystem;

            fs.WriteAllBytes(MonsterMdPath, MonsterMd.ToByteArray());
            fs.WriteAllBytes(MLevelPath, MLevel.ToByteArray());
            fs.WriteAllBytes(WazaPPath, WazaP.ToByteArray());
            fs.WriteAllBytes(WazaP2Path, WazaP2.ToByteArray());

            if (MdEvo != null)
            {
                fs.WriteAllBytes(MdEvoPath, MdEvo.ToByteArray());
            }

            fs.WriteAllBytes(TblTalkPath, TblTalk.ToByteArray());

            foreach (var (langKey, fileName) in GetCandidateLanguageFiles())
            {
                if (Languages.TryGetValue(langKey, out var langStr))
                {
                    fs.WriteAllBytes($"/data/MESSAGE/{fileName}", langStr.ToByteArray());

                    var sortFiles = GetSortListFilenames(langKey);
                    if (sortFiles != null)
                    {
                        var names = langStr.GetStringBlock(LanguageStringBlock.PokemonNames)
                            .Take(MonsterConstants.DefaultNumEntities)
                            .ToList();
                        var (m2n, n2m) = MonsterConstants.RegenerateSortLists(names);
                        fs.WriteAllBytes($"/data/BALANCE/{sortFiles.Value.M2N}", m2n.ToByteArray());
                        fs.WriteAllBytes($"/data/BALANCE/{sortFiles.Value.N2M}", n2m.ToByteArray());
                    }
                }
            }

            fs.WriteAllBytes(KaoPath, Kao.ToByteArray());
            fs.WriteAllBytes(MonsterBinPath, MonsterBin.ToByteArray());
            fs.WriteAllBytes(MGroundBinPath, MGroundBin.ToByteArray());
            fs.WriteAllBytes(MAttackBinPath, MAttackBin.ToByteArray());

            if (fs.FileExists(SprConfPath) || SprConf.Count > 0)
            {
                string json = JsonConvert.SerializeObject(SprConf, Formatting.Indented);
                fs.WriteAllBytes(SprConfPath, System.Text.Encoding.UTF8.GetBytes(json));
            }

            fs.WriteAllBytes(Overlay11Path, Overlay11.ToByteArray());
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
