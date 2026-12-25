using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.MainPage
{
    public class PersonalityGroupsTabViewModel : SectionViewModel
    {
        private readonly PokemonMainPageViewModel _main;
        private int _selectedGroup;
        private string _selectedTalkType = nameof(TblTalk.TalkType.Healthy);
        private string _selectedLanguage = "English";

        public PersonalityGroupsTabViewModel(PokemonMainPageViewModel main)
        {
            _main = main;
        }

        public override string? HeaderName => "Personality Groups";

        public int GroupCount => _main.Parent.Rom.TblTalk?.Groups.Count ?? 0;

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
            var rom = _main.Parent.Rom;
            if (rom.Languages.Count > 0 && !rom.Languages.ContainsKey(_selectedLanguage))
            {
                _selectedLanguage = rom.Languages.Keys.First();
            }
            ReloadRows();
        }

        private LanguageString.StringBlock GetStringBlock(TblTalk.TalkType talkType) => talkType switch
        {
            TblTalk.TalkType.Healthy => LanguageString.StringBlock.DialogueHealthy,
            TblTalk.TalkType.HalfLife => LanguageString.StringBlock.DialogueHalfLife,
            TblTalk.TalkType.Pinch => LanguageString.StringBlock.DialoguePinch,
            TblTalk.TalkType.LevelUp => LanguageString.StringBlock.DialogueLevelUp,
            TblTalk.TalkType.Wait => LanguageString.StringBlock.DialogueWait,
            TblTalk.TalkType.GroundWait => LanguageString.StringBlock.DialogueGroundWait,
            _ => LanguageString.StringBlock.DialogueHealthy
        };

        public void ReloadRows()
        {
            Entries.Clear();
            var rom = _main.Parent.Rom;
            var tbl = rom.TblTalk;
            if (tbl == null || _selectedGroup < 0 || _selectedGroup >= tbl.Groups.Count)
            {
                return;
            }

            if (!Enum.TryParse<TblTalk.TalkType>(_selectedTalkType, out var talkType))
            {
                talkType = TblTalk.TalkType.Healthy;
            }

            rom.Languages.TryGetValue(_selectedLanguage, out var lang);
            var range = lang?.GetStringBlockRange(GetStringBlock(talkType), rom.RomRegion);

            foreach (ushort id in tbl.Groups[_selectedGroup][talkType])
            {
                string text = string.Empty;
                if (lang != null && range != null)
                {
                    int strIdx = range.Value.Begin + id;
                    if (strIdx >= 0 && strIdx < lang.Items.Count)
                    {
                        text = lang.Items[strIdx];
                    }
                }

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
            var rom = _main.Parent.Rom;
            var tbl = rom.TblTalk;
            if (tbl == null || _selectedGroup < 0 || _selectedGroup >= tbl.Groups.Count)
            {
                return;
            }

            if (!Enum.TryParse<TblTalk.TalkType>(_selectedTalkType, out var talkType))
            {
                return;
            }

            var list = tbl.Groups[_selectedGroup][talkType];
            var nextIds = Entries.Select(row => (ushort)Math.Clamp(row.StringId, 0, ushort.MaxValue)).ToList();
            if (!list.SequenceEqual(nextIds))
            {
                tbl.Groups[_selectedGroup][talkType] = nextIds;
                rom.IsTblTalkDirty = true;
            }

            rom.Languages.TryGetValue(_selectedLanguage, out var lang);
            var range = lang?.GetStringBlockRange(GetStringBlock(talkType), rom.RomRegion);

            foreach (var row in Entries)
            {
                ushort id = (ushort)Math.Clamp(row.StringId, 0, ushort.MaxValue);

                if (lang != null && range != null)
                {
                    int strIdx = range.Value.Begin + id;
                    if (strIdx >= 0 && strIdx < lang.Items.Count && !string.Equals(lang.Items[strIdx], row.Text, StringComparison.Ordinal))
                    {
                        lang.Items[strIdx] = row.Text;
                        rom.DirtyLanguages.Add(_selectedLanguage);
                    }
                }
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => SelectedGroup);
            yield return new SingleSelectDropDownFormFieldDefinition(() => SelectedTalkType, Enum.GetNames<TblTalk.TalkType>());
            yield return new SingleSelectDropDownFormFieldDefinition(() => SelectedLanguage, _main.Parent.Rom.Languages.Keys.ToList());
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
