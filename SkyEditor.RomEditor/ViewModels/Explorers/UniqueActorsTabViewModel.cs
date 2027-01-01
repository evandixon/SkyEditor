using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class UniqueActorsTabViewModel : SectionViewModel
    {
        public sealed class ActorListItem
        {
            public int ActorIndex { get; init; }
            public string DisplayName { get; init; } = string.Empty;
            public string LocalizationKey { get; init; } = string.Empty;
            public string FallbackName { get; init; } = string.Empty;
        }

        private readonly TblTalk _tblTalk;
        private readonly IReadOnlyDictionary<string, LanguageString> _languages;
        private UniqueActorViewModel? _selectedActor;

        public UniqueActorsTabViewModel(TblTalk tblTalk, IReadOnlyDictionary<string, LanguageString> languages)
        {
            _tblTalk = tblTalk ?? throw new ArgumentNullException(nameof(tblTalk));
            _languages = languages ?? throw new ArgumentNullException(nameof(languages));
        }

        public override string? HeaderName => "Unique Actors";
        public override bool HideFieldNames => true;
        public UniqueActorsTabViewModel Self => this;

        public List<ActorListItem> Actors { get; private set; } = [];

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
            var actors = new List<ActorListItem>(TblTalk.SpecialPersonalitiesCount);
            for (int i = 0; i < TblTalk.SpecialPersonalitiesCount; i++)
            {
                bool isDefined = Enum.IsDefined(typeof(UniqueActors), i);
                string actorName = isDefined ? ((UniqueActors)i).ToString() : $"Actor {i}";
                string localizationKey = isDefined ? $"uniqueactors_{actorName.ToLowerInvariant()}" : string.Empty;
                actors.Add(new ActorListItem
                {
                    ActorIndex = i,
                    DisplayName = $"{i:00}: {actorName}",
                    LocalizationKey = localizationKey,
                    FallbackName = actorName
                });
            }
            Actors = actors;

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
            yield return new CustomFormFieldDefinition(() => Self, nameof(UniqueActorsTabViewModel));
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
