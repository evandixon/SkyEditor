using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Constants;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class DungeonDataInfoViewModel : ViewModel
    {
        public DungeonDataInfoViewModel(DungeonDataInfo model)
        {
            Entries = model.Entries.Select((e, idx) => new EntryViewModel { Index = idx, DungeonID = e.DungeonID }).ToList();
        }

        public List<EntryViewModel> Entries { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            public int Index { get; set; }
            [Display(Name = "Dungeon ID")] public int DungeonID { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => DungeonID);
            }
        }
    }
}
