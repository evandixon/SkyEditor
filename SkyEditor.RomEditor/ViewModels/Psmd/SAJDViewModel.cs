using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class SAJDViewModel : ViewModel
    {
        public SAJDViewModel(SAJD model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Entries = model.Entries.Select(e => new EntryViewModel
            {
                Symbol = e.Symbol ?? string.Empty,
                FileName = e.FileName ?? string.Empty,
                String3 = e.String3 ?? string.Empty,
                String4 = e.String4 ?? string.Empty
            }).ToList();
        }

        private readonly SAJD model;
        public List<EntryViewModel> Entries { get; set; }

        public SAJD ToModel()
        {
            model.Entries = Entries.Select(e => new SAJD.Entry
            {
                Symbol = string.IsNullOrEmpty(e.Symbol) ? null : e.Symbol,
                FileName = string.IsNullOrEmpty(e.FileName) ? null : e.FileName,
                String3 = string.IsNullOrEmpty(e.String3) ? null : e.String3,
                String4 = string.IsNullOrEmpty(e.String4) ? null : e.String4
            }).ToList();
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            public string Symbol { get; set; } = string.Empty;
            [Display(Name = "File Name")] public string FileName { get; set; } = string.Empty;
            public string String3 { get; set; } = string.Empty;
            public string String4 { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Symbol);
                yield return FormField(() => FileName);
                yield return FormField(() => String3);
                yield return FormField(() => String4);
            }
        }
    }
}
