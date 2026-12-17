using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class ActDataInfoViewModel : ViewModel
    {
        public ActDataInfoViewModel(ActDataInfo model)
        {
            Entries = model.Entries.Select((e, idx) => new EntryViewModel
            {
                Index = idx,
                TypeID = e.TypeID,
                BaseDamage = e.BaseDamage,
                MaxDamage = e.MaxDamage,
                BasePP = e.BasePP,
                MaxPP = e.MaxPP,
                BaseAccuracy = e.BaseAccuracy,
                MaxAccuracy = e.MaxAccuracy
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
            [Display(Name = "Type ID")] public int TypeID { get; set; }
            [Display(Name = "Base Damage")] public int BaseDamage { get; set; }
            [Display(Name = "Max Damage")] public int MaxDamage { get; set; }
            [Display(Name = "Base PP")] public int BasePP { get; set; }
            [Display(Name = "Max PP")] public int MaxPP { get; set; }
            [Display(Name = "Base Accuracy")] public int BaseAccuracy { get; set; }
            [Display(Name = "Max Accuracy")] public int MaxAccuracy { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => TypeID);
                yield return FormField(() => BaseDamage);
                yield return FormField(() => MaxDamage);
                yield return FormField(() => BasePP);
                yield return FormField(() => MaxPP);
                yield return FormField(() => BaseAccuracy);
                yield return FormField(() => MaxAccuracy);
            }
        }
    }
}
