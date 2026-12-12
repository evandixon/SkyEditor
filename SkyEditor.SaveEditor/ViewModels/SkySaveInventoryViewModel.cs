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
    public class SkySaveInventoryViewModel : SectionViewModel
    {
        public SkySaveInventoryViewModel(SkySave model, SkySavePartyViewModel party, SkySavePartyViewModel spEpisodeParty)
        {
            this.HeldItems = new SkySaveHeldItemsViewModel("skysaveviewmodel_inventory_helditems", model.HeldItems, party);
            this.SpEpisodeHeldItems = new SkySaveHeldItemsViewModel("skysaveviewmodel_inventory_spepisodehelditems", model.SpEpisodeHeldItems, spEpisodeParty);
            this.StoredItems = new SkySaveStoredItemsViewModel("skysaveviewmodel_inventory_storeditems", model.StoredItems);

            this.Tabs = [HeldItems, SpEpisodeHeldItems, StoredItems];
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName => "skysaveviewmodel_inventory";

        private SkySaveStoredItemsViewModel StoredItems { get; set; }
        private SkySaveHeldItemsViewModel HeldItems { get; set; }
        private SkySaveHeldItemsViewModel SpEpisodeHeldItems { get; set; }

        [Display(Name = "Tabs")]
        public List<ViewModel> Tabs { get; set; }

        public void UpdateModel(SkySave model)
        {
            model.StoredItems = this.StoredItems.ToModel();
            model.HeldItems = this.HeldItems.ToModel();
            model.SpEpisodeHeldItems = this.SpEpisodeHeldItems.ToModel();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs);
        }
    }
}
