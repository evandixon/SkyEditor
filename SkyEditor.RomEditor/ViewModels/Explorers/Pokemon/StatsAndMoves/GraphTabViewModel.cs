using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.StatsAndMoves
{
    public class GraphTabViewModel : SectionViewModel
    {
        public sealed record StatPoint(int Level, int HP, int Atk, int SpAtk, int Def, int SpDef);
        public sealed record MovePoint(int Level, int Y, string MoveName);

        public GraphTabViewModel(PokemonFormViewModel form)
        {
            Form = form;
        }

        public PokemonFormViewModel Form { get; }
        public override string? HeaderName => "Graph";
        public override bool HideFieldNames => true;
        public GraphTabViewModel Self => this;

        public IReadOnlyList<StatPoint> GetStatPoints()
        {
            var rom = Form.Parent.Rom;
            int levelIdx = Form.MdIndex - 1;
            var mdEntry = rom.MonsterMd?.Entries.ElementAtOrDefault(Form.MdIndex);
            var growth = rom.MLevel != null && levelIdx >= 0 && levelIdx < rom.MLevel.Entries.Count
                ? rom.MLevel.Entries[levelIdx].Levels
                : null;

            if (mdEntry == null || growth == null || growth.Count == 0)
            {
                return [];
            }

            var points = new List<StatPoint>(growth.Count);
            int cHp = mdEntry.BaseHP;
            int cAtk = mdEntry.BaseATK;
            int cSpAtk = mdEntry.BaseSPATK;
            int cDef = mdEntry.BaseDEF;
            int cSpDef = mdEntry.BaseSPDEF;

            for (int i = 0; i < growth.Count; i++)
            {
                cHp += growth[i].HpGrowth;
                cAtk += growth[i].AttackGrowth;
                cSpAtk += growth[i].SpecialAttackGrowth;
                cDef += growth[i].DefenseGrowth;
                cSpDef += growth[i].SpecialDefenseGrowth;
                points.Add(new StatPoint(i + 1, cHp, cAtk, cSpAtk, cDef, cSpDef));
            }

            return points;
        }

        public IReadOnlyList<MovePoint> GetMovePoints()
        {
            var rom = Form.Parent.Rom;
            var wazaP = rom.WazaP;
            if (wazaP == null || Form.MdIndex < 0 || Form.MdIndex >= wazaP.PokemonLearnsets.Count)
            {
                return [];
            }

            var lang = rom.PrimaryLanguage;
            var moveRange = lang?.GetStringBlockRange(LanguageString.StringBlock.MoveNames, rom.RomRegion);

            string GetMoveName(ushort moveId)
            {
                if (lang != null && moveRange != null && moveRange.Value.Begin + moveId < lang.Items.Count)
                {
                    return lang.Items[moveRange.Value.Begin + moveId];
                }
                return $"Move {moveId}";
            }

            return wazaP.PokemonLearnsets[Form.MdIndex].LevelUpMoves
                .GroupBy(m => m.Item1)
                .OrderBy(g => g.Key)
                .Select(g => new MovePoint(
                    g.Key,
                    0,
                    string.Join(", ", g.Select(m => GetMoveName(m.Item2)))))
                .ToList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(GraphTabViewModel));
        }
    }
}
