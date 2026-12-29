using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class SpecialPersonalitiesTabViewModel : SectionViewModel
    {
        private readonly PokemonMainPageViewModel _main;

        public SpecialPersonalitiesTabViewModel(PokemonMainPageViewModel main)
        {
            _main = main;
        }

        public override string? HeaderName => "Special Personalities";
        public override bool HideFieldNames => true;

        public List<SpecialPersonalityRowViewModel> Entries { get; } = [];

        public void Initialize()
        {
            Entries.Clear();
            var tbl = _main.Parent.Rom.TblTalk;
            if (tbl == null)
            {
                return;
            }

            for (int i = 0; i < TblTalk.SpecialPersonalitiesCount; i++)
            {
                Entries.Add(new SpecialPersonalityRowViewModel
                {
                    Index = i,
                    Actor = i < MonsterConstants.UniqueActors.Count ? MonsterConstants.UniqueActors[i] : $"Actor {i}",
                    Personality = tbl.SpecialPersonalities[i]
                });
            }
            RaisePropertyChanged(nameof(Entries));
        }

        public void CommitToModel()
        {
            var tbl = _main.Parent.Rom.TblTalk;
            if (tbl == null || Entries.Count == 0)
            {
                return;
            }

            for (int i = 0; i < Math.Min(Entries.Count, TblTalk.SpecialPersonalitiesCount); i++)
            {
                byte val = (byte)Math.Clamp(Entries[i].Personality, 0, byte.MaxValue);
                if (tbl.SpecialPersonalities[i] != val)
                {
                    tbl.SpecialPersonalities[i] = val;
                    _main.Parent.Rom.IsTblTalkDirty = true;
                }
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Entries, TableEditMode.IndividualInline);
        }

        public class SpecialPersonalityRowViewModel : ViewModel
        {
            public int Index { get; set; }
            public string Actor { get; set; } = string.Empty;
            public int Personality { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Actor);
                yield return FormField(() => Personality);
            }
        }
    }
}
