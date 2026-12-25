using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Settings
{
    public class ExclusiveItemsTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;

        public ExclusiveItemsTabViewModel(PokemonFormViewModel form)
        {
            _form = form;
            var e = form.Parent.Rom.MonsterMd!.Entries[form.MdIndex];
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
            var lang = _form.Parent.Rom.PrimaryLanguage;
            var itemRange = lang?.GetStringBlockRange(LanguageString.StringBlock.ItemNames, _form.Parent.Rom.RomRegion);
            var list = new List<ListItem>(MonsterConstants.ExclusiveItemCount + 1)
            {
                new("-1: None", "-1")
            };

            for (int i = 0; i < MonsterConstants.ExclusiveItemCount; i++)
            {
                string name = lang != null && itemRange != null && itemRange.Value.Begin + i < lang.Items.Count
                    ? lang.Items[itemRange.Value.Begin + i]
                    : $"Item {i}";
                list.Add(new ListItem($"{i}: {name}", i.ToString()));
            }
            return list;
        }

        public void CommitToModel()
        {
            var e = _form.Parent.Rom.MonsterMd!.Entries[_form.MdIndex];
            bool changed = false;
            if (short.TryParse(Item1, out short i1) && e.ExclusiveItem1 != i1) { e.ExclusiveItem1 = i1; changed = true; }
            if (short.TryParse(Item2, out short i2) && e.ExclusiveItem2 != i2) { e.ExclusiveItem2 = i2; changed = true; }
            if (short.TryParse(Item3, out short i3) && e.ExclusiveItem3 != i3) { e.ExclusiveItem3 = i3; changed = true; }
            if (short.TryParse(Item4, out short i4) && e.ExclusiveItem4 != i4) { e.ExclusiveItem4 = i4; changed = true; }
            if (changed)
            {
                _form.Parent.Rom.IsMonsterMdDirty = true;
            }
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
