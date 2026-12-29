using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class ExplorersTextStringsTabViewModel : SectionViewModel
    {
        private readonly ExplorersSkyRomViewModel _rom;

        public ExplorersTextStringsTabViewModel(ExplorersSkyRomViewModel rom)
        {
            _rom = rom ?? throw new ArgumentNullException(nameof(rom));
        }

        public override string? HeaderName => "Text Strings";
        public override bool HideFieldNames => true;

        public List<ViewModel> Tabs { get; } = [];

        public void Initialize()
        {
            Tabs.Clear();
            foreach (var (langKey, langStr) in _rom.Languages)
            {
                Tabs.Add(new LanguageStringViewModel(langStr, langKey, idx => OnEntryChanged(langKey, idx)));
            }
            RaisePropertyChanged(nameof(Tabs));
        }

        private void OnEntryChanged(string langKey, int index)
        {
            _rom.DirtyLanguages.Add(langKey);
            if (_rom.Languages.TryGetValue(langKey, out var langStr))
            {
                var namesRange = langStr.GetStringBlockRange(LanguageStringBlock.PokemonNames);
                if (index >= namesRange.Start && index < namesRange.Start + namesRange.Count)
                {
                    _rom.DirtyNameLanguages.Add(langKey);
                }
            }
            _rom.MarkPokemonDataEdited();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Top
            };
        }
    }
}
