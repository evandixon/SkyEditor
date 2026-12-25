using Mimeo.DynamicUI;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Sprites;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.MainPage
{
    public class PokemonMainPageViewModel : ViewModel
    {
        public PokemonMainPageViewModel(ExplorersSkyPokemonViewModel parent)
        {
            Parent = parent ?? throw new ArgumentNullException(nameof(parent));
            PokemonData = new PokemonDataTabViewModel(this);
            PersonalityGroups = new PersonalityGroupsTabViewModel(this);
            SpecialPersonalities = new SpecialPersonalitiesTabViewModel(this);
            SpriteChecker = new SpriteCheckerTabViewModel(this, new PokemonFormSpritesViewModel(parent.Rom));
            Tabs = [PokemonData, PersonalityGroups, SpecialPersonalities, SpriteChecker];
        }

        public ExplorersSkyPokemonViewModel Parent { get; }
        public override bool HideFieldNames => true;

        public PokemonDataTabViewModel PokemonData { get; }
        public PersonalityGroupsTabViewModel PersonalityGroups { get; }
        public SpecialPersonalitiesTabViewModel SpecialPersonalities { get; }
        public SpriteCheckerTabViewModel SpriteChecker { get; }

        public List<ViewModel> Tabs { get; }

        public void InitializeFromRom()
        {
            PersonalityGroups.Initialize();
            SpecialPersonalities.Initialize();
        }

        public void CommitPendingEdits()
        {
            PersonalityGroups.CommitToModel();
            SpecialPersonalities.CommitToModel();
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
