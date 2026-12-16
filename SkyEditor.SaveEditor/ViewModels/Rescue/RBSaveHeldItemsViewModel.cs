using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Rescue
{
    public class RBSaveHeldItemsViewModel : SectionViewModel
    {
        public RBSaveHeldItemsViewModel(string name, List<RBHeldItem> items)
        {
            HeaderName = name;
            Items = items.Select(i => new RBSaveHeldItemViewModel(i)).ToList();
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName { get; }

        [Display(Name = "Items")]
        public List<RBSaveHeldItemViewModel> Items { get; set; }

        public List<RBHeldItem> ToModel()
        {
            return Items.Select(i => i.ToModel()).ToList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Items, TableEditMode.Dialog, newItemCreator: () => new RBSaveHeldItemViewModel(new RBHeldItem()));
        }
    }
}
