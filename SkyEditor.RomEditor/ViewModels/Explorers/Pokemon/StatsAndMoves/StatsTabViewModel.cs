using Mimeo.DynamicUI;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.StatsAndMoves
{
    public class StatsTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;
        private readonly bool _isEditable;

        public StatsTabViewModel(PokemonFormViewModel form, bool isEditable)
        {
            _form = form;
            _isEditable = isEditable;

            var mLevel = form.Parent.Rom.MLevel;
            int levelIdx = form.MdIndex - 1;
            if (mLevel != null && levelIdx >= 0 && levelIdx < mLevel.Entries.Count)
            {
                var levels = mLevel.Entries[levelIdx].Levels;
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
            var rom = _form.Parent.Rom;
            int levelIdx = _form.MdIndex - 1;
            if (!_isEditable || rom.MLevel == null || levelIdx < 0 || levelIdx >= rom.MLevel.Entries.Count)
            {
                return;
            }

            var levels = rom.MLevel.Entries[levelIdx].Levels;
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
            rom.IsMLevelDirty = true;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return _isEditable
                ? Table(() => Entries, TableEditMode.IndividualInline)
                : TableFieldDefinition.Create(() => Entries);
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
