using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Constants;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class ExperienceViewModel : ViewModel
    {
        public ExperienceViewModel(Experience model)
        {
            Entries = model.Entries
                .SelectMany(kvp => kvp.Value.Select((e, levelIdx) => new EntryViewModel
                {
                    TableIndex = kvp.Key,
                    Level = levelIdx + 1,
                    Exp = e.Exp,
                    AddedHP = e.AddedHP,
                    AddedAttack = e.AddedAttack,
                    AddedDefense = e.AddedDefense,
                    AddedSpAttack = e.AddedSpAttack,
                    AddedSpDefense = e.AddedSpDefense,
                    AddedSpeed = e.AddedSpeed
                }))
                .ToList();
        }

        public List<EntryViewModel> Entries { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            [Display(Name = "Table")] public int TableIndex { get; set; }
            public int Level { get; set; }
            public decimal Exp { get; set; }
            [Display(Name = "+HP")] public int AddedHP { get; set; }
            [Display(Name = "+Atk")] public int AddedAttack { get; set; }
            [Display(Name = "+Def")] public int AddedDefense { get; set; }
            [Display(Name = "+SpAtk")] public int AddedSpAttack { get; set; }
            [Display(Name = "+SpDef")] public int AddedSpDefense { get; set; }
            [Display(Name = "+Speed")] public int AddedSpeed { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => TableIndex);
                yield return FormField(() => Level);
                yield return FormField(() => Exp, decimalPlaces: 0);
                yield return FormField(() => AddedHP);
                yield return FormField(() => AddedAttack);
                yield return FormField(() => AddedDefense);
                yield return FormField(() => AddedSpAttack);
                yield return FormField(() => AddedSpDefense);
                yield return FormField(() => AddedSpeed);
            }
        }
    }
}
