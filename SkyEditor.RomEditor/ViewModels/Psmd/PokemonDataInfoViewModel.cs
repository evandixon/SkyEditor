using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Constants;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PokemonDataInfoViewModel : ViewModel
    {
        public PokemonDataInfoViewModel(PokemonDataInfo model)
        {
            Entries = model.Entries.Select(e => new EntryViewModel
            {
                Id = e.Id.ToString(),
                PokedexNumber = e.PokedexNumber,
                BaseHP = e.BaseHitPoints,
                BaseAttack = e.BaseAttack,
                BaseDefense = e.BaseDefense,
                BaseSpecialAttack = e.BaseSpecialAttack,
                BaseSpecialDefense = e.BaseSpecialDefense,
                BaseSpeed = e.BaseSpeed
            }).ToList();
        }

        public List<EntryViewModel> Entries { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            public string Id { get; set; } = string.Empty;
            [Display(Name = "Pokedex #")] public int PokedexNumber { get; set; }
            [Display(Name = "Base HP")] public int BaseHP { get; set; }
            [Display(Name = "Base Atk")] public int BaseAttack { get; set; }
            [Display(Name = "Base Def")] public int BaseDefense { get; set; }
            [Display(Name = "Base SpAtk")] public int BaseSpecialAttack { get; set; }
            [Display(Name = "Base SpDef")] public int BaseSpecialDefense { get; set; }
            [Display(Name = "Base Speed")] public int BaseSpeed { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new SingleSelectDropDownFormFieldDefinition(() => Id, Enum.GetNames<CreatureIndex>());
                yield return FormField(() => PokedexNumber);
                yield return FormField(() => BaseHP);
                yield return FormField(() => BaseAttack);
                yield return FormField(() => BaseDefense);
                yield return FormField(() => BaseSpecialAttack);
                yield return FormField(() => BaseSpecialDefense);
                yield return FormField(() => BaseSpeed);
            }
        }
    }
}
