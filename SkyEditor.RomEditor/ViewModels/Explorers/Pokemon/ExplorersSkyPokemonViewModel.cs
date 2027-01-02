using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using SkyEditor.RomEditor.Models.Explorers.Font;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.Models.Explorers.Overlay;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class ExplorersSkyPokemonViewModel : SectionViewModel
    {
        public sealed class FormListItem
        {
            public int MdIndex { get; init; }
            public string DisplayName { get; init; } = string.Empty;
        }

        private readonly ExplorersArm9 _arm9;
        private readonly ExplorersOverlay11 _overlay11;
        private readonly MonsterMDFile _monsterMd;
        private readonly MLevel _mLevel;
        private readonly WazaP _wazaP;
        private readonly MdEvo? _mdEvo;
        private readonly TblTalk _tblTalk;
        private readonly Kao _kao;
        private readonly Dictionary<string, LanguageString> _languages;

        public ExplorersSkyPokemonViewModel(
            ExplorersArm9 arm9,
            ExplorersOverlay11 overlay11,
            MonsterMDFile monsterMd,
            MLevel mLevel,
            WazaP wazaP,
            MdEvo? mdEvo,
            TblTalk tblTalk,
            Kao kao,
            Dictionary<string, LanguageString> languages)
        {
            _arm9 = arm9 ?? throw new ArgumentNullException(nameof(arm9));
            _overlay11 = overlay11 ?? throw new ArgumentNullException(nameof(overlay11));
            _monsterMd = monsterMd ?? throw new ArgumentNullException(nameof(monsterMd));
            _mLevel = mLevel ?? throw new ArgumentNullException(nameof(mLevel));
            _wazaP = wazaP ?? throw new ArgumentNullException(nameof(wazaP));
            _mdEvo = mdEvo;
            _tblTalk = tblTalk ?? throw new ArgumentNullException(nameof(tblTalk));
            _kao = kao ?? throw new ArgumentNullException(nameof(kao));
            _languages = languages ?? throw new ArgumentNullException(nameof(languages));

            RebuildTree();
        }

        private LanguageString? PrimaryLanguage =>
            _languages.TryGetValue("English", out var en) ? en : _languages.Values.FirstOrDefault();

        public override string? HeaderName => "Pokemon";
        public override bool HideFieldNames => true;
        public ExplorersSkyPokemonViewModel Self => this;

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

        public void SelectForm(int mdIndex)
        {
            if (mdIndex < 0 || mdIndex >= _monsterMd.Entries.Count)
            {
                return;
            }

            CommitPendingEdits();

            SelectedMdIndex = mdIndex;
            SelectedForm = new PokemonFormViewModel(
                mdIndex,
                _arm9,
                _overlay11,
                _monsterMd,
                _mLevel,
                _wazaP,
                _mdEvo,
                _tblTalk,
                _kao,
                _languages,
                PrimaryLanguage);
        }

        public void CommitPendingEdits()
        {
            SelectedForm?.CommitToModel();
        }

        public void RebuildTree()
        {
            Forms.Clear();
            int numEntities = MonsterConstants.DefaultNumEntities;
            bool expand = _arm9.HasExpandPokeList;
            var lang = PrimaryLanguage;

            string GetPokemonName(int idx)
            {
                return lang?.GetString(LanguageStringBlock.PokemonNames, idx) ?? $"Pokemon {idx}";
            }

            for (int mdIndex = 0; mdIndex < _monsterMd.Entries.Count; mdIndex++)
            {
                var entry = _monsterMd.Entries[mdIndex];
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
