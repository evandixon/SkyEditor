using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.MainPage;
using System.ComponentModel;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class ExplorersSkyPokemonViewModel : SectionViewModel, IDisposable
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

        private readonly List<INotifyPropertyChanged> _trackedFormObjects = [];
        private bool _isInitializing;
        private bool _disposed;

        private void TrackChanges(IEnumerable<object?> targets)
        {
            foreach (var target in targets)
            {
                if (target is INotifyPropertyChanged npc)
                {
                    npc.PropertyChanged += OnSubViewModelPropertyChanged;
                }
            }
        }

        private void UntrackChanges(IEnumerable<object?> targets)
        {
            foreach (var target in targets)
            {
                if (target is INotifyPropertyChanged npc)
                {
                    npc.PropertyChanged -= OnSubViewModelPropertyChanged;
                }
            }
        }

        private void OnSubViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            if (e.PropertyName is nameof(MainPage.PersonalityGroups.SelectedGroup)
                or nameof(MainPage.PersonalityGroups.SelectedTalkType)
                or nameof(MainPage.PersonalityGroups.SelectedLanguage)
                or nameof(MainPage.PersonalityGroups.Entries)
                or nameof(MainPage.PokemonData.LastExportedXml)
                or nameof(MainPage.SpriteChecker.Report))
            {
                return;
            }

            Rom.MarkPokemonDataEdited();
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

        public bool IsRootSelected => SelectedMdIndex == null;

        public async Task EnsureLoadedAsync()
        {
            if (Rom.IsPokemonDataLoaded)
            {
                if (Forms.Count == 0)
                {
                    RebuildTree();
                }
                return;
            }

            await Rom.EnsurePokemonDataLoadedAsync().ConfigureAwait(false);
            _isInitializing = true;
            try
            {
                MainPage.InitializeFromRom();
                RebuildTree();
            }
            finally
            {
                _isInitializing = false;
            }
        }

        public void SelectRoot()
        {
            CommitPendingEdits();
            SelectedMdIndex = null;
            SelectedForm = null;
            RaisePropertyChanged(nameof(IsRootSelected));
        }

        public void SelectForm(int mdIndex)
        {
            if (Rom.MonsterMd == null || mdIndex < 0 || mdIndex >= Rom.MonsterMd.Entries.Count)
            {
                return;
            }

            CommitPendingEdits();
            UntrackChanges(_trackedFormObjects);
            _trackedFormObjects.Clear();

            SelectedMdIndex = mdIndex;
            SelectedForm = new PokemonFormViewModel(this, mdIndex);
            var formTargets = new List<object>
            {
                SelectedForm,
                SelectedForm.General,
                SelectedForm.Sprites,
                SelectedForm.Evolution,
                SelectedForm.ExclusiveItems,
                SelectedForm.Other,
                SelectedForm.Stats,
                SelectedForm.Moves.LevelUpMoves,
                SelectedForm.Moves.HmTmMoves,
                SelectedForm.Moves.EggMoves
            };
            formTargets.AddRange(SelectedForm.General.Names);
            foreach (var t in formTargets)
            {
                if (t is INotifyPropertyChanged npc)
                {
                    npc.PropertyChanged += OnSubViewModelPropertyChanged;
                    _trackedFormObjects.Add(npc);
                }
            }
            RaisePropertyChanged(nameof(IsRootSelected));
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
            var namesRange = lang?.GetStringBlockRange(LanguageString.StringBlock.PokemonNames, Rom.RomRegion);

            string GetPokemonName(int idx)
            {
                if (lang != null && namesRange != null && idx >= 0)
                {
                    int strIdx = namesRange.Value.Begin + idx;
                    if (strIdx >= 0 && strIdx < lang.Items.Count)
                    {
                        return lang.Items[strIdx];
                    }
                }
                return $"Pokemon {idx}";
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

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            UntrackChanges(MainPage.Tabs);
            UntrackChanges(_trackedFormObjects);
            _trackedFormObjects.Clear();
            GC.SuppressFinalize(this);
        }
    }
}
