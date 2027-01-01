using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Balance;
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
                BaseAttack = e.BaseAttack,
                BaseDefense = e.BaseDefense,
                BaseSpecialAttack = e.BaseSpecialAttack,
                BaseSpecialDefense = e.BaseSpecialDefense,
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
            [Display(Name = "Base Attack")] public int BaseAttack { get; set; }
            [Display(Name = "Base Defense")] public int BaseDefense { get; set; }
            [Display(Name = "Base Special Attack")] public int BaseSpecialAttack { get; set; }
            [Display(Name = "Base Special Defense")] public int BaseSpecialDefense { get; set; }
            [Display(Name = "Exp Yield")] public int ExpYield { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => EntityID);
                yield return FormField(() => DexNumber);
                yield return new SingleSelectDropDownFormFieldDefinition(() => Gender, Enum.GetNames<PokemonGender>());
                yield return FormField(() => BaseHP);
                yield return FormField(() => BaseAttack);
                yield return FormField(() => BaseDefense);
                yield return FormField(() => BaseSpecialAttack);
                yield return FormField(() => BaseSpecialDefense);
                yield return FormField(() => ExpYield);
            }
        }
    }
}
