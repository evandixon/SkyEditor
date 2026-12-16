using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Rescue
{
    public class RBSaveStoredItemsViewModel : SectionViewModel
    {
        public RBSaveStoredItemsViewModel(string name, List<RBStoredItem> items)
        {
            HeaderName = name;
            Items = items.Select(i => new RBSaveStoredItemViewModel(i)).ToList();
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName { get; }

        [Display(Name = "Items")]
        public List<RBSaveStoredItemViewModel> Items { get; set; }

        public List<RBStoredItem> ToModel()
        {
            return Items.Select(i => i.ToModel()).ToList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Items, TableEditMode.Dialog);
        }
    }
}
