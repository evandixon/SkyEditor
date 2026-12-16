using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Constants;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class WazaDataInfoViewModel : ViewModel
    {
        public WazaDataInfoViewModel(WazaDataInfo model)
        {
            Entries = model.Entries.Select((e, idx) => new EntryViewModel
            {
                Index = idx,
                ActDataInfoIndex = e.ActDataInfoIndex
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
            [Display(Name = "ActDataInfo Index")] public int ActDataInfoIndex { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => ActDataInfoIndex);
            }
        }
    }
}
