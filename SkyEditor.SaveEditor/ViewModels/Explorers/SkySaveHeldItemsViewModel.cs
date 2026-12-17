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
    public class SkySaveHeldItemsViewModel : SectionViewModel
    {
        public SkySaveHeldItemsViewModel(string name, List<SkyHeldItem> items, SkySavePartyViewModel? party = null)
        {
            this.party = party;
            HeaderName = name;
            Items = items.Select(i => new SkySaveHeldItemViewModel(i, party)).ToList();
        }

        private readonly SkySavePartyViewModel? party;

        public override bool HideFieldNames => true;

        public List<SkyHeldItem> ToModel()
        {
            return Items.Select(i => i.ToModel()).ToList();
        }

        public override string? HeaderName { get; }


        [Display(Name = "Items")]
        public List<SkySaveHeldItemViewModel> Items { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Items, TableEditMode.Dialog, newItemCreator: () => new SkySaveHeldItemViewModel(new SkyHeldItem(), party));
        }
    }
}
