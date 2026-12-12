using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.ViewModels
{
    public class SkySaveViewModel : ViewModel
    {
        public SkySaveViewModel(SkySave model)
        {
            this.model = model;

            this.General = new SkySaveGeneralViewModel(model);
            this.StoredPokemon = new SkySavePokemonStorageViewModel(model);
            this.Party = new SkySavePartyViewModel("skysaveviewmodel_party", model.ActivePokemon);
            this.SpEpisodeParty = new SkySavePartyViewModel("skysaveviewmodel_spepisodeparty", model.SpEpisodeActivePokemon);
            this.Inventory = new SkySaveInventoryViewModel(model, this.Party, this.SpEpisodeParty);
            this.History = new SkySaveHistoryViewModel(model);

            this.Tabs = [General, Inventory, Party, SpEpisodeParty, StoredPokemon, History];
        }

        private readonly SkySave model;

        public SkySave ToModel()
        {
            this.General.UpdateModel(model);
            this.Inventory.UpdateModel(model);
            this.StoredPokemon.UpdateModel(model);
            model.ActivePokemon = this.Party.ToModel();
            model.SpEpisodeActivePokemon = this.SpEpisodeParty.ToModel();
            this.History.UpdateModel(model);

            return this.model;
        }

        public override bool HideFieldNames => true;

        private SkySaveGeneralViewModel General { get; }
        private SkySaveInventoryViewModel Inventory { get; }
        private SkySavePokemonStorageViewModel StoredPokemon { get; }
        private SkySavePartyViewModel Party { get; }
        private SkySavePartyViewModel SpEpisodeParty { get; }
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
