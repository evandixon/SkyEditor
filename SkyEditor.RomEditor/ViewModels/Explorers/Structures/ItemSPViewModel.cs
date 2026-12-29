using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class ItemSPViewModel : ViewModel
    {
        public ItemSPViewModel(ItemSP model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Items = model.Items.Select((i, idx) => new EntryViewModel { Index = idx, Rarity = i.Rarity.ToString(), TargetID = i.TargetID }).ToList();
        }

        private readonly ItemSP model;
        public List<EntryViewModel> Items { get; set; }

        public ItemSP ToModel()
        {
            model.Items = Items.Select(i => new ItemSP.Item(Enum.Parse<ItemSP.Item.ItemRarity>(i.Rarity), (ushort)i.TargetID)).ToList();
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Items);
        }

        public class EntryViewModel : ViewModel
        {
            public int Index { get; set; }
            public string Rarity { get; set; } = string.Empty;
            [Display(Name = "Target ID")] public int TargetID { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return new SingleSelectDropDownFormFieldDefinition(() => Rarity, Enum.GetNames<ItemSP.Item.ItemRarity>());
                yield return FormField(() => TargetID);
            }
        }
    }
}
