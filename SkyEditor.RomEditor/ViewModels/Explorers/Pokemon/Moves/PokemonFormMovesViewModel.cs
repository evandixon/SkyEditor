using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using SkyEditor.RomEditor.Models.Explorers.Message;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Moves
{
    public class PokemonFormMovesViewModel : SectionViewModel
    {
        public PokemonFormMovesViewModel(int mdIndex, WazaP wazaP, LanguageString? primaryLanguage)
        {
            var learnset = mdIndex >= 0 && mdIndex < wazaP.PokemonLearnsets.Count
                ? wazaP.PokemonLearnsets[mdIndex]
                : null;

            LevelUpMoves = new LevelUpMovesTabViewModel(learnset?.LevelUpMoves, primaryLanguage);
            HmTmMoves = new MoveListTabViewModel("HM/TM", learnset?.TMMoves, primaryLanguage);
            EggMoves = new MoveListTabViewModel("Egg", learnset?.EggMoves, primaryLanguage);

            Tabs = [LevelUpMoves, HmTmMoves, EggMoves];
        }

        public override string? HeaderName => "Moves";
        public override bool HideFieldNames => true;

        public LevelUpMovesTabViewModel LevelUpMoves { get; }
        public MoveListTabViewModel HmTmMoves { get; }
        public MoveListTabViewModel EggMoves { get; }

        public List<ViewModel> Tabs { get; }

        public void CommitToModel()
        {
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
