using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.Models.Explorers.Structures.Compression;
using SkyEditor.RomEditor.Models.Explorers.Structures.Monster;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Sprites
{
    public class PokemonFormSpritesViewModel : SectionViewModel
    {
        public sealed record SpriteArchiveInfo(string Kind, string DisplayName, string FileName, Wan? Wan);
        public sealed record SpriteAnimationEntry(int AnimIndex, string Name, string ArchiveKind, string ArchiveLabel, Wan Wan, int GroupIndex);

        private readonly ExplorersSkyRomViewModel _rom;
        private readonly PokemonFormViewModel? _form;

        public PokemonFormSpritesViewModel(PokemonFormViewModel form)
            : this(form?.Parent.Rom ?? throw new ArgumentNullException(nameof(form)), form)
        {
        }

        public PokemonFormSpritesViewModel(ExplorersSkyRomViewModel rom, PokemonFormViewModel? form = null)
        {
            _rom = rom ?? throw new ArgumentNullException(nameof(rom));
            _form = form;
        }

        public PokemonFormViewModel Form => _form ?? throw new InvalidOperationException("No form is associated with this sprite view model.");
        public override string? HeaderName => "Sprites";
        public override bool HideFieldNames => true;
        public PokemonFormSpritesViewModel Self => this;

        public int SpriteIndex
        {
            get => _form?.SpriteIndex ?? -1;
            set
            {
                if (_form != null && _form.SpriteIndex != value)
                {
                    _form.SpriteIndex = value;
                    RaisePropertyChanged(nameof(SpriteIndex));
                }
            }
        }

        public string SpriteCheckerReport => _form?.Parent.MainPage.SpriteChecker.Report ?? string.Empty;

        public void FixSpriteInfo()
        {
            if (_form == null) return;
            _form.Parent.MainPage.SpriteChecker.FixSpriteInfo();
            RaisePropertyChanged(nameof(SpriteCheckerReport));
        }

        public void CheckBodySizes()
        {
            if (_form == null) return;
            _form.Parent.MainPage.SpriteChecker.CheckBodySizes();
            RaisePropertyChanged(nameof(SpriteCheckerReport));
        }

        public IReadOnlyList<SpriteArchiveInfo> GetSpriteArchives()
        {
            if (SpriteIndex < 0)
            {
                return [];
            }

            return
            [
                new("dungeon", "Dungeon (monster.bin)", "monster.wan", LoadWanFromMonsterBin(SpriteIndex)),
                new("ground", "Ground (m_ground.bin)", "m_ground.wan", LoadWanFromMGroundBin(SpriteIndex)),
                new("attack", "Attack (m_attack.bin)", "m_attack.wan", LoadWanFromMAttackBin(SpriteIndex))
            ];
        }

        public IReadOnlyList<SpriteAnimationEntry> GetAllAnimatedSprites()
        {
            if (SpriteIndex < 0)
            {
                return [];
            }

            if (!_rom.SprConf.TryGetValue(SpriteIndex.ToString(), out var animMap))
            {
                _rom.SprConf.TryGetValue("0", out animMap);
            }
            var entries = new List<SpriteAnimationEntry>();

            void AddFromWan(string kind, string label, Wan? wan)
            {
                if (wan == null) return;
                for (int i = 0; i < wan.AnimationGroups.Count; i++)
                {
                    if (wan.AnimationGroups[i].Sequences.Count == 0 || wan.AnimationGroups[i].Sequences[0].Count == 0)
                    {
                        continue;
                    }

                    string name = animMap != null && animMap.TryGetValue(i.ToString(), out var list) && list.Count > 0
                        ? string.Join(", ", list)
                        : SpriteBotZipConverter.GetDefaultAnimationName(i);
                    entries.Add(new SpriteAnimationEntry(i, name, kind, label, wan, i));
                }
            }

            AddFromWan("dungeon", "Dungeon", LoadWanFromMonsterBin(SpriteIndex));
            AddFromWan("ground", "Ground", LoadWanFromMGroundBin(SpriteIndex));
            AddFromWan("attack", "Attack", LoadWanFromMAttackBin(SpriteIndex));
            return entries;
        }

        public Wan? LoadWanFromMonsterBin(int spriteIndex) => LoadCompressedSir0Wan(_rom.MonsterBin, spriteIndex);
        public Wan? LoadWanFromMAttackBin(int spriteIndex) => LoadCompressedSir0Wan(_rom.MAttackBin, spriteIndex);

        public Wan? LoadWanFromMGroundBin(int spriteIndex)
        {
            if (_rom.MGroundBin == null || spriteIndex < 0 || spriteIndex >= _rom.MGroundBin.SubFiles.Count)
            {
                return null;
            }
            return Wan.FromBytes(_rom.MGroundBin.SubFiles[spriteIndex]);
        }

        public void SaveWanToMonsterBin(int spriteIndex, Wan wan)
        {
            if (_rom.MonsterBin == null) return;
            byte[] sir0 = wan.ToByteArray();
            byte[] compressed = Pkdpx.Compress(sir0);
            EnsureSubFileSlot(_rom.MonsterBin, spriteIndex);
            _rom.MonsterBin.SubFiles[spriteIndex] = compressed;
            _rom.IsMonsterBinDirty = true;
        }

        public void SaveWanToMAttackBin(int spriteIndex, Wan wan)
        {
            if (_rom.MAttackBin == null) return;
            byte[] sir0 = wan.ToByteArray();
            byte[] compressed = Pkdpx.Compress(sir0);
            EnsureSubFileSlot(_rom.MAttackBin, spriteIndex);
            _rom.MAttackBin.SubFiles[spriteIndex] = compressed;
            _rom.IsMAttackBinDirty = true;
        }

        public void SaveWanToMGroundBin(int spriteIndex, Wan wan)
        {
            if (_rom.MGroundBin == null) return;
            byte[] sir0 = wan.ToByteArray();
            EnsureSubFileSlot(_rom.MGroundBin, spriteIndex);
            _rom.MGroundBin.SubFiles[spriteIndex] = sir0;
            _rom.IsMGroundBinDirty = true;
        }

        private static Wan? LoadCompressedSir0Wan(BinPack? pack, int spriteIndex)
        {
            if (pack == null || spriteIndex < 0 || spriteIndex >= pack.SubFiles.Count)
            {
                return null;
            }

            byte[] raw = pack.SubFiles[spriteIndex];
            if (raw.Length == 0)
            {
                return null;
            }

            byte[] decompressed = Pkdpx.IsOfType(raw) ? Pkdpx.Decompress(raw)
                : At4px.IsOfType(raw) ? At4px.Decompress(raw)
                : raw;
            return Wan.FromBytes(decompressed);
        }

        private static void EnsureSubFileSlot(BinPack pack, int index)
        {
            while (pack.SubFiles.Count <= index)
            {
                pack.SubFiles.Add(Array.Empty<byte>());
            }
        }

        public byte[]? ExportRawWan(string kind)
        {
            if (SpriteIndex < 0) return null;
            Wan? wan = kind switch
            {
                "dungeon" => LoadWanFromMonsterBin(SpriteIndex),
                "ground" => LoadWanFromMGroundBin(SpriteIndex),
                "attack" => LoadWanFromMAttackBin(SpriteIndex),
                _ => null
            };
            return wan?.ToByteArray();
        }

        public void ImportRawWan(string kind, byte[] wanBytes)
        {
            if (SpriteIndex < 0) return;
            var wan = Wan.FromBytes(wanBytes);
            switch (kind)
            {
                case "dungeon":
                    SaveWanToMonsterBin(SpriteIndex, wan);
                    break;
                case "ground":
                    SaveWanToMGroundBin(SpriteIndex, wan);
                    break;
                case "attack":
                    SaveWanToMAttackBin(SpriteIndex, wan);
                    break;
            }
        }

        private IReadOnlyDictionary<string, List<string>>? GetEffectiveSprConf()
        {
            if (_rom.SprConf.TryGetValue(SpriteIndex.ToString(), out var animMap))
            {
                return animMap;
            }
            return _rom.SprConf.TryGetValue("0", out var fallback) ? fallback : null;
        }

        public byte[]? ExportSpriteBotZip()
        {
            if (SpriteIndex < 0) return null;
            var dungeon = LoadWanFromMonsterBin(SpriteIndex);
            var ground = LoadWanFromMGroundBin(SpriteIndex);
            var attack = LoadWanFromMAttackBin(SpriteIndex);
            var mdEntry = _rom.MonsterMd?.Entries[Form.MdIndex];
            sbyte shadowSize = mdEntry != null ? (sbyte)mdEntry.ShadowSize : (sbyte)1;
            return SpriteBotZipConverter.ExportZip(dungeon, ground, attack, shadowSize, GetEffectiveSprConf());
        }

        public void ExportSpriteBotToDirectory(string directoryPath)
        {
            if (SpriteIndex < 0) return;
            var dungeon = LoadWanFromMonsterBin(SpriteIndex);
            var ground = LoadWanFromMGroundBin(SpriteIndex);
            var attack = LoadWanFromMAttackBin(SpriteIndex);
            var mdEntry = _rom.MonsterMd?.Entries[Form.MdIndex];
            sbyte shadowSize = mdEntry != null ? (sbyte)mdEntry.ShadowSize : (sbyte)1;
            SpriteBotZipConverter.ExportToDirectory(directoryPath, dungeon, ground, attack, shadowSize, GetEffectiveSprConf());
        }

        public void ImportSpriteBotZip(byte[] zipBytes)
        {
            if (SpriteIndex < 0) return;
            var animNames = SpriteBotZipConverter.ReadAnimNamesFromZip(zipBytes);
            ApplyImportedSpriteBot(SpriteBotZipConverter.ImportZip(zipBytes), animNames);
        }

        public void ImportSpriteBotFromDirectory(string directoryPath)
        {
            if (SpriteIndex < 0) return;
            var animNames = SpriteBotZipConverter.ReadAnimNamesFromDirectory(directoryPath);
            ApplyImportedSpriteBot(SpriteBotZipConverter.ImportFromDirectory(directoryPath), animNames);
        }

        private void ApplyImportedSpriteBot((Wan Wan, sbyte? ShadowSize) imported, IReadOnlyDictionary<int, List<string>> animNames)
        {
            var monsterWan = SpriteBotZipConverter.SplitWan(imported.Wan, SpriteBotZipConverter.MonsterAnimPresence);
            var groundWan = SpriteBotZipConverter.SplitWan(imported.Wan, SpriteBotZipConverter.GroundAnimPresence);
            var attackWan = SpriteBotZipConverter.SplitWan(imported.Wan, SpriteBotZipConverter.AttackAnimPresence);

            SaveWanToMonsterBin(SpriteIndex, monsterWan);
            SaveWanToMGroundBin(SpriteIndex, groundWan);
            SaveWanToMAttackBin(SpriteIndex, attackWan);

            if (imported.ShadowSize.HasValue && _rom.MonsterMd != null)
            {
                _rom.MonsterMd.Entries[Form.MdIndex].ShadowSize = (MonsterMDEntry.PokemonShadowSize)imported.ShadowSize.Value;
                _rom.IsMonsterMdDirty = true;
            }

            if (animNames.Count > 0)
            {
                _rom.SprConf[SpriteIndex.ToString()] = animNames.ToDictionary(
                    kvp => kvp.Key.ToString(),
                    kvp => kvp.Value.ToList());
                _rom.IsSprConfDirty = true;
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(PokemonFormSpritesViewModel));
        }
    }
}
