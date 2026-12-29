using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class ItemPViewModel : ViewModel
    {
        public ItemPViewModel(ItemP model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Items = model.Items.Select(i => new ItemEntryViewModel(i)).ToList();
        }

        private readonly ItemP model;
        public List<ItemEntryViewModel> Items { get; set; }

        public ItemP ToModel()
        {
            model.Items = Items.Select(i => i.ToModel()).ToList();
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Items);
        }

        public class ItemEntryViewModel : ViewModel
        {
            public ItemEntryViewModel() : this(new ItemP.Item()) { }

            public ItemEntryViewModel(ItemP.Item entry)
            {
                this.entry = entry;
                Index = entry.Index;
                ID = entry.ID;
                BuyPrice = entry.BuyPrice;
                SellPrice = entry.SellPrice;
                Category = entry.Category.ToString();
                Sprite = entry.Sprite;
                ItemParameter1 = entry.ItemParameter1;
            }

            private readonly ItemP.Item entry;

            public int Index { get; set; }
            public int ID { get; set; }
            [Display(Name = "Buy Price")] public int BuyPrice { get; set; }
            [Display(Name = "Sell Price")] public int SellPrice { get; set; }
            public string Category { get; set; } = string.Empty;
            public int Sprite { get; set; }
            [Display(Name = "Parameter 1")] public int ItemParameter1 { get; set; }

            public ItemP.Item ToModel()
            {
                entry.Index = Index;
                entry.ID = (ushort)ID;
                entry.BuyPrice = (ushort)BuyPrice;
                entry.SellPrice = (ushort)SellPrice;
                entry.Category = Enum.Parse<ItemP.Item.ItemCategory>(Category);
                entry.Sprite = (byte)Sprite;
                entry.ItemParameter1 = (ushort)ItemParameter1;
                return entry;
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => ID);
                yield return FormField(() => BuyPrice);
                yield return FormField(() => SellPrice);
                yield return new SingleSelectDropDownFormFieldDefinition(() => Category, Enum.GetNames<ItemP.Item.ItemCategory>());
                yield return FormField(() => Sprite);
                yield return FormField(() => ItemParameter1);
            }
        }
    }
}
