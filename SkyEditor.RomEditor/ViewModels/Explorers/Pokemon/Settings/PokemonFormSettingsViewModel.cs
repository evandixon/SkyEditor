using Mimeo.DynamicUI;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Settings
{
    public class PokemonFormSettingsViewModel : SectionViewModel
    {
        public PokemonFormSettingsViewModel(PokemonFormViewModel form)
        {
            Form = form ?? throw new ArgumentNullException(nameof(form));

            Name = new NameTabViewModel(form);
            General = new GeneralTabViewModel(form);
            BaseStats = new BaseStatsTabViewModel(form);
            Evolution = new EvolutionTabViewModel(form);
            ExclusiveItems = new ExclusiveItemsTabViewModel(form);
            SpriteInfo = new SpriteInfoTabViewModel(form);
            Other = new OtherTabViewModel(form);

            Tabs = [Name, General, BaseStats, Evolution, ExclusiveItems, SpriteInfo, Other];
        }

        public PokemonFormViewModel Form { get; }
        public override string? HeaderName => "Settings";
        public override bool HideFieldNames => true;

        public NameTabViewModel Name { get; }
        public GeneralTabViewModel General { get; }
        public BaseStatsTabViewModel BaseStats { get; }
        public EvolutionTabViewModel Evolution { get; }
        public ExclusiveItemsTabViewModel ExclusiveItems { get; }
        public SpriteInfoTabViewModel SpriteInfo { get; }
        public OtherTabViewModel Other { get; }

        public List<ViewModel> Tabs { get; }

        public void CommitToModel()
        {
            Name.CommitToModel();
            General.CommitToModel();
            BaseStats.CommitToModel();
            Evolution.CommitToModel();
            ExclusiveItems.CommitToModel();
            SpriteInfo.CommitToModel();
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
