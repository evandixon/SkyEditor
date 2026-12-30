using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class SpecialPersonalitiesTabViewModel : SectionViewModel
    {
        public sealed class ActorListItem
        {
            public int ActorIndex { get; init; }
            public string DisplayName { get; init; } = string.Empty;
        }

        private readonly TblTalk _tblTalk;
        private readonly IReadOnlyDictionary<string, LanguageString> _languages;
        private UniqueActorViewModel? _selectedActor;

        public SpecialPersonalitiesTabViewModel(TblTalk tblTalk, IReadOnlyDictionary<string, LanguageString> languages)
        {
            _tblTalk = tblTalk ?? throw new ArgumentNullException(nameof(tblTalk));
            _languages = languages ?? throw new ArgumentNullException(nameof(languages));
        }

        public override string? HeaderName => "Unique Actors";
        public override bool HideFieldNames => true;
        public SpecialPersonalitiesTabViewModel Self => this;

        public List<ActorListItem> Actors { get; } = [];

        public UniqueActorViewModel? SelectedActor
        {
            get => _selectedActor;
            private set
            {
                if (_selectedActor != value)
                {
                    _selectedActor = value;
                    RaisePropertyChanged(nameof(SelectedActor));
                }
            }
        }

        public int? SelectedActorIndex { get; private set; }

        public void Initialize()
        {
            Actors.Clear();
            for (int i = 0; i < TblTalk.SpecialPersonalitiesCount; i++)
            {
                string actorName = i < MonsterConstants.UniqueActors.Count ? MonsterConstants.UniqueActors[i] : $"Actor {i}";
                Actors.Add(new ActorListItem
                {
                    ActorIndex = i,
                    DisplayName = $"{i:00}: {actorName}"
                });
            }

            if (SelectedActorIndex is int selectedIndex && selectedIndex >= 0 && selectedIndex < TblTalk.SpecialPersonalitiesCount)
            {
                SelectedActor = new UniqueActorViewModel(selectedIndex, _tblTalk, _languages);
            }
            else
            {
                SelectedActor = null;
            }

            RaisePropertyChanged(nameof(Actors));
        }

        public void SelectActor(int actorIndex)
        {
            if (actorIndex < 0 || actorIndex >= TblTalk.SpecialPersonalitiesCount)
            {
                return;
            }

            CommitToModel();

            SelectedActorIndex = actorIndex;
            SelectedActor = new UniqueActorViewModel(actorIndex, _tblTalk, _languages);
            RaisePropertyChanged(nameof(SelectedActorIndex));
        }

        public void CommitToModel()
        {
            SelectedActor?.CommitToModel();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(SpecialPersonalitiesTabViewModel));
        }

        public class UniqueActorViewModel : ViewModel
        {
            public UniqueActorViewModel(
                int actorIndex,
                TblTalk tblTalk,
                IReadOnlyDictionary<string, LanguageString> languages)
            {
                Personality = new PokemonFormPersonalityViewModel(
                    tblTalk,
                    languages,
                    () => actorIndex >= 0 && actorIndex < tblTalk.SpecialPersonalities.Length ? tblTalk.SpecialPersonalities[actorIndex] : 0,
                    v =>
                    {
                        if (actorIndex >= 0 && actorIndex < tblTalk.SpecialPersonalities.Length)
                        {
                            tblTalk.SpecialPersonalities[actorIndex] = v;
                        }
                    });
                Tabs = [Personality];
            }

            public override bool HideFieldNames => true;

            public PokemonFormPersonalityViewModel Personality { get; }

            public List<ViewModel> Tabs { get; }

            public void CommitToModel()
            {
                Personality.CommitToModel();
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
}
