using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.Models.Explorers.Message;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class LanguageStringViewModel : ViewModel
    {
        public LanguageStringViewModel(LanguageString model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Items = model.Items.Select((s, idx) => new StringEntryViewModel { Index = idx, Value = s }).ToList();
        }

        private readonly LanguageString model;
        public List<StringEntryViewModel> Items { get; set; }

        public LanguageString ToModel()
        {
            model.Items = Items.Select(i => i.Value).ToList();
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Items, TableEditMode.IndividualInline);
        }

        public class StringEntryViewModel : ViewModel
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
