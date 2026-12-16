using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    public class TDSaveHeldItemsViewModel : SectionViewModel
    {
        public TDSaveHeldItemsViewModel(string name, List<TDHeldItem> items, TDSavePartyViewModel? party = null)
        {
            this.party = party;
            HeaderName = name;
            Items = items.Select(i => new TDSaveHeldItemViewModel(i, party)).ToList();
        }

        private readonly TDSavePartyViewModel? party;

        public override bool HideFieldNames => true;

        public List<TDHeldItem> ToModel()
        {
            return Items.Select(i => i.ToModel()).ToList();
        }

        public override string? HeaderName { get; }

        [Display(Name = "Items")]
        public List<TDSaveHeldItemViewModel> Items { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Items, TableEditMode.Dialog, newItemCreator: () => new TDSaveHeldItemViewModel(new TDHeldItem { IsValid = true }, party));
        }
    }
}
