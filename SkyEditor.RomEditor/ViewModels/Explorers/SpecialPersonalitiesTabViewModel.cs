using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class SpecialPersonalitiesTabViewModel : SectionViewModel
    {
        private readonly TblTalk _tblTalk;

        public SpecialPersonalitiesTabViewModel(TblTalk tblTalk)
        {
            _tblTalk = tblTalk ?? throw new ArgumentNullException(nameof(tblTalk));
        }

        public override string? HeaderName => "Special Personalities";
        public override bool HideFieldNames => true;

        public List<SpecialPersonalityRowViewModel> Entries { get; } = [];

        public void Initialize()
        {
            Entries.Clear();
            for (int i = 0; i < TblTalk.SpecialPersonalitiesCount; i++)
            {
                Entries.Add(new SpecialPersonalityRowViewModel
                {
                    Index = i,
                    Actor = i < MonsterConstants.UniqueActors.Count ? MonsterConstants.UniqueActors[i] : $"Actor {i}",
                    Personality = _tblTalk.SpecialPersonalities[i]
                });
            }
            RaisePropertyChanged(nameof(Entries));
        }

        public void CommitToModel()
        {
            if (Entries.Count == 0)
            {
                return;
            }

            for (int i = 0; i < Math.Min(Entries.Count, TblTalk.SpecialPersonalitiesCount); i++)
            {
                _tblTalk.SpecialPersonalities[i] = (byte)Math.Clamp(Entries[i].Personality, 0, byte.MaxValue);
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
