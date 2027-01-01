using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using SkyEditor.RomEditor.Models.Explorers.Message;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class GraphTabViewModel : SectionViewModel
    {
        public sealed record StatPoint(int Level, int HP, int Atk, int SpAtk, int Def, int SpDef);
        public sealed record MovePoint(int Level, int Y, string MoveName);

        private readonly int _mdIndex;
        private readonly MonsterMDFile _monsterMd;
        private readonly MLevel _mLevel;
        private readonly WazaP _wazaP;
        private readonly LanguageString? _primaryLanguage;

        public GraphTabViewModel(
            int mdIndex,
            MonsterMDFile monsterMd,
            MLevel mLevel,
            WazaP wazaP,
            LanguageString? primaryLanguage)
        {
            _mdIndex = mdIndex;
            _monsterMd = monsterMd ?? throw new ArgumentNullException(nameof(monsterMd));
            _mLevel = mLevel ?? throw new ArgumentNullException(nameof(mLevel));
            _wazaP = wazaP ?? throw new ArgumentNullException(nameof(wazaP));
            _primaryLanguage = primaryLanguage;
        }

        public override string? HeaderName => "Graph";
        public override bool HideFieldNames => true;
        public GraphTabViewModel Self => this;

        public IReadOnlyList<StatPoint> GetStatPoints()
        {
            int levelIdx = _mdIndex - 1;
            var mdEntry = _monsterMd.Entries.ElementAtOrDefault(_mdIndex);
            var growth = levelIdx >= 0 && levelIdx < _mLevel.Entries.Count
                ? _mLevel.Entries[levelIdx].Levels
                : null;

            if (mdEntry == null || growth == null || growth.Count == 0)
            {
                return [];
            }

            var points = new List<StatPoint>(growth.Count);
            int cHp = mdEntry.BaseHP;
            int cAtk = mdEntry.BaseAttack;
            int cSpAtk = mdEntry.BaseSpecialAttack;
            int cDef = mdEntry.BaseDefense;
            int cSpDef = mdEntry.BaseSpecialDefense;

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
            if (_mdIndex < 0 || _mdIndex >= _wazaP.PokemonLearnsets.Count)
            {
                return [];
            }

            var moveNames = _primaryLanguage?.GetStringBlock(LanguageStringBlock.MoveNames);

            string GetMoveName(ushort moveId)
            {
                return moveNames != null && moveId < moveNames.Count ? moveNames[moveId] : $"Move {moveId}";
            }

            return _wazaP.PokemonLearnsets[_mdIndex].LevelUpMoves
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
