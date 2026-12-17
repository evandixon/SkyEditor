using SkyEditor.SaveEditor.Infrastructure;
using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Rescue
{
    public class RBSaveHeldItemViewModel : ViewModel
    {
        private static readonly List<ListItem> RBItemOptions =
            Lists.RBItems.Select(i => new ListItem(i.Value, i.Key.ToString())).ToList();

        public RBSaveHeldItemViewModel() : this(new RBHeldItem())
        {
        }

        public RBSaveHeldItemViewModel(RBHeldItem item)
        {
            this.ItemId = item.ID.ToString();
            this.Parameter = item.Parameter;
            this.IsValid = item.IsValid;
            this.Flag1 = item.Flag1;
            this.Flag2 = item.Flag2;
            this.Flag3 = item.Flag3;
            this.Flag4 = item.Flag4;
            this.Flag5 = item.Flag5;
            this.Flag6 = item.Flag6;
            this.Flag7 = item.Flag7;
        }

        public RBHeldItem ToModel()
        {
            return new RBHeldItem
            {
                ID = int.TryParse(this.ItemId, out var id) ? id : 0,
                Parameter = this.Parameter,
                IsValid = this.IsValid,
                Flag1 = this.Flag1,
                Flag2 = this.Flag2,
                Flag3 = this.Flag3,
                Flag4 = this.Flag4,
                Flag5 = this.Flag5,
                Flag6 = this.Flag6,
                Flag7 = this.Flag7
            };
        }

        [Display(Name = "Item")]
        public string? ItemId { get; set; }

        [Display(Name = "Parameter")]
        public int Parameter { get; set; }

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

        public string GetItemDisplayName()
        {
            if (int.TryParse(ItemId, out var id) && Lists.RBItems.TryGetValue(id, out var name))
            {
                return name;
            }

            return string.Format(Resources.Language.UnknownItem, ItemId ?? "0");
        }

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

        protected override IEnumerable<FormFieldDefinition> GetListFormFields()
        {
            yield return new CustomFormFieldDefinition(() => ItemId, nameof(RBSaveHeldItemViewModel));
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new SingleSelectDropDownFormFieldDefinition(() => ItemId, RBItemOptions);
            yield return FormField(() => Parameter);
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
