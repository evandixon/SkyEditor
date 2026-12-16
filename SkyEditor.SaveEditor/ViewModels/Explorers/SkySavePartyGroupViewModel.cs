using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    /// <summary>
    /// Groups a party's active Pokemon and its held-item bag into sub-tabs.
    /// </summary>
    public class SkySavePartyGroupViewModel : SectionViewModel
    {
        public SkySavePartyGroupViewModel(string headerName, List<SkyActivePokemon> activePokemon, List<SkyHeldItem> heldItems)
        {
            this.HeaderName = headerName;
            this.Pokemon = new SkySavePartyViewModel("skysaveviewmodel_party_pokemon", activePokemon);
            this.Bag = new SkySaveHeldItemsViewModel("skysaveviewmodel_party_bag", heldItems, this.Pokemon);

            this.Tabs = [Pokemon, Bag];
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName { get; }

        public SkySavePartyViewModel Pokemon { get; }
        public SkySaveHeldItemsViewModel Bag { get; }

        [Display(Name = "Tabs")]
        public List<ViewModel> Tabs { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs);
        }
    }
}
