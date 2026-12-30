using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class PokemonFormPersonalityViewModel : SectionViewModel
    {
        private readonly TblTalk _tblTalk;
        private readonly IReadOnlyDictionary<string, LanguageString> _languages;
        private readonly Action<byte> _setTalkGroup;
        private int _talkGroup;
        private int _loadedGroup;

        public PokemonFormPersonalityViewModel(
            TblTalk tblTalk,
            IReadOnlyDictionary<string, LanguageString> languages,
            Func<int> getInitialTalkGroup,
            Action<byte> setTalkGroup)
        {
            _tblTalk = tblTalk ?? throw new ArgumentNullException(nameof(tblTalk));
            _languages = languages ?? throw new ArgumentNullException(nameof(languages));
            if (getInitialTalkGroup == null) throw new ArgumentNullException(nameof(getInitialTalkGroup));
            _setTalkGroup = setTalkGroup ?? throw new ArgumentNullException(nameof(setTalkGroup));

            foreach (var talkType in Enum.GetValues<TblTalk.TalkType>())
            {
                TalkTypes.Add(new TalkTypeTabViewModel(talkType, _languages));
            }

            _talkGroup = getInitialTalkGroup();
            ReloadGroup(_talkGroup);
        }

        public override string? HeaderName => "Personality";
        public override bool HideFieldNames => true;
        public PokemonFormPersonalityViewModel Self => this;

        public int TalkGroup
        {
            get => _talkGroup;
            set
            {
                int clamped = Math.Clamp(value, 0, byte.MaxValue);
                if (_talkGroup != clamped)
                {
                    CommitGroupToModel(_loadedGroup);
                    _talkGroup = clamped;
                    ReloadGroup(_talkGroup);
                    RaisePropertyChanged(nameof(TalkGroup));
                }
            }
        }

        public List<TalkTypeTabViewModel> TalkTypes { get; } = [];

        public void CommitToModel()
        {
            CommitGroupToModel(_talkGroup);
            _setTalkGroup((byte)Math.Clamp(_talkGroup, 0, byte.MaxValue));
        }

        private void ReloadGroup(int groupIndex)
        {
            _loadedGroup = groupIndex;
            var group = groupIndex >= 0 && groupIndex < _tblTalk.Groups.Count
                ? _tblTalk.Groups[groupIndex]
                : null;

            foreach (var tab in TalkTypes)
            {
                tab.Reload(group);
            }
        }

        private void CommitGroupToModel(int groupIndex)
        {
            if (groupIndex < 0 || groupIndex >= _tblTalk.Groups.Count)
            {
                return;
            }

            var group = _tblTalk.Groups[groupIndex];
            foreach (var tab in TalkTypes)
            {
                tab.CommitToModel(group);
            }
        }

        public static LanguageStringBlock GetStringBlock(TblTalk.TalkType talkType) => talkType switch
        {
            TblTalk.TalkType.Healthy => LanguageStringBlock.DialogueHealthy,
            TblTalk.TalkType.HalfLife => LanguageStringBlock.DialogueHalfLife,
            TblTalk.TalkType.Pinch => LanguageStringBlock.DialoguePinch,
            TblTalk.TalkType.LevelUp => LanguageStringBlock.DialogueLevelUp,
            TblTalk.TalkType.Wait => LanguageStringBlock.DialogueWait,
            TblTalk.TalkType.GroundWait => LanguageStringBlock.DialogueGroundWait,
            _ => LanguageStringBlock.DialogueHealthy
        };

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(PokemonFormPersonalityViewModel));
        }

        public class TalkTypeTabViewModel
        {
            private readonly TblTalk.TalkType _talkType;
            private List<ushort> _initialIds = [];

            public TalkTypeTabViewModel(TblTalk.TalkType talkType, IReadOnlyDictionary<string, LanguageString> languages)
            {
                _talkType = talkType;
                var block = GetStringBlock(talkType);
                foreach (var (langKey, langStr) in languages)
                {
                    Languages.Add(new LanguageTabViewModel(langKey, langStr, block));
                }
            }

            public string HeaderName => _talkType.ToString();
            public List<LanguageTabViewModel> Languages { get; } = [];

            public void Reload(TblTalk.PersonalityGroup? group)
            {
                IReadOnlyList<ushort> ids = group != null ? group[_talkType] : [];
                _initialIds = [.. ids];

                foreach (var langTab in Languages)
                {
                    langTab.Reload(ids);
                }
            }

            public void CommitToModel(TblTalk.PersonalityGroup group)
            {
                List<ushort>? updatedIds = null;
                foreach (var langTab in Languages)
                {
                    var nextIds = langTab.CommitStringsAndGetIds();
                    if (updatedIds == null && !nextIds.SequenceEqual(_initialIds))
                    {
                        updatedIds = nextIds;
                    }
                }

                if (updatedIds != null)
                {
                    group[_talkType] = updatedIds;
                    _initialIds = [.. updatedIds];
                }
            }
        }

        public class LanguageTabViewModel
        {
            private readonly LanguageString _language;
            private readonly LanguageStringBlock _block;

            public LanguageTabViewModel(string languageKey, LanguageString language, LanguageStringBlock block)
            {
                LanguageKey = languageKey;
                _language = language;
                _block = block;
            }

            public string LanguageKey { get; }
            public List<DialogueRowViewModel> Entries { get; } = [];

            public void Reload(IReadOnlyList<ushort> ids)
            {
                Entries.Clear();
                foreach (ushort id in ids)
                {
                    Entries.Add(new DialogueRowViewModel
                    {
                        StringId = id,
                        Text = _language.GetString(_block, id) ?? string.Empty
                    });
                }
            }

            public void AddEntry()
            {
                Entries.Add(new DialogueRowViewModel());
            }

            public void RemoveEntry(DialogueRowViewModel row)
            {
                Entries.Remove(row);
            }

            public List<ushort> CommitStringsAndGetIds()
            {
                var nextIds = new List<ushort>(Entries.Count);
                foreach (var row in Entries)
                {
                    ushort id = (ushort)Math.Clamp(row.StringId, 0, ushort.MaxValue);
                    nextIds.Add(id);
                    _language.SetString(_block, id, row.Text);
                }
                return nextIds;
            }
        }

        public class DialogueRowViewModel
        {
            public int StringId { get; set; }
            public string Text { get; set; } = string.Empty;
        }
    }
}
