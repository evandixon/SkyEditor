using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class LanguageStringViewModel : SectionViewModel
    {
        private readonly LanguageString model;
        private readonly string? headerName;
        private readonly Action<int>? onEntryChanged;

        public LanguageStringViewModel(LanguageString model, string? headerName = null, Action<int>? onEntryChanged = null)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.headerName = headerName;
            this.onEntryChanged = onEntryChanged;
            Items = model.Items.Select((s, idx) => new StringEntryViewModel { Index = idx, Value = s }).ToList();
        }

        public override string? HeaderName => headerName;
        public override bool HideFieldNames => true;
        public LanguageStringViewModel Self => this;

        public List<StringEntryViewModel> Items { get; set; }

        public void NotifyEntryChanged(StringEntryViewModel entry)
        {
            if (entry.Index >= 0 && entry.Index < model.Items.Count &&
                !string.Equals(model.Items[entry.Index], entry.Value, StringComparison.Ordinal))
            {
                model.Items[entry.Index] = entry.Value;
                onEntryChanged?.Invoke(entry.Index);
            }
        }

        public LanguageString ToModel()
        {
            model.Items = Items.Select(i => i.Value).ToList();
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(LanguageStringViewModel));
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
