using Mimeo.DynamicUI;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Moves
{
    public class PokemonFormMovesViewModel : SectionViewModel
    {
        public PokemonFormMovesViewModel(PokemonFormViewModel form, bool isEditable)
        {
            Form = form ?? throw new ArgumentNullException(nameof(form));
            IsEditable = isEditable;

            var wazaP = form.Parent.Rom.WazaP;
            var learnset = form.MdIndex >= 0 && form.MdIndex < wazaP.PokemonLearnsets.Count
                ? wazaP.PokemonLearnsets[form.MdIndex]
                : null;

            LevelUpMoves = new LevelUpMovesTabViewModel(form, learnset?.LevelUpMoves, isEditable);
            HmTmMoves = new MoveListTabViewModel(form, "HM/TM", learnset?.TMMoves, isEditable);
            EggMoves = new MoveListTabViewModel(form, "Egg", learnset?.EggMoves, isEditable);

            Tabs = [LevelUpMoves, HmTmMoves, EggMoves];
        }

        public PokemonFormViewModel Form { get; }
        public bool IsEditable { get; }
        public override string? HeaderName => "Moves";
        public override bool HideFieldNames => true;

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

            LevelUpMoves.CommitToModel();
            HmTmMoves.CommitToModel();
            EggMoves.CommitToModel();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }
    }
}
