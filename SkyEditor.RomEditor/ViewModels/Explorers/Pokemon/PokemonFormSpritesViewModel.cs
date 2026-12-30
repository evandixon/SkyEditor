using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using SkyEditor.RomEditor.Models.Explorers.Compression;
using SkyEditor.RomEditor.Models.Explorers.Monster;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class PokemonFormSpritesViewModel : SectionViewModel
    {
        public sealed record SpriteArchiveInfo(string Kind, string DisplayName, string FileName, Wan? Wan);
        public sealed record SpriteAnimationEntry(int AnimIndex, string Name, string ArchiveKind, string ArchiveLabel, Wan Wan, int GroupIndex);

        private readonly int _mdIndex;
        private readonly MonsterMDFile _monsterMd;
        private readonly BinPack _monsterBin;
        private readonly BinPack _mGroundBin;
        private readonly BinPack _mAttackBin;
        private readonly Dictionary<string, Dictionary<string, List<string>>> _sprConf;
        private readonly Func<int> _getSpriteIndex;
        private readonly Action<int> _setSpriteIndex;
        private readonly SpriteCheckerTabViewModel _spriteChecker;

        public PokemonFormSpritesViewModel(
            int mdIndex,
            MonsterMDFile monsterMd,
            BinPack monsterBin,
            BinPack mGroundBin,
            BinPack mAttackBin,
            Dictionary<string, Dictionary<string, List<string>>> sprConf,
            Func<int> getSpriteIndex,
            Action<int> setSpriteIndex,
            bool hasSpriteSizeInMonsterData)
        {
            _mdIndex = mdIndex;
            _monsterMd = monsterMd ?? throw new ArgumentNullException(nameof(monsterMd));
            _monsterBin = monsterBin ?? throw new ArgumentNullException(nameof(monsterBin));
            _mGroundBin = mGroundBin ?? throw new ArgumentNullException(nameof(mGroundBin));
            _mAttackBin = mAttackBin ?? throw new ArgumentNullException(nameof(mAttackBin));
            _sprConf = sprConf ?? throw new ArgumentNullException(nameof(sprConf));
            _getSpriteIndex = getSpriteIndex ?? throw new ArgumentNullException(nameof(getSpriteIndex));
            _setSpriteIndex = setSpriteIndex ?? throw new ArgumentNullException(nameof(setSpriteIndex));
            _spriteChecker = new SpriteCheckerTabViewModel(_monsterMd, hasSpriteSizeInMonsterData, this);
        }

        public override string? HeaderName => "Sprites";
        public override bool HideFieldNames => true;
        public PokemonFormSpritesViewModel Self => this;

        public int SpriteIndex
        {
            get => _getSpriteIndex();
            set
            {
                if (SpriteIndex != value)
                {
                    _setSpriteIndex(value);
                    RaisePropertyChanged(nameof(SpriteIndex));
                }
            }
        }

        public string SpriteCheckerReport => _spriteChecker.Report;

        public void FixSpriteInfo()
        {
            _spriteChecker.FixSpriteInfo();
            RaisePropertyChanged(nameof(SpriteCheckerReport));
        }

        public void CheckBodySizes()
        {
            _spriteChecker.CheckBodySizes();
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

            if (!_sprConf.TryGetValue(SpriteIndex.ToString(), out var animMap))
            {
                _sprConf.TryGetValue("0", out animMap);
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

        public Wan? LoadWanFromMonsterBin(int spriteIndex) => LoadCompressedSir0Wan(_monsterBin, spriteIndex);
        public Wan? LoadWanFromMAttackBin(int spriteIndex) => LoadCompressedSir0Wan(_mAttackBin, spriteIndex);

        public Wan? LoadWanFromMGroundBin(int spriteIndex)
        {
            if (spriteIndex < 0 || spriteIndex >= _mGroundBin.SubFiles.Count)
            {
                return null;
            }
            return Wan.FromBytes(_mGroundBin.SubFiles[spriteIndex]);
        }

        public void SaveWanToMonsterBin(int spriteIndex, Wan wan)
        {
            byte[] sir0 = wan.ToByteArray();
            byte[] compressed = Pkdpx.Compress(sir0);
            EnsureSubFileSlot(_monsterBin, spriteIndex);
            _monsterBin.SubFiles[spriteIndex] = compressed;
        }

        public void SaveWanToMAttackBin(int spriteIndex, Wan wan)
        {
            byte[] sir0 = wan.ToByteArray();
            byte[] compressed = Pkdpx.Compress(sir0);
            EnsureSubFileSlot(_mAttackBin, spriteIndex);
            _mAttackBin.SubFiles[spriteIndex] = compressed;
        }

        public void SaveWanToMGroundBin(int spriteIndex, Wan wan)
        {
            byte[] sir0 = wan.ToByteArray();
            EnsureSubFileSlot(_mGroundBin, spriteIndex);
            _mGroundBin.SubFiles[spriteIndex] = sir0;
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
            if (_sprConf.TryGetValue(SpriteIndex.ToString(), out var animMap))
            {
                return animMap;
            }
            return _sprConf.TryGetValue("0", out var fallback) ? fallback : null;
        }

        public byte[]? ExportSpriteBotZip()
        {
            if (SpriteIndex < 0) return null;
            var dungeon = LoadWanFromMonsterBin(SpriteIndex);
            var ground = LoadWanFromMGroundBin(SpriteIndex);
            var attack = LoadWanFromMAttackBin(SpriteIndex);
            var mdEntry = _monsterMd.Entries[_mdIndex];
            sbyte shadowSize = (sbyte)mdEntry.ShadowSize;
            return SpriteBotZipConverter.ExportZip(dungeon, ground, attack, shadowSize, GetEffectiveSprConf());
        }

        public void ExportSpriteBotToDirectory(string directoryPath)
        {
            if (SpriteIndex < 0) return;
            var dungeon = LoadWanFromMonsterBin(SpriteIndex);
            var ground = LoadWanFromMGroundBin(SpriteIndex);
            var attack = LoadWanFromMAttackBin(SpriteIndex);
            var mdEntry = _monsterMd.Entries[_mdIndex];
            sbyte shadowSize = (sbyte)mdEntry.ShadowSize;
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

            if (imported.ShadowSize.HasValue)
            {
                _monsterMd.Entries[_mdIndex].ShadowSize = (MonsterMDEntry.PokemonShadowSize)imported.ShadowSize.Value;
            }

            if (animNames.Count > 0)
            {
                _sprConf[SpriteIndex.ToString()] = animNames.ToDictionary(
                    kvp => kvp.Key.ToString(),
                    kvp => kvp.Value.ToList());
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(PokemonFormSpritesViewModel));
        }
    }
}
