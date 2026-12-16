using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class ActXlWazaViewModel : ViewModel
    {
        public ActXlWazaViewModel(ActXlWaza model)
        {
            Entries = model.Entries.Select((e, idx) => new EntryViewModel
            {
                Index = idx,
                MoveActionIndex = e.MoveActionIndex,
                MoveActionIndexTarget = e.MoveActionIndexTarget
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
            [Display(Name = "Move Action Index")] public int MoveActionIndex { get; set; }
            [Display(Name = "Target Move Action Index")] public int MoveActionIndexTarget { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => MoveActionIndex);
                yield return FormField(() => MoveActionIndexTarget);
            }
        }
    }
}
