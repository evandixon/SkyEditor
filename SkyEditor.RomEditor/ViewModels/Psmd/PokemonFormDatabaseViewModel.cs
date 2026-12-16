using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PokemonFormDatabaseViewModel : ViewModel
    {
        public PokemonFormDatabaseViewModel(PokemonFormDatabase model)
        {
            Entries = model.Entries.Select((e, idx) => new EntryViewModel
            {
                Index = idx,
                FormIds = string.Join(", ", e.PokemonGraphicsDatabaseEntryIds)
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
            [Display(Name = "Graphics DB IDs")] public string FormIds { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => FormIds);
            }
        }
    }
}
