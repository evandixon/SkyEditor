using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    public class SkySaveViewModel : ViewModel
    {
        public SkySaveViewModel(SkySave model)
        {
            this.model = model;

            this.General = new SkySaveGeneralViewModel(model);
            this.Party = new SkySavePartyGroupViewModel("skysaveviewmodel_party", model.ActivePokemon, model.HeldItems);
            this.SpEpisodeParty = new SkySavePartyGroupViewModel("skysaveviewmodel_spepisodeparty", model.SpEpisodeActivePokemon, model.SpEpisodeHeldItems);
            this.StoredItems = new SkySaveStoredItemsViewModel("skysaveviewmodel_inventory_storeditems", model.StoredItems);
            this.StoredPokemon = new SkySavePokemonStorageViewModel(model);
            this.History = new SkySaveHistoryViewModel(model);

            LinkPartyToStoredPokemon(this.Party.Pokemon, "In Party");
            LinkPartyToStoredPokemon(this.SpEpisodeParty.Pokemon, "In Sp. Episode Party");

            this.Tabs = [General, Party, SpEpisodeParty, StoredItems, StoredPokemon, History];
        }

        private void LinkPartyToStoredPokemon(SkySavePartyViewModel party, string partyLabel)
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

        private readonly SkySave model;

        public SkySave ToModel()
        {
            this.General.UpdateModel(model);
            model.ActivePokemon = this.Party.Pokemon.ToModel();
            model.HeldItems = this.Party.Bag.ToModel();
            model.SpEpisodeActivePokemon = this.SpEpisodeParty.Pokemon.ToModel();
            model.SpEpisodeHeldItems = this.SpEpisodeParty.Bag.ToModel();
            model.StoredItems = this.StoredItems.ToModel();
            this.StoredPokemon.UpdateModel(model);
            this.History.UpdateModel(model);

            return this.model;
        }

        public override bool HideFieldNames => true;

        private SkySaveGeneralViewModel General { get; }
        private SkySavePartyGroupViewModel Party { get; }
        private SkySavePartyGroupViewModel SpEpisodeParty { get; }
        private SkySaveStoredItemsViewModel StoredItems { get; }
        private SkySavePokemonStorageViewModel StoredPokemon { get; }
        private SkySaveHistoryViewModel History { get; }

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
