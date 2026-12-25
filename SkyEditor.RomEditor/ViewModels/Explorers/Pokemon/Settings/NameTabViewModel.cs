using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Settings
{
    public class NameTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;

        public NameTabViewModel(PokemonFormViewModel form)
        {
            _form = form;
            int idx = form.BaseId;
            var languageOptions = form.Parent.Rom.Languages.Keys.ToList();
            foreach (var (langKey, langStr) in form.Parent.Rom.Languages)
            {
                var nameRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonNames, form.Parent.Rom.RomRegion);
                var catRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonCategories, form.Parent.Rom.RomRegion);
                Entries.Add(new LanguageNameRow(languageOptions)
                {
                    Language = langKey,
                    Name = nameRange.Begin + idx < langStr.Items.Count ? langStr.Items[nameRange.Begin + idx] : string.Empty,
                    Category = catRange.Begin + idx < langStr.Items.Count ? langStr.Items[catRange.Begin + idx] : string.Empty
                });
            }
        }

        public override string? HeaderName => "Name";
        public override bool HideFieldNames => true;
        public List<LanguageNameRow> Entries { get; } = [];

        public void CommitToModel()
        {
            var rom = _form.Parent.Rom;
            int idx = _form.BaseId;
            foreach (var row in Entries)
            {
                if (!rom.Languages.TryGetValue(row.Language, out var langStr))
                {
                    continue;
                }

                var nameRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonNames, rom.RomRegion);
                var catRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonCategories, rom.RomRegion);

                if (nameRange.Begin + idx < langStr.Items.Count && !string.Equals(langStr.Items[nameRange.Begin + idx], row.Name, StringComparison.Ordinal))
                {
                    langStr.Items[nameRange.Begin + idx] = row.Name;
                    rom.DirtyLanguages.Add(row.Language);
                    rom.DirtyNameLanguages.Add(row.Language);
                }

                if (catRange.Begin + idx < langStr.Items.Count && !string.Equals(langStr.Items[catRange.Begin + idx], row.Category, StringComparison.Ordinal))
                {
                    langStr.Items[catRange.Begin + idx] = row.Category;
                    rom.DirtyLanguages.Add(row.Language);
                }
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Entries, TableEditMode.FullInline);
        }

        public class LanguageNameRow : ViewModel
        {
            private readonly List<string> _languageOptions;

            public LanguageNameRow() : this([])
            {
            }

            public LanguageNameRow(List<string> languageOptions)
            {
                _languageOptions = languageOptions;
            }

            public string Language { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new SingleSelectDropDownFormFieldDefinition(() => Language, _languageOptions);
                yield return FormField(() => Name);
                yield return FormField(() => Category);
            }
        }
    }
}
