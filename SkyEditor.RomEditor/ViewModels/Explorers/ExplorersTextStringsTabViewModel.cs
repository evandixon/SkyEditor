using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class ExplorersTextStringsTabViewModel : SectionViewModel
    {
        public ExplorersTextStringsTabViewModel(IReadOnlyDictionary<string, LanguageString> languages)
        {
            foreach (var (langKey, langStr) in languages)
            {
                Tabs.Add(new LanguageStringViewModel(langStr, langKey));
            }
        }

        public override string? HeaderName => "Text Strings";
        public override bool HideFieldNames => true;

        public List<ViewModel> Tabs { get; } = [];

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Top
            };
        }
    }
}
