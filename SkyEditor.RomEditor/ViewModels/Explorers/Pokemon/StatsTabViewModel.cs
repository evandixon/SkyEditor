using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class StatsTabViewModel : SectionViewModel
    {
        private readonly int _mdIndex;
        private readonly MLevel _mLevel;

        public StatsTabViewModel(int mdIndex, MLevel mLevel)
        {
            _mdIndex = mdIndex;
            _mLevel = mLevel ?? throw new ArgumentNullException(nameof(mLevel));

            int levelIdx = _mdIndex - 1; // MD entry 0 is an invalid entry
            if (levelIdx >= 0 && levelIdx < _mLevel.Entries.Count)
            {
                var levels = _mLevel.Entries[levelIdx].Levels;
                for (int i = 0; i < levels.Count; i++)
                {
                    var l = levels[i];
                    Entries.Add(new LevelStatRow
                    {
                        Level = i + 1,
                        ExperienceRequired = l.ExperienceRequired,
                        HpGrowth = l.HpGrowth,
                        AttackGrowth = l.AttackGrowth,
                        SpecialAttackGrowth = l.SpecialAttackGrowth,
                        DefenseGrowth = l.DefenseGrowth,
                        SpecialDefenseGrowth = l.SpecialDefenseGrowth
                    });
                }
            }
        }

        public override string? HeaderName => "Stats";
        public override bool HideFieldNames => true;
        public List<LevelStatRow> Entries { get; } = [];

        public void CommitToModel()
        {
            int levelIdx = _mdIndex - 1;
            if (levelIdx < 0 || levelIdx >= _mLevel.Entries.Count)
            {
                return;
            }

            var levels = _mLevel.Entries[levelIdx].Levels;
            for (int i = 0; i < Math.Min(Entries.Count, levels.Count); i++)
            {
                var row = Entries[i];
                var l = levels[i];
                l.ExperienceRequired = row.ExperienceRequired;
                l.HpGrowth = (ushort)Math.Clamp(row.HpGrowth, 0, ushort.MaxValue);
                l.AttackGrowth = (byte)Math.Clamp(row.AttackGrowth, 0, byte.MaxValue);
                l.SpecialAttackGrowth = (byte)Math.Clamp(row.SpecialAttackGrowth, 0, byte.MaxValue);
                l.DefenseGrowth = (byte)Math.Clamp(row.DefenseGrowth, 0, byte.MaxValue);
                l.SpecialDefenseGrowth = (byte)Math.Clamp(row.SpecialDefenseGrowth, 0, byte.MaxValue);
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Entries, TableEditMode.IndividualInline);
        }

        public class LevelStatRow : ViewModel
        {
            public int Level { get; set; }
            [Display(Name = "Exp. Points")] public int ExperienceRequired { get; set; }
            [Display(Name = "HP+")] public int HpGrowth { get; set; }
            [Display(Name = "ATK+")] public int AttackGrowth { get; set; }
            [Display(Name = "Sp. ATK+")] public int SpecialAttackGrowth { get; set; }
            [Display(Name = "DEF+")] public int DefenseGrowth { get; set; }
            [Display(Name = "Sp. DEF+")] public int SpecialDefenseGrowth { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Level);
                yield return FormField(() => ExperienceRequired);
                yield return FormField(() => HpGrowth);
                yield return FormField(() => AttackGrowth);
                yield return FormField(() => SpecialAttackGrowth);
                yield return FormField(() => DefenseGrowth);
                yield return FormField(() => SpecialDefenseGrowth);
            }
        }
    }
}
