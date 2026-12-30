using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using SkyEditor.RomEditor.Models.Explorers.Message;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class ExclusiveItemsTabViewModel : SectionViewModel
    {
        private readonly int _mdIndex;
        private readonly MonsterMDFile _monsterMd;
        private readonly LanguageString? _primaryLanguage;

        public ExclusiveItemsTabViewModel(int mdIndex, MonsterMDFile monsterMd, LanguageString? primaryLanguage)
        {
            _mdIndex = mdIndex;
            _monsterMd = monsterMd ?? throw new ArgumentNullException(nameof(monsterMd));
            _primaryLanguage = primaryLanguage;
            var e = _monsterMd.Entries[mdIndex];
            Item1 = e.ExclusiveItem1.ToString();
            Item2 = e.ExclusiveItem2.ToString();
            Item3 = e.ExclusiveItem3.ToString();
            Item4 = e.ExclusiveItem4.ToString();
        }

        public override string? HeaderName => "Exclusive Items";

        [Display(Name = "Item 1")] public string Item1 { get; set; } = string.Empty;
        [Display(Name = "Item 2")] public string Item2 { get; set; } = string.Empty;
        [Display(Name = "Item 3")] public string Item3 { get; set; } = string.Empty;
        [Display(Name = "Item 4")] public string Item4 { get; set; } = string.Empty;

        private List<ListItem> GetItemOptions()
        {
            var itemNames = _primaryLanguage?.GetStringBlock(LanguageStringBlock.ItemNames);
            var list = new List<ListItem>(MonsterConstants.ExclusiveItemCount + 1)
            {
                new("-1: None", "-1")
            };

            for (int i = 0; i < MonsterConstants.ExclusiveItemCount; i++)
            {
                string name = itemNames != null && i < itemNames.Count ? itemNames[i] : $"Item {i}";
                list.Add(new ListItem($"{i}: {name}", i.ToString()));
            }
            return list;
        }

        public void CommitToModel()
        {
            var e = _monsterMd.Entries[_mdIndex];
            if (short.TryParse(Item1, out short i1)) e.ExclusiveItem1 = i1;
            if (short.TryParse(Item2, out short i2)) e.ExclusiveItem2 = i2;
            if (short.TryParse(Item3, out short i3)) e.ExclusiveItem3 = i3;
            if (short.TryParse(Item4, out short i4)) e.ExclusiveItem4 = i4;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            var items = GetItemOptions();
            yield return new SingleSelectDropDownFormFieldDefinition(() => Item1, items);
            yield return new SingleSelectDropDownFormFieldDefinition(() => Item2, items);
            yield return new SingleSelectDropDownFormFieldDefinition(() => Item3, items);
            yield return new SingleSelectDropDownFormFieldDefinition(() => Item4, items);
        }
    }
}
