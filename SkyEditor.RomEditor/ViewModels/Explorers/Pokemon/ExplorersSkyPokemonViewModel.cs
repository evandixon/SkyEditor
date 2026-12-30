using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class ExplorersSkyPokemonViewModel : SectionViewModel
    {
        public sealed class FormListItem
        {
            public int MdIndex { get; init; }
            public string DisplayName { get; init; } = string.Empty;
        }

        public ExplorersSkyPokemonViewModel(ExplorersSkyRomViewModel rom)
        {
            Rom = rom ?? throw new ArgumentNullException(nameof(rom));
            MainPage = new PokemonMainPageViewModel(this);
        }

        public ExplorersSkyRomViewModel Rom { get; }
        public override string? HeaderName => "Pokemon";
        public override bool HideFieldNames => true;
        public ExplorersSkyPokemonViewModel Self => this;

        public PokemonMainPageViewModel MainPage { get; }
        public List<FormListItem> Forms { get; } = [];

        private PokemonFormViewModel? _selectedForm;
        public PokemonFormViewModel? SelectedForm
        {
            get => _selectedForm;
            private set
            {
                if (_selectedForm != value)
                {
                    _selectedForm = value;
                    RaisePropertyChanged(nameof(SelectedForm));
                }
            }
        }

        public int? SelectedMdIndex { get; private set; }

        internal void Initialize()
        {
            MainPage.InitializeFromRom();
            RebuildTree();
        }

        public void SelectForm(int mdIndex)
        {
            if (Rom.MonsterMd == null || mdIndex < 0 || mdIndex >= Rom.MonsterMd.Entries.Count)
            {
                return;
            }

            CommitPendingEdits();

            SelectedMdIndex = mdIndex;
            SelectedForm = new PokemonFormViewModel(this, mdIndex);
        }

        public void CommitPendingEdits()
        {
            MainPage.CommitPendingEdits();
            SelectedForm?.CommitToModel();
        }

        public void RebuildTree()
        {
            Forms.Clear();
            var md = Rom.MonsterMd;
            if (md == null)
            {
                return;
            }

            int numEntities = MonsterConstants.DefaultNumEntities;
            bool expand = Rom.HasExpandPokeList;
            var lang = Rom.PrimaryLanguage;

            string GetPokemonName(int idx)
            {
                return lang?.GetString(LanguageStringBlock.PokemonNames, idx) ?? $"Pokemon {idx}";
            }

            for (int mdIndex = 0; mdIndex < md.Entries.Count; mdIndex++)
            {
                var entry = md.Entries[mdIndex];
                int nameIdx = expand ? mdIndex : (mdIndex % numEntities);
                Forms.Add(new FormListItem
                {
                    MdIndex = mdIndex,
                    DisplayName = $"{mdIndex:000}: {GetPokemonName(nameIdx)} ({entry.Gender})"
                });
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(ExplorersSkyPokemonViewModel));
        }
    }
}
