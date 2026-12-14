using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class FlowDataViewModel : ViewModel
    {
        public FlowDataViewModel(FlowData model)
        {
            Data1 = model.Data1.Select((v, idx) => new EntryViewModel { Index = idx, HexValue = v.ToString("X") }).ToList();
            Data2 = model.Data2.Select((v, idx) => new EntryViewModel { Index = idx, HexValue = v.ToString("X") }).ToList();
        }

        public List<EntryViewModel> Data1 { get; }
        public List<EntryViewModel> Data2 { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Data1);
            yield return TableFieldDefinition.Create(() => Data2);
        }

        public class EntryViewModel : ViewModel
        {
            public int Index { get; set; }
            [Display(Name = "Value (Hex)")] public string HexValue { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => HexValue);
            }
        }
    }
}
