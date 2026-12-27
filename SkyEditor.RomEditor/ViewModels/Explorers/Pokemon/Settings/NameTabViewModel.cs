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
                Entries.Add(new LanguageNameRow(languageOptions)
                {
                    Language = langKey,
                    Name = langStr.GetString(LanguageStringBlock.PokemonNames, idx) ?? string.Empty,
                    Category = langStr.GetString(LanguageStringBlock.PokemonCategories, idx) ?? string.Empty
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

                if (langStr.SetString(LanguageStringBlock.PokemonNames, idx, row.Name))
                {
                    rom.DirtyLanguages.Add(row.Language);
                    rom.DirtyNameLanguages.Add(row.Language);
                }

                if (langStr.SetString(LanguageStringBlock.PokemonCategories, idx, row.Category))
                {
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
