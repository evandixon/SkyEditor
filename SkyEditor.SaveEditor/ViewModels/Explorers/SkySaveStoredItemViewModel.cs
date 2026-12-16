using SkyEditor.SaveEditor.Infrastructure;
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
    public class SkySaveStoredItemViewModel : ViewModel
    {
        private static readonly List<ListItem> SkyItemOptions =
            Lists.SkyItems.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

        private static readonly List<ListItem> SkyMoveItemOptions =
            Lists.SkyItemsMovesOnly.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

        public SkySaveStoredItemViewModel() : this(new ExplorersItem())
        {
        }

        public SkySaveStoredItemViewModel(ExplorersItem item)
        {
            this._itemId = item.ID.ToString();
            this.ContainedItemId = item.ContainedItemID.ToString();
            this.Quantity = item.Quantity;
        }

        public ExplorersItem ToModel()
        {
            var item = new ExplorersItem
            {
                ID = ParsedItemId
            };

            if (int.TryParse(this.ContainedItemId, out var containedItemId) && (!item.IsUsedTM || containedItemId >= 188))
            {
                item.ContainedItemID = containedItemId;
            }

            item.Quantity = this.Quantity;

            return item;
        }

        [Display(Name = "Item")]
        public string? ItemId
        {
            get => _itemId;
            set
            {
                if (_itemId == value)
                {
                    return;
                }

                _itemId = value;
                RaisePropertyChanged(nameof(ItemId));
                RaisePropertyChanged(nameof(IsBox));
                RaisePropertyChanged(nameof(IsUsedTM));
                RaisePropertyChanged(nameof(IsStackableItem));
            }
        }
        private string? _itemId;

        private int ParsedItemId => int.TryParse(ItemId, out var itemId) ? itemId : 0;
        private ExplorersItem ItemMetadata => new(ParsedItemId, 0);

        [Display(Name = "Contained Item")]
        public string? ContainedItemId { get; set; }

        [Display(Name = "Quantity")]
        public int Quantity { get; set; }

        [Display(Name = "Is Box")]
        public bool IsBox => ItemMetadata.IsBox;

        [Display(Name = "Is Used TM")]
        public bool IsUsedTM => ItemMetadata.IsUsedTM;

        [Display(Name = "Is Stackable Item")]
        public bool IsStackableItem => ItemMetadata.IsStackableItem;

        public string GetItemDisplayName() => GetItemName(ItemId);

        public string GetContainedItemDisplayName() => GetItemName(ContainedItemId);

        private static string GetItemName(string? rawId)
        {
            if (int.TryParse(rawId, out var id) && Lists.SkyItems.TryGetValue(id, out var name))
            {
                return name;
            }

            return string.Format(Resources.Language.UnknownItem, rawId ?? "0");
        }

        protected override IEnumerable<FormFieldDefinition> GetListFormFields()
        {
            yield return new CustomFormFieldDefinition(() => ItemId, nameof(SkySaveStoredItemViewModel));
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            var containedItemField = new SingleSelectDropDownFormFieldDefinition(
                () => ContainedItemId,
                IsUsedTM ? SkyMoveItemOptions : SkyItemOptions)
            {
                IsVisible = IsBox || IsUsedTM
            };

            var quantityField = FormField(() => Quantity);
            quantityField.IsVisible = IsStackableItem;

            var itemIdField = new SingleSelectDropDownFormFieldDefinition(() => ItemId, SkyItemOptions)
            {
                OnValueChanged = _ =>
                {
                    if (IsUsedTM && (!int.TryParse(ContainedItemId, out var currentContainedId) || !Lists.SkyItemsMovesOnly.ContainsKey(currentContainedId)))
                    {
                        ContainedItemId = Lists.SkyItemsMovesOnly.Keys.First().ToString();
                        RaisePropertyChanged(nameof(ContainedItemId));
                    }

                    containedItemField.Items = IsUsedTM ? SkyMoveItemOptions : SkyItemOptions;
                    containedItemField.IsVisible = IsBox || IsUsedTM;
                    quantityField.IsVisible = IsStackableItem;
                }
            };

            yield return itemIdField;
            yield return containedItemField;
            yield return quantityField;
            yield return FormField(() => IsBox, readOnly: true);
            yield return FormField(() => IsUsedTM, readOnly: true);
            yield return FormField(() => IsStackableItem, readOnly: true);
        }
    }
}
