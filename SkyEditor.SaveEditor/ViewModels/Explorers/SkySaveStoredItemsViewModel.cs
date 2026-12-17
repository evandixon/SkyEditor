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
    public class SkySaveStoredItemsViewModel : SectionViewModel
    {
        public SkySaveStoredItemsViewModel(string name, List<ExplorersItem> items)
        {
            HeaderName = name;
            Items = items.Select(i => new SkySaveStoredItemViewModel(i)).ToList();
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName { get; }

        [Display(Name = "Items")]
        public List<SkySaveStoredItemViewModel> Items { get; set; }

        public List<ExplorersItem> ToModel()
        {
            return Items.Select(i => i.ToModel()).ToList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Items, TableEditMode.Dialog);
        }
    }
}
