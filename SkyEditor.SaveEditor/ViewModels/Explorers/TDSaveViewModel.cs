using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Collections.Generic;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    public class TDSaveViewModel : ViewModel
    {
        public TDSaveViewModel(TDSave model)
        {
            this.model = model;

            this.General = new TDSaveGeneralViewModel(model);
            this.Party = new TDSavePartyGroupViewModel("tdsaveviewmodel_party", model.ActivePokemon, model.HeldItems);
            this.StoredPokemon = new TDSavePokemonStorageViewModel(model);

            LinkPartyToStoredPokemon(this.Party.Pokemon, "In Party");

            this.Tabs = [General, Party, StoredPokemon];
        }

        private void LinkPartyToStoredPokemon(TDSavePartyViewModel party, string partyLabel)
        {
            foreach (var active in party.ActivePokemon)
            {
                if (active.RosterNumber >= 0 && active.RosterNumber < StoredPokemon.StoredPokemon.Count)
                {
                    var stored = StoredPokemon.StoredPokemon[active.RosterNumber];
                    active.LinkStoredPokemon(stored);
                    stored.LinkActivePokemon(active, partyLabel);
                }
            }
        }

        private readonly TDSave model;

        public TDSave ToModel()
        {
            this.General.UpdateModel(model);
            model.ActivePokemon = this.Party.Pokemon.ToModel();
            model.HeldItems = this.Party.Bag.ToModel();
            this.StoredPokemon.UpdateModel(model);

            return this.model;
        }

        public override bool HideFieldNames => true;

        private TDSaveGeneralViewModel General { get; }
        private TDSavePartyGroupViewModel Party { get; }
        private TDSavePokemonStorageViewModel StoredPokemon { get; }

        public List<ViewModel> Tabs { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }
    }
}
