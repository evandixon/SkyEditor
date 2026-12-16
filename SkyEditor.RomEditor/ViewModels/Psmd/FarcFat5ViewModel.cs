using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Constants;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class FarcFat5ViewModel : ViewModel
    {
        public FarcFat5ViewModel(FarcFat5 model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Sir0Fat5Type = model.Sir0Fat5Type;
            Entries = model.Entries.Select(e => new EntryViewModel
            {
                Index = e.Index,
                Filename = e.Filename ?? string.Empty,
                FilenameHashHex = e.FilenameHash.ToString("X8"),
                DataOffset = e.DataOffset,
                DataLength = e.DataLength
            }).ToList();
        }

        private readonly FarcFat5 model;

        [Display(Name = "FAT Type")] public int Sir0Fat5Type { get; set; }
        public List<EntryViewModel> Entries { get; set; }

        public FarcFat5 ToModel()
        {
            model.Sir0Fat5Type = Sir0Fat5Type;
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new FormFieldDefinition(FormFieldType.Integer, () => Sir0Fat5Type);
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            public int Index { get; set; }
            public string Filename { get; set; } = string.Empty;
            [Display(Name = "Filename Hash")] public string FilenameHashHex { get; set; } = string.Empty;
            [Display(Name = "Data Offset")] public int DataOffset { get; set; }
            [Display(Name = "Data Length")] public int DataLength { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => Filename);
                yield return FormField(() => FilenameHashHex);
                yield return FormField(() => DataOffset);
                yield return FormField(() => DataLength);
            }
        }
    }
}
