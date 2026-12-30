using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class ExplorersTextStringsTabViewModel : SectionViewModel
    {
        private readonly IReadOnlyDictionary<string, LanguageString> _languages;

        public ExplorersTextStringsTabViewModel(IReadOnlyDictionary<string, LanguageString> languages)
        {
            _languages = languages ?? throw new ArgumentNullException(nameof(languages));
            Initialize();
        }

        public override string? HeaderName => "Text Strings";
        public override bool HideFieldNames => true;

        public List<ViewModel> Tabs { get; } = [];

        public void Initialize()
        {
            Tabs.Clear();
            foreach (var (langKey, langStr) in _languages)
            {
                Tabs.Add(new LanguageStringViewModel(langStr, langKey));
            }
            RaisePropertyChanged(nameof(Tabs));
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
