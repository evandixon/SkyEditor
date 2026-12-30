using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using SkyEditor.RomEditor.Models.Explorers.Font;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.Models.Explorers.Overlay;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Moves;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class PokemonFormViewModel : ViewModel
    {
        public PokemonFormViewModel(
            int mdIndex,
            ExplorersArm9 arm9,
            ExplorersOverlay11 overlay11,
            MonsterMDFile monsterMd,
            MLevel mLevel,
            WazaP wazaP,
            MdEvo? mdEvo,
            TblTalk tblTalk,
            Kao kao,
            WanPack monsterBin,
            WanPack mGroundBin,
            WanPack mAttackBin,
            Dictionary<string, Dictionary<string, List<string>>> sprConf,
            IReadOnlyDictionary<string, LanguageString> languages,
            LanguageString? primaryLanguage)
        {
            MdIndex = mdIndex;
            _hasExpandPokeList = arm9.HasExpandPokeList;
            _kao = kao ?? throw new ArgumentNullException(nameof(kao));
            _primaryLanguage = primaryLanguage;
            BaseId = _hasExpandPokeList ? mdIndex : (mdIndex % MonsterConstants.DefaultNumEntities);

            General = new PokemonFormGeneralTabViewModel(
                mdIndex,
                BaseId,
                monsterMd,
                languages,
                primaryLanguage,
                overlay11.HasChangePokemonGroundAnim,
                overlay11.GroundIdleAnims,
                arm9.HasSpriteSizeInMonsterData);
            Graph = new GraphTabViewModel(mdIndex, monsterMd, mLevel, wazaP, primaryLanguage);
            Stats = new StatsTabViewModel(mdIndex, mLevel);
            Moves = new PokemonFormMovesViewModel(mdIndex, wazaP, primaryLanguage);
            Portraits = new PokemonFormPortraitsViewModel(mdIndex, kao);
            Sprites = new PokemonFormSpritesViewModel(
                mdIndex,
                monsterMd,
                monsterBin,
                mGroundBin,
                mAttackBin,
                sprConf,
                () => SpriteIndex,
                v => SpriteIndex = v,
                arm9.HasSpriteSizeInMonsterData);
            Evolution = new EvolutionTabViewModel(mdIndex, monsterMd, mdEvo);
            ExclusiveItems = new ExclusiveItemsTabViewModel(mdIndex, monsterMd, primaryLanguage);
            Other = new OtherTabViewModel(mdIndex, monsterMd);
            Personality = new PokemonFormPersonalityViewModel(
                tblTalk,
                languages,
                () => mdIndex >= 0 && mdIndex < tblTalk.MonsterPersonalities.Count ? tblTalk.MonsterPersonalities[mdIndex] : 0,
                v =>
                {
                    if (mdIndex >= 0 && mdIndex < tblTalk.MonsterPersonalities.Count)
                    {
                        tblTalk.MonsterPersonalities[mdIndex] = v;
                    }
                });

            bool hasLevelStats = (mdIndex - 1) >= 0 && (mdIndex - 1) < mLevel.Entries.Count;
            bool hasMoves = mdIndex >= 0 && mdIndex < wazaP.PokemonLearnsets.Count;
            bool hasPersonality = mdIndex >= 0 && mdIndex < tblTalk.MonsterPersonalities.Count;

            Tabs = [General];
            if (hasLevelStats)
            {
                Tabs.Add(Graph);
                Tabs.Add(Stats);
            }
            if (hasMoves)
            {
                Tabs.Add(Moves);
            }
            if (Portraits.IsValidEntry)
            {
                Tabs.Add(Portraits);
            }
            Tabs.Add(Sprites);
            if (hasPersonality)
            {
                Tabs.Add(Personality);
            }
            Tabs.Add(Evolution);
            Tabs.Add(ExclusiveItems);
            Tabs.Add(Other);
        }

        private readonly bool _hasExpandPokeList;
        private readonly Kao _kao;
        private readonly LanguageString? _primaryLanguage;

        public int MdIndex { get; }
        public int BaseId { get; }
        public override bool HideFieldNames => true;

        public string Title
        {
            get
            {
                string name = _primaryLanguage?.GetString(LanguageStringBlock.PokemonNames, BaseId)
                    ?? $"Pokemon {BaseId}";
                return $"${MdIndex:0000}: {name}";
            }
        }

        public string BaseIdDisplay => _hasExpandPokeList ? "See Entity ID" : $"#{BaseId:000}";

        public int EntityId
        {
            get => General.EntityId;
            set => General.EntityId = value;
        }

        public int SpriteIndex
        {
            get => General.SpriteIndex;
            set => General.SpriteIndex = value;
        }

        public PokemonFormGeneralTabViewModel General { get; }
        public GraphTabViewModel Graph { get; }
        public StatsTabViewModel Stats { get; }
        public PokemonFormMovesViewModel Moves { get; }
        public PokemonFormPortraitsViewModel Portraits { get; }
        public PokemonFormSpritesViewModel Sprites { get; }
        public EvolutionTabViewModel Evolution { get; }
        public ExclusiveItemsTabViewModel ExclusiveItems { get; }
        public OtherTabViewModel Other { get; }
        public PokemonFormPersonalityViewModel Personality { get; }

        public List<ViewModel> Tabs { get; }

        public byte[]? GetPortraitPreviewPng(int scale = 2)
        {
            int kaoIdx = MdIndex - 1;
            if (kaoIdx < 0 || kaoIdx >= _kao.Entries.Count)
            {
                return null;
            }
            return _kao.Entries[kaoIdx][0]?.ToPngBytes(scale);
        }

        public byte[]? GetSpritePreviewPng(int scale = 4)
        {
            if (EntityId <= 0 || SpriteIndex < 0)
            {
                return null;
            }
            var wan = Sprites.LoadWanFromMonsterBin(SpriteIndex);
            return wan != null ? WanRenderer.RenderFirstPreviewPng(wan, scale) : null;
        }

        public string GetTypeName(int typeId)
        {
            return _primaryLanguage?.GetString(LanguageStringBlock.TypeNames, typeId)
                ?? $"Type {typeId}";
        }

        public void CommitToModel()
        {
            General.CommitToModel();
            Stats.CommitToModel();
            Moves.CommitToModel();
            Evolution.CommitToModel();
            ExclusiveItems.CommitToModel();
            Other.CommitToModel();
            Personality.CommitToModel();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Top
            };
        }
    }
}
