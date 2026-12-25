using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Portraits;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Settings;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Sprites;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.StatsAndMoves;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class PokemonFormViewModel : ViewModel
    {
        public PokemonFormViewModel(ExplorersSkyPokemonViewModel parent, int mdIndex)
        {
            Parent = parent ?? throw new ArgumentNullException(nameof(parent));
            MdIndex = mdIndex;
            BaseId = parent.Rom.HasExpandPokeList ? mdIndex : (mdIndex % MonsterConstants.DefaultNumEntities);

            General = new PokemonFormGeneralTabViewModel(this);
            bool isStatsAndMovesEditable = mdIndex > 0 && mdIndex < MonsterConstants.DefaultNumEntities;
            IsStatsAndMovesEditable = isStatsAndMovesEditable;
            Graph = new GraphTabViewModel(this);
            Stats = new StatsTabViewModel(this, isStatsAndMovesEditable);
            Moves = new PokemonFormMovesViewModel(this, isStatsAndMovesEditable);
            Portraits = new PokemonFormPortraitsViewModel(this);
            Sprites = new PokemonFormSpritesViewModel(this);
            Evolution = new EvolutionTabViewModel(this);
            ExclusiveItems = new ExclusiveItemsTabViewModel(this);
            Other = new OtherTabViewModel(this);

            Tabs = [General, Graph, Stats, Moves, Portraits, Sprites, Evolution, ExclusiveItems, Other];
        }

        public ExplorersSkyPokemonViewModel Parent { get; }
        public int MdIndex { get; }
        public int BaseId { get; }
        public override bool HideFieldNames => true;

        public string Title
        {
            get
            {
                var lang = Parent.Rom.PrimaryLanguage;
                string name = $"Pokemon {BaseId}";
                if (lang != null)
                {
                    var range = lang.GetStringBlockRange(LanguageString.StringBlock.PokemonNames, Parent.Rom.RomRegion);
                    int idx = range.Begin + BaseId;
                    if (idx >= 0 && idx < lang.Items.Count)
                    {
                        name = lang.Items[idx];
                    }
                }
                return $"${MdIndex:0000}: {name}";
            }
        }

        public string BaseIdDisplay => Parent.Rom.HasExpandPokeList ? "See Entity ID" : $"#{BaseId:000}";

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

        public bool IsStatsAndMovesEditable { get; }
        public PokemonFormGeneralTabViewModel General { get; }
        public GraphTabViewModel Graph { get; }
        public StatsTabViewModel Stats { get; }
        public PokemonFormMovesViewModel Moves { get; }
        public PokemonFormPortraitsViewModel Portraits { get; }
        public PokemonFormSpritesViewModel Sprites { get; }
        public EvolutionTabViewModel Evolution { get; }
        public ExclusiveItemsTabViewModel ExclusiveItems { get; }
        public OtherTabViewModel Other { get; }

        public List<ViewModel> Tabs { get; }

        public byte[]? GetPortraitPreviewPng(int scale = 2)
        {
            var kao = Parent.Rom.Kao;
            int kaoIdx = MdIndex - 1;
            if (kao == null || kaoIdx < 0 || kaoIdx >= kao.Entries.Count)
            {
                return null;
            }
            return kao.Entries[kaoIdx][0]?.ToPngBytes(scale);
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
            var lang = Parent.Rom.PrimaryLanguage;
            if (lang != null)
            {
                var range = lang.GetStringBlockRange(LanguageString.StringBlock.TypeNames, Parent.Rom.RomRegion);
                if (typeId >= 0 && range.Begin + typeId < range.End && range.Begin + typeId < lang.Items.Count)
                {
                    return lang.Items[range.Begin + typeId];
                }
            }
            return $"Type {typeId}";
        }

        public void CommitToModel()
        {
            var rom = Parent.Rom;
            var md = rom.MonsterMd;
            if (md == null || MdIndex < 0 || MdIndex >= md.Entries.Count)
            {
                return;
            }

            General.CommitToModel();
            if (IsStatsAndMovesEditable)
            {
                Stats.CommitToModel();
                Moves.CommitToModel();
            }
            Evolution.CommitToModel();
            ExclusiveItems.CommitToModel();
            Other.CommitToModel();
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
