using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class MonsterMDFileViewModel : ViewModel
    {
        public MonsterMDFileViewModel(MonsterMDFile model)
        {
            Entries = model.Entries.Select((e, idx) => new EntryViewModel
            {
                Index = idx,
                EntityID = e.EntityID,
                DexNumber = e.DexNumber,
                Gender = e.Gender.ToString(),
                BaseHP = e.BaseHP,
                BaseATK = e.BaseATK,
                BaseDEF = e.BaseDEF,
                BaseSPATK = e.BaseSPATK,
                BaseSPDEF = e.BaseSPDEF,
                ExpYield = e.ExpYield
            }).ToList();
        }

        public List<EntryViewModel> Entries { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            public int Index { get; set; }
            [Display(Name = "Entity ID")] public int EntityID { get; set; }
            [Display(Name = "Dex Number")] public int DexNumber { get; set; }
            public string Gender { get; set; } = string.Empty;
            [Display(Name = "Base HP")] public int BaseHP { get; set; }
            [Display(Name = "Base ATK")] public int BaseATK { get; set; }
            [Display(Name = "Base DEF")] public int BaseDEF { get; set; }
            [Display(Name = "Base SpATK")] public int BaseSPATK { get; set; }
            [Display(Name = "Base SpDEF")] public int BaseSPDEF { get; set; }
            [Display(Name = "Exp Yield")] public int ExpYield { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => EntityID);
                yield return FormField(() => DexNumber);
                yield return new SingleSelectDropDownFormFieldDefinition(() => Gender, Enum.GetNames<MonsterMDEntry.PokemonGender>());
                yield return FormField(() => BaseHP);
                yield return FormField(() => BaseATK);
                yield return FormField(() => BaseDEF);
                yield return FormField(() => BaseSPATK);
                yield return FormField(() => BaseSPDEF);
                yield return FormField(() => ExpYield);
            }
        }
    }
}
