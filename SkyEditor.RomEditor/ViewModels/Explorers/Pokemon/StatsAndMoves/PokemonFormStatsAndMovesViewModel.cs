using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.StatsAndMoves
{
    public class PokemonFormStatsAndMovesViewModel : SectionViewModel
    {
        public PokemonFormStatsAndMovesViewModel(PokemonFormViewModel form)
        {
            Form = form ?? throw new ArgumentNullException(nameof(form));
            IsEditable = form.MdIndex > 0 && form.MdIndex < MonsterConstants.DefaultNumEntities;

            Graph = new GraphTabViewModel(form);
            Stats = new StatsTabViewModel(form, IsEditable);
            LevelUpMoves = new LevelUpMovesTabViewModel(form, IsEditable);
            HmTmMoves = new MoveListTabViewModel(form, "HM/TM Moves", isEgg: false, IsEditable);
            EggMoves = new MoveListTabViewModel(form, "Egg Moves", isEgg: true, IsEditable);

            Tabs = [Graph, Stats, LevelUpMoves, HmTmMoves, EggMoves];
        }

        public PokemonFormViewModel Form { get; }
        public bool IsEditable { get; }
        public override string? HeaderName => "Stats and Moves";
        public override bool HideFieldNames => true;

        public GraphTabViewModel Graph { get; }
        public StatsTabViewModel Stats { get; }
        public LevelUpMovesTabViewModel LevelUpMoves { get; }
        public MoveListTabViewModel HmTmMoves { get; }
        public MoveListTabViewModel EggMoves { get; }

        public List<ViewModel> Tabs { get; }

        public void CommitToModel()
        {
            if (!IsEditable)
            {
                return;
            }
            Stats.CommitToModel();
            LevelUpMoves.CommitToModel();
            HmTmMoves.CommitToModel();
            EggMoves.CommitToModel();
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
