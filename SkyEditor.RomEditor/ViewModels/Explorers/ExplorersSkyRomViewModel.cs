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

        public ExplorersSkyRomViewModel(NdsRom model, SkyEditorOptions? options = null) : base(model, options)
        {
            Backgrounds = new ExplorersSkyBackgroundsViewModel(model.FileSystem);
            Pokemon = new ExplorersSkyPokemonViewModel(this);
            TextStrings = new ExplorersTextStringsTabViewModel(this);
            if (options?.DeveloperMode == true)
            {
                Tabs.Add(Backgrounds);
                Tabs.Add(Pokemon);
                Tabs.Add(Pokemon.MainPage.PersonalityGroups);
                Tabs.Add(Pokemon.MainPage.SpecialPersonalities);
                Tabs.Add(TextStrings);
            }
        }

        public ExplorersSkyBackgroundsViewModel Backgrounds { get; }
        public ExplorersSkyPokemonViewModel Pokemon { get; }
        public ExplorersTextStringsTabViewModel TextStrings { get; }

        public LanguageString.Region RomRegion =>
            string.Equals(model.Header?.GameCode?.TrimEnd('\0').Trim(), ExpectedEuGameCode, StringComparison.OrdinalIgnoreCase)
                ? LanguageString.Region.Europe
                : LanguageString.Region.US;

        public string GameVersionName => RomRegion == LanguageString.Region.Europe ? "EoS_EU" : "EoS_NA";

        public bool IsPokemonDataLoaded { get; private set; }
        public bool HasExpandPokeList => Arm9?.HasExpandPokeList ?? false;
        public bool HasSpriteSizeInMonsterData => Arm9?.HasSpriteSizeInMonsterData ?? false;
        public bool HasChangePokemonGroundAnim => Overlay11?.HasChangePokemonGroundAnim ?? false;

        public ExplorersArm9? Arm9 { get; private set; }
        public ExplorersOverlay11? Overlay11 { get; private set; }
        public Overlay11MonsterGroundIdleAnim? GroundIdleAnims => Overlay11?.GroundIdleAnims;
        public MonsterMDFile? MonsterMd { get; private set; }
        public MLevel? MLevel { get; private set; }
        public WazaP? WazaP { get; private set; }
        public WazaP? WazaP2 { get; private set; }
        public MdEvo? MdEvo { get; private set; }
        public TblTalk? TblTalk { get; private set; }
        public Kao? Kao { get; private set; }
        public BinPack? MonsterBin { get; private set; }
        public BinPack? MGroundBin { get; private set; }
        public BinPack? MAttackBin { get; private set; }
        public Dictionary<string, Dictionary<string, List<string>>> SprConf { get; private set; } = new();
        public Dictionary<string, LanguageString> Languages { get; } = new(StringComparer.OrdinalIgnoreCase);

        public bool IsMonsterMdDirty { get; set; }
        public bool IsMLevelDirty { get; set; }
        public bool IsWazaPDirty { get; set; }
        public bool IsWazaP2Dirty { get; set; }
        public bool IsMdEvoDirty { get; set; }
        public bool IsTblTalkDirty { get; set; }
        public bool IsKaoDirty { get; set; }
        public bool IsMonsterBinDirty { get; set; }
        public bool IsMGroundBinDirty { get; set; }
        public bool IsMAttackBinDirty { get; set; }
        public bool IsSprConfDirty { get; set; }
        public bool IsGroundIdleAnimsDirty { get; set; }
        public HashSet<string> DirtyLanguages { get; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> DirtyNameLanguages { get; } = new(StringComparer.OrdinalIgnoreCase);

        public bool HasPendingPokemonEdits { get; private set; }

        public void MarkPokemonDataEdited()
        {
            if (!HasPendingPokemonEdits)
            {
                HasPendingPokemonEdits = true;
                RaisePropertyChanged(nameof(HasUnsavedPokemonChanges));
            }
        }

        public bool HasUnsavedPokemonChanges =>
            HasPendingPokemonEdits ||
            IsMonsterMdDirty || IsMLevelDirty || IsWazaPDirty || IsWazaP2Dirty ||
            IsMdEvoDirty || IsTblTalkDirty || IsKaoDirty || IsMonsterBinDirty ||
            IsMGroundBinDirty || IsMAttackBinDirty || IsSprConfDirty ||
            IsGroundIdleAnimsDirty || DirtyLanguages.Count > 0;

        public async Task EnsurePokemonDataLoadedAsync()
        {
            if (IsPokemonDataLoaded)
            {
                return;
            }

            var fs = model.FileSystem;

            Arm9 ??= await ExplorersArm9.OpenFile(Arm9Path, fs, RomRegion).ConfigureAwait(false);
            Overlay11 ??= await ExplorersOverlay11.OpenFile(Overlay11Path, fs, RomRegion).ConfigureAwait(false);

            MonsterMd ??= await MonsterMDFile.OpenFile(MonsterMdPath, fs).ConfigureAwait(false);
            MLevel ??= await MLevel.OpenFile(MLevelPath, fs).ConfigureAwait(false);
            WazaP ??= await WazaP.OpenFile(WazaPPath, fs).ConfigureAwait(false);
            WazaP2 ??= await WazaP.OpenFile(WazaP2Path, fs).ConfigureAwait(false);

            if (MdEvo == null && fs.FileExists(MdEvoPath))
            {
                MdEvo = await MdEvo.OpenFile(MdEvoPath, fs).ConfigureAwait(false);
            }

            TblTalk ??= await TblTalk.OpenFile(TblTalkPath, fs).ConfigureAwait(false);

            foreach (var (langKey, fileName) in GetCandidateLanguageFiles())
            {
                string langPath = $"/data/MESSAGE/{fileName}";
                if (!Languages.ContainsKey(langKey) && fs.FileExists(langPath))
                {
                    Languages[langKey] = await LanguageString.OpenFile(langPath, fs).ConfigureAwait(false);
                }
            }

            Kao ??= await Kao.OpenFile(KaoPath, fs).ConfigureAwait(false);
            MonsterBin ??= await BinPack.OpenFile(MonsterBinPath, fs).ConfigureAwait(false);
            MGroundBin ??= await BinPack.OpenFile(MGroundBinPath, fs).ConfigureAwait(false);
            MAttackBin ??= await BinPack.OpenFile(MAttackBinPath, fs).ConfigureAwait(false);

            if (SprConf.Count == 0 && fs.FileExists(SprConfPath))
            {
                var json = System.Text.Encoding.UTF8.GetString(await fs.ReadAllBytesAsync(SprConfPath).ConfigureAwait(false));
                SprConf = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, List<string>>>>(json) ?? new();
            }

            IsPokemonDataLoaded = true;
            TextStrings.Initialize();
        }

        public LanguageString? PrimaryLanguage =>
            Languages.TryGetValue("English", out var en) ? en : Languages.Values.FirstOrDefault();

        public IEnumerable<(string Key, string FileName)> GetCandidateLanguageFiles()
        {
            if (RomRegion == LanguageString.Region.Europe)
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
            if (RomRegion == LanguageString.Region.US)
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
            if (IsPokemonDataLoaded)
            {
                Pokemon.CommitPendingEdits();
                SaveModifiedPokemonFiles();
                HasPendingPokemonEdits = false;
            }

            return base.ToModel();
        }

        private void SaveModifiedPokemonFiles()
        {
            var fs = model.FileSystem;

            if (IsMonsterMdDirty && MonsterMd != null)
            {
                fs.WriteAllBytes(MonsterMdPath, MonsterMd.ToByteArray());
                IsMonsterMdDirty = false;
            }

            if (IsMLevelDirty && MLevel != null)
            {
                fs.WriteAllBytes(MLevelPath, MLevel.ToByteArray());
                IsMLevelDirty = false;
            }

            if (IsWazaPDirty && WazaP != null)
            {
                fs.WriteAllBytes(WazaPPath, WazaP.ToByteArray());
                IsWazaPDirty = false;
            }

            if (IsWazaP2Dirty && WazaP2 != null)
            {
                fs.WriteAllBytes(WazaP2Path, WazaP2.ToByteArray());
                IsWazaP2Dirty = false;
            }

            if (IsMdEvoDirty && MdEvo != null)
            {
                fs.WriteAllBytes(MdEvoPath, MdEvo.ToByteArray());
                IsMdEvoDirty = false;
            }

            if (IsTblTalkDirty && TblTalk != null)
            {
                fs.WriteAllBytes(TblTalkPath, TblTalk.ToByteArray());
                IsTblTalkDirty = false;
            }

            foreach (var (langKey, fileName) in GetCandidateLanguageFiles())
            {
                if (DirtyLanguages.Contains(langKey) && Languages.TryGetValue(langKey, out var langStr))
                {
                    fs.WriteAllBytes($"/data/MESSAGE/{fileName}", langStr.ToByteArray());

                    if (DirtyNameLanguages.Contains(langKey))
                    {
                        var sortFiles = GetSortListFilenames(langKey);
                        if (sortFiles != null)
                        {
                            var range = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonNames, RomRegion);
                            var names = langStr.Items.Skip(range.Begin).Take(MonsterConstants.DefaultNumEntities).ToList();
                            var (m2n, n2m) = MonsterConstants.RegenerateSortLists(names);
                            fs.WriteAllBytes($"/data/BALANCE/{sortFiles.Value.M2N}", m2n.ToByteArray());
                            fs.WriteAllBytes($"/data/BALANCE/{sortFiles.Value.N2M}", n2m.ToByteArray());
                        }
                    }
                }
            }
            DirtyLanguages.Clear();
            DirtyNameLanguages.Clear();

            if (IsKaoDirty && Kao != null)
            {
                fs.WriteAllBytes(KaoPath, Kao.ToByteArray());
                IsKaoDirty = false;
            }

            if (IsMonsterBinDirty && MonsterBin != null)
            {
                fs.WriteAllBytes(MonsterBinPath, MonsterBin.ToByteArray());
                IsMonsterBinDirty = false;
            }

            if (IsMGroundBinDirty && MGroundBin != null)
            {
                fs.WriteAllBytes(MGroundBinPath, MGroundBin.ToByteArray());
                IsMGroundBinDirty = false;
            }

            if (IsMAttackBinDirty && MAttackBin != null)
            {
                fs.WriteAllBytes(MAttackBinPath, MAttackBin.ToByteArray());
                IsMAttackBinDirty = false;
            }

            if (IsSprConfDirty)
            {
                string json = JsonConvert.SerializeObject(SprConf, Formatting.Indented);
                fs.WriteAllBytes(SprConfPath, System.Text.Encoding.UTF8.GetBytes(json));
                IsSprConfDirty = false;
            }

            if (IsGroundIdleAnimsDirty && Overlay11 != null)
            {
                fs.WriteAllBytes(Overlay11Path, Overlay11.ToByteArray());
                IsGroundIdleAnimsDirty = false;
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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Pokemon.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
