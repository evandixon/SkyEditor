using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class DatabaseBinViewModel : ViewModel
    {
        public DatabaseBinViewModel(DatabaseBin model)
        {
            Strings = model.Strings.Select((s, idx) => new EntryViewModel { Index = idx, Value = s }).ToList();
        }

        public List<EntryViewModel> Strings { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Strings);
        }

        public class EntryViewModel : ViewModel
        {
            public int Index { get; set; }
            public string Value { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => Value);
            }
        }
    }
}
