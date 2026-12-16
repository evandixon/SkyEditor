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
    public class SkySaveHeldItemViewModel : ViewModel
    {
        private static readonly List<ListItem> SkyItemOptions =
            Lists.SkyItems.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

        private static readonly List<ListItem> SkyMoveItemOptions =
            Lists.SkyItemsMovesOnly.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

        private readonly SkySavePartyViewModel? party;

        public SkySaveHeldItemViewModel() : this(new SkyHeldItem(), null)
        {
        }

        public SkySaveHeldItemViewModel(SkyHeldItem item, SkySavePartyViewModel? party = null)
        {
            this.party = party;
            this._itemId = item.ID.ToString();
            this.ContainedItemId = item.ContainedItemID.ToString();
            this.Quantity = item.Quantity;
            this.IsValid = item.IsValid;
            this.Flag1 = item.Flag1;
            this.Flag2 = item.Flag2;
            this.Flag3 = item.Flag3;
            this.Flag4 = item.Flag4;
            this.Flag5 = item.Flag5;
            this.Flag6 = item.Flag6;
            this.Flag7 = item.Flag7;
            this.Holder = item.Holder.ToString();
        }

        public SkyHeldItem ToModel()
        {
            var item = new SkyHeldItem
            {
                ID = ParsedItemId,
                IsValid = this.IsValid,
                Flag1 = this.Flag1,
                Flag2 = this.Flag2,
                Flag3 = this.Flag3,
                Flag4 = this.Flag4,
                Flag5 = this.Flag5,
                Flag6 = this.Flag6,
                Flag7 = this.Flag7,
                Holder = this.HolderValue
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

        [Display(Name = "Is Valid")]
        public bool IsValid { get; set; }

        [Display(Name = "Flag 1")]
        public bool Flag1 { get; set; }

        [Display(Name = "Flag 2")]
        public bool Flag2 { get; set; }

        [Display(Name = "Flag 3")]
        public bool Flag3 { get; set; }

        [Display(Name = "Flag 4")]
        public bool Flag4 { get; set; }

        [Display(Name = "Flag 5")]
        public bool Flag5 { get; set; }

        [Display(Name = "Flag 6")]
        public bool Flag6 { get; set; }

        [Display(Name = "Flag 7")]
        public bool Flag7 { get; set; }

        [Display(Name = "Holder")]
        public string? Holder { get; set; }

        public ItemHolder HolderValue => Enum.TryParse<ItemHolder>(Holder, out var holder) ? holder : ItemHolder.None;

        public string GetItemDisplayName() => GetItemName(ItemId);

        public string GetContainedItemDisplayName() => GetItemName(ContainedItemId);

        public IReadOnlyList<int> GetSetFlagNumbers()
        {
            var flags = new List<int>(7);
            if (Flag1) flags.Add(1);
            if (Flag2) flags.Add(2);
            if (Flag3) flags.Add(3);
            if (Flag4) flags.Add(4);
            if (Flag5) flags.Add(5);
            if (Flag6) flags.Add(6);
            if (Flag7) flags.Add(7);
            return flags;
        }

        public string? GetHolderDisplayName()
        {
            var holder = HolderValue;
            if (holder == ItemHolder.None)
            {
                return null;
            }

            return ResolveTeamMemberName(holder) ?? $"Team Member {(int)holder}";
        }

        private static string GetItemName(string? rawId)
        {
            if (int.TryParse(rawId, out var id) && Lists.SkyItems.TryGetValue(id, out var name))
            {
                return name;
            }

            return string.Format(Resources.Language.UnknownItem, rawId ?? "0");
        }

        private string? ResolveTeamMemberName(ItemHolder holder)
        {
            if (holder == ItemHolder.None)
            {
                return null;
            }

            var index = (int)holder - 1;
            var members = party?.ActivePokemon;
            if (members != null && index >= 0 && index < members.Count)
            {
                var member = members[index];
                if (!string.IsNullOrWhiteSpace(member.Name))
                {
                    return member.Name;
                }

                if (int.TryParse(member.ID.PokemonId, out var pokemonId) && Lists.ExplorersPokemon.TryGetValue(pokemonId, out var speciesName))
                {
                    return speciesName;
                }
            }

            return null;
        }

        private List<ListItem> GetHolderOptions()
        {
            var options = new List<ListItem>
            {
                new("None", nameof(ItemHolder.None))
            };

            var holders = new[]
            {
                ItemHolder.TeamMember1,
                ItemHolder.TeamMember2,
                ItemHolder.TeamMember3,
                ItemHolder.TeamMember4
            };

            if (party != null)
            {
                foreach (var holder in holders)
                {
                    var memberName = ResolveTeamMemberName(holder);
                    if (memberName != null)
                    {
                        options.Add(new ListItem(memberName, holder.ToString()));
                    }
                    else if (HolderValue == holder)
                    {
                        options.Add(new ListItem($"Team Member {(int)holder}", holder.ToString()));
                    }
                }
            }
            else
            {
                foreach (var holder in holders)
                {
                    options.Add(new ListItem($"Team Member {(int)holder}", holder.ToString()));
                }
            }

            return options;
        }

        protected override IEnumerable<FormFieldDefinition> GetListFormFields()
        {
            yield return new CustomFormFieldDefinition(() => ItemId, nameof(SkySaveHeldItemViewModel));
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
            yield return new SingleSelectDropDownFormFieldDefinition(() => Holder, GetHolderOptions());
            yield return FormField(() => IsBox, readOnly: true);
            yield return FormField(() => IsUsedTM, readOnly: true);
            yield return FormField(() => IsStackableItem, readOnly: true);
            yield return FormField(() => IsValid);
            yield return FormField(() => Flag1);
            yield return FormField(() => Flag2);
            yield return FormField(() => Flag3);
            yield return FormField(() => Flag4);
            yield return FormField(() => Flag5);
            yield return FormField(() => Flag6);
            yield return FormField(() => Flag7);
        }
    }
}
