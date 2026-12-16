using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    /// <summary>
    /// Groups a party's active Pokemon and its held-item bag into sub-tabs.
    /// </summary>
    public class TDSavePartyGroupViewModel : SectionViewModel
    {
        public TDSavePartyGroupViewModel(string headerName, List<TDActivePokemon> activePokemon, List<TDHeldItem> heldItems)
        {
            this.HeaderName = headerName;
            this.Pokemon = new TDSavePartyViewModel("tdsaveviewmodel_party_pokemon", activePokemon);
            this.Bag = new TDSaveHeldItemsViewModel("tdsaveviewmodel_party_bag", heldItems, this.Pokemon);

            this.Tabs = [Pokemon, Bag];
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName { get; }

        public TDSavePartyViewModel Pokemon { get; }
        public TDSaveHeldItemsViewModel Bag { get; }

        [Display(Name = "Tabs")]
        public List<ViewModel> Tabs { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs);
        }
    }
}
