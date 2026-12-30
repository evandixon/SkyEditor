using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class PersonalityGroupsTabViewModel : SectionViewModel
    {
        private readonly TblTalk _tblTalk;
        private readonly IReadOnlyDictionary<string, LanguageString> _languages;
        private int _selectedGroup;
        private string _selectedTalkType = nameof(TblTalk.TalkType.Healthy);
        private string _selectedLanguage = "English";

        public PersonalityGroupsTabViewModel(TblTalk tblTalk, IReadOnlyDictionary<string, LanguageString> languages)
        {
            _tblTalk = tblTalk ?? throw new ArgumentNullException(nameof(tblTalk));
            _languages = languages ?? throw new ArgumentNullException(nameof(languages));
        }

        public override string? HeaderName => "Personality Groups";

        public int GroupCount => _tblTalk.Groups.Count;

        [Display(Name = "Group")]
        public int SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                int clamped = GroupCount > 0 ? Math.Clamp(value, 0, GroupCount - 1) : 0;
                if (_selectedGroup != clamped)
                {
                    CommitToModel();
                    _selectedGroup = clamped;
                    ReloadRows();
                    RaisePropertyChanged(nameof(SelectedGroup));
                }
            }
        }

        [Display(Name = "Type")]
        public string SelectedTalkType
        {
            get => _selectedTalkType;
            set
            {
                if (_selectedTalkType != value)
                {
                    CommitToModel();
                    _selectedTalkType = value;
                    ReloadRows();
                    RaisePropertyChanged(nameof(SelectedTalkType));
                }
            }
        }

        [Display(Name = "Language")]
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (_selectedLanguage != value)
                {
                    CommitToModel();
                    _selectedLanguage = value;
                    ReloadRows();
                    RaisePropertyChanged(nameof(SelectedLanguage));
                }
            }
        }

        public List<DialogueRowViewModel> Entries { get; } = [];

        public void Initialize()
        {
            if (_languages.Count > 0 && !_languages.ContainsKey(_selectedLanguage))
            {
                _selectedLanguage = _languages.Keys.First();
            }
            ReloadRows();
        }

        private LanguageStringBlock GetStringBlock(TblTalk.TalkType talkType) => talkType switch
        {
            TblTalk.TalkType.Healthy => LanguageStringBlock.DialogueHealthy,
            TblTalk.TalkType.HalfLife => LanguageStringBlock.DialogueHalfLife,
            TblTalk.TalkType.Pinch => LanguageStringBlock.DialoguePinch,
            TblTalk.TalkType.LevelUp => LanguageStringBlock.DialogueLevelUp,
            TblTalk.TalkType.Wait => LanguageStringBlock.DialogueWait,
            TblTalk.TalkType.GroundWait => LanguageStringBlock.DialogueGroundWait,
            _ => LanguageStringBlock.DialogueHealthy
        };

        public void ReloadRows()
        {
            Entries.Clear();
            if (_selectedGroup < 0 || _selectedGroup >= _tblTalk.Groups.Count)
            {
                return;
            }

            if (!Enum.TryParse<TblTalk.TalkType>(_selectedTalkType, out var talkType))
            {
                talkType = TblTalk.TalkType.Healthy;
            }

            _languages.TryGetValue(_selectedLanguage, out var lang);
            var block = GetStringBlock(talkType);

            foreach (ushort id in _tblTalk.Groups[_selectedGroup][talkType])
            {
                string text = lang?.GetString(block, id) ?? string.Empty;

                Entries.Add(new DialogueRowViewModel
                {
                    StringId = id,
                    Text = text
                });
            }
            RaisePropertyChanged(nameof(Entries));
        }

        public void CommitToModel()
        {
            if (_selectedGroup < 0 || _selectedGroup >= _tblTalk.Groups.Count)
            {
                return;
            }

            if (!Enum.TryParse<TblTalk.TalkType>(_selectedTalkType, out var talkType))
            {
                return;
            }

            var list = _tblTalk.Groups[_selectedGroup][talkType];
            var nextIds = Entries.Select(row => (ushort)Math.Clamp(row.StringId, 0, ushort.MaxValue)).ToList();
            if (!list.SequenceEqual(nextIds))
            {
                _tblTalk.Groups[_selectedGroup][talkType] = nextIds;
            }

            _languages.TryGetValue(_selectedLanguage, out var lang);
            var block = GetStringBlock(talkType);

            foreach (var row in Entries)
            {
                ushort id = (ushort)Math.Clamp(row.StringId, 0, ushort.MaxValue);
                lang?.SetString(block, id, row.Text);
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => SelectedGroup);
            yield return new SingleSelectDropDownFormFieldDefinition(() => SelectedTalkType, Enum.GetNames<TblTalk.TalkType>());
            yield return new SingleSelectDropDownFormFieldDefinition(() => SelectedLanguage, _languages.Keys.ToList());
            yield return Table(() => Entries, TableEditMode.IndividualInline);
        }

        public class DialogueRowViewModel : ViewModel
        {
            [Display(Name = "ID")]
            public int StringId { get; set; }

            public string Text { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => StringId);
                yield return FormField(() => Text);
            }
        }
    }
}
