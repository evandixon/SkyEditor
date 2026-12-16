using SkyEditor.SaveEditor.Infrastructure;
using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Rescue
{
    public class RBSaveStoredItemViewModel : ViewModel
    {
        private static readonly List<ListItem> RBItemOptions =
            Lists.RBItems.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

        public RBSaveStoredItemViewModel() : this(new RBStoredItem { ItemID = 1, Quantity = 1 })
        {
        }

        public RBSaveStoredItemViewModel(RBStoredItem item)
        {
            this.ItemId = item.ItemID.ToString();
            this.Quantity = item.Quantity;
        }

        public RBStoredItem ToModel()
        {
            return new RBStoredItem
            {
                ItemID = int.TryParse(this.ItemId, out var id) ? id : 0,
                Quantity = this.Quantity
            };
        }

        [Display(Name = "Item")]
        public string? ItemId { get; set; }

        [Display(Name = "Quantity")]
        public int Quantity { get; set; }

        public string GetItemDisplayName()
        {
            if (int.TryParse(ItemId, out var id) && Lists.RBItems.TryGetValue(id, out var name))
            {
                return name;
            }

            return string.Format(Resources.Language.UnknownItem, ItemId ?? "0");
        }

        protected override IEnumerable<FormFieldDefinition> GetListFormFields()
        {
            yield return new CustomFormFieldDefinition(() => ItemId, nameof(RBSaveStoredItemViewModel));
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new SingleSelectDropDownFormFieldDefinition(() => ItemId, RBItemOptions);
            yield return FormField(() => Quantity);
        }
    }
}
