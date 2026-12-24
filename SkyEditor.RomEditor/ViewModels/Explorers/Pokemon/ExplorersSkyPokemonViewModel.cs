using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.MainPage;
using System.ComponentModel;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class ExplorersSkyPokemonViewModel : SectionViewModel, IDisposable
    {
        public sealed class SpeciesGroupItem
        {
            public int BaseId { get; init; }
            public int EntityId { get; init; }
            public string DisplayName { get; init; } = string.Empty;
            public List<FormTreeItem> Forms { get; } = [];
        }

        public sealed class FormTreeItem
        {
            public int MdIndex { get; init; }
            public string DisplayName { get; init; } = string.Empty;
        }

        public ExplorersSkyPokemonViewModel(ExplorersSkyRomViewModel rom)
        {
            Rom = rom ?? throw new ArgumentNullException(nameof(rom));
            MainPage = new PokemonMainPageViewModel(this);
            TrackChanges(MainPage.Tabs);
        }

        private readonly List<INotifyPropertyChanged> _trackedFormObjects = [];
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
            Rom.MarkPokemonDataEdited();
        }

        public ExplorersSkyRomViewModel Rom { get; }
        public override string? HeaderName => "Pokemon";
        public override bool HideFieldNames => true;
        public ExplorersSkyPokemonViewModel Self => this;

        public PokemonMainPageViewModel MainPage { get; }
        public List<SpeciesGroupItem> SpeciesGroups { get; } = [];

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
                if (SpeciesGroups.Count == 0)
                {
                    RebuildTree();
                }
                return;
            }

            await Rom.EnsurePokemonDataLoadedAsync().ConfigureAwait(false);
            MainPage.InitializeFromRom();
            RebuildTree();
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
            var formTargets = new object[]
            {
                SelectedForm,
                SelectedForm.General,
                SelectedForm.Settings.Name,
                SelectedForm.Settings.General,
                SelectedForm.Settings.BaseStats,
                SelectedForm.Settings.Evolution,
                SelectedForm.Settings.ExclusiveItems,
                SelectedForm.Settings.SpriteInfo,
                SelectedForm.Settings.Other,
                SelectedForm.StatsAndMoves.Stats,
                SelectedForm.StatsAndMoves.LevelUpMoves,
                SelectedForm.StatsAndMoves.HmTmMoves,
                SelectedForm.StatsAndMoves.EggMoves
            };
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
            SpeciesGroups.Clear();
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

            var grouped = new Dictionary<int, SpeciesGroupItem>();
            for (int mdIndex = 0; mdIndex < md.Entries.Count; mdIndex++)
            {
                var entry = md.Entries[mdIndex];
                int groupKey = expand ? entry.EntityID : (mdIndex % numEntities);
                if (!grouped.TryGetValue(groupKey, out var group))
                {
                    int nameIdx = expand ? mdIndex : groupKey;
                    group = new SpeciesGroupItem
                    {
                        BaseId = groupKey,
                        EntityId = entry.EntityID,
                        DisplayName = $"#{entry.EntityID:000}: {GetPokemonName(nameIdx)}"
                    };
                    grouped[groupKey] = group;
                    SpeciesGroups.Add(group);
                }

                string formLabel = expand
                    ? $"${mdIndex:0000}: {entry.Gender} ({GetPokemonName(mdIndex)})"
                    : $"${mdIndex:0000}: {entry.Gender}";

                group.Forms.Add(new FormTreeItem
                {
                    MdIndex = mdIndex,
                    DisplayName = formLabel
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
