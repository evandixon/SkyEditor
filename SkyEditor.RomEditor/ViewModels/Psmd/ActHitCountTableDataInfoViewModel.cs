using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class ActHitCountTableDataInfoViewModel : ViewModel
    {
        public ActHitCountTableDataInfoViewModel(ActHitCountTableDataInfo model)
        {
            Entries = model.Entries.Select((e, idx) => new EntryViewModel
            {
                Index = idx,
                RepeatUntilMiss = e.RepeatUntilMiss,
                HitCountMinimum = e.HitCountMinimum,
                HitCountMaximum = e.HitCountMaximum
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
            [Display(Name = "Repeat Until Miss")] public bool RepeatUntilMiss { get; set; }
            [Display(Name = "Min Hits")] public int HitCountMinimum { get; set; }
            [Display(Name = "Max Hits")] public int HitCountMaximum { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => RepeatUntilMiss);
                yield return FormField(() => HitCountMinimum);
                yield return FormField(() => HitCountMaximum);
            }
        }
    }
}
