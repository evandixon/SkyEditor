using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class EvolutionTabViewModel : SectionViewModel
    {
        private readonly int _mdIndex;
        private readonly MonsterMDFile _monsterMd;
        private readonly MdEvo? _mdEvo;

        public EvolutionTabViewModel(int mdIndex, MonsterMDFile monsterMd, MdEvo? mdEvo)
        {
            _mdIndex = mdIndex;
            _monsterMd = monsterMd ?? throw new ArgumentNullException(nameof(monsterMd));
            _mdEvo = mdEvo;

            var e = _monsterMd.Entries[mdIndex];

            BaseFormIndex = e.BaseFormIndex;
            PreEvolutionIndex = e.EvolveFrom;
            MainRequirement = ((ushort)e.EvolveMethod).ToString();
            Parameter = e.EvolveParam;
            AdditionalRequirement = ((ushort)e.EvolveItem).ToString();

            if (_mdEvo != null && _mdIndex < _mdEvo.Entries.Count)
            {
                HasMdEvo = true;
                var evo = _mdEvo.Entries[_mdIndex];
                EvolvesInto = evo.Evos.Select(id => new EvoTargetRow { PokemonId = id }).ToList();
                Children = evo.Eggs.Select(id => new EvoTargetRow { PokemonId = id }).ToList();
            }

            if (_mdEvo != null && _mdIndex < _mdEvo.Stats.Count)
            {
                var stats = _mdEvo.Stats[_mdIndex];
                HpBonus = stats.HpBonus;
                AttackBonus = stats.AttackBonus;
                SpecialAttackBonus = stats.SpecialAttackBonus;
                DefenseBonus = stats.DefenseBonus;
                SpecialDefenseBonus = stats.SpecialDefenseBonus;
            }
        }

        public override string? HeaderName => "Evolution";
        public bool HasMdEvo { get; }

        [Display(Name = "Base Form Index")] public int BaseFormIndex { get; set; }
        [Display(Name = "Pre Evolution")] public int PreEvolutionIndex { get; set; }
        [Display(Name = "Main Requirement")] public string MainRequirement { get; set; } = string.Empty;
        [Display(Name = "Parameter")] public int Parameter { get; set; }
        [Display(Name = "Additional Requirement")] public string AdditionalRequirement { get; set; } = string.Empty;

        [Display(Name = "Evolves Into (md_evo)")] public List<EvoTargetRow> EvolvesInto { get; } = [];
        [Display(Name = "Children (md_evo)")] public List<EvoTargetRow> Children { get; } = [];
        [Display(Name = "HP Bonus")] public int HpBonus { get; set; }
        [Display(Name = "Atk Bonus")] public int AttackBonus { get; set; }
        [Display(Name = "Sp. Atk Bonus")] public int SpecialAttackBonus { get; set; }
        [Display(Name = "Def Bonus")] public int DefenseBonus { get; set; }
        [Display(Name = "Sp. Def Bonus")] public int SpecialDefenseBonus { get; set; }

        public void CommitToModel()
        {
            var e = _monsterMd.Entries[_mdIndex];

            e.BaseFormIndex = (short)Math.Clamp(BaseFormIndex, short.MinValue, short.MaxValue);
            e.EvolveFrom = (ushort)Math.Clamp(PreEvolutionIndex, 0, ushort.MaxValue);

            if (ushort.TryParse(MainRequirement, out ushort method))
            {
                e.EvolveMethod = (PokemonEvolutionMethod)method;
            }

            e.EvolveParam = (ushort)Math.Clamp(Parameter, 0, ushort.MaxValue);

            if (ushort.TryParse(AdditionalRequirement, out ushort addReq))
            {
                e.EvolveItem = (EvolutionaryItem)addReq;
            }

            if (_mdEvo != null && _mdIndex < _mdEvo.Entries.Count)
            {
                var evo = _mdEvo.Entries[_mdIndex];
                evo.Evos = EvolvesInto.Take(MdEvo.MaxEvos).Select(x => (ushort)Math.Clamp(x.PokemonId, 0, ushort.MaxValue)).ToList();
                evo.Eggs = Children.Take(MdEvo.MaxEggs).Select(x => (ushort)Math.Clamp(x.PokemonId, 0, ushort.MaxValue)).ToList();
            }

            if (_mdEvo != null && _mdIndex < _mdEvo.Stats.Count)
            {
                var stats = _mdEvo.Stats[_mdIndex];
                stats.HpBonus = (short)Math.Clamp(HpBonus, short.MinValue, short.MaxValue);
                stats.AttackBonus = (short)Math.Clamp(AttackBonus, short.MinValue, short.MaxValue);
                stats.SpecialAttackBonus = (short)Math.Clamp(SpecialAttackBonus, short.MinValue, short.MaxValue);
                stats.DefenseBonus = (short)Math.Clamp(DefenseBonus, short.MinValue, short.MaxValue);
                stats.SpecialDefenseBonus = (short)Math.Clamp(SpecialDefenseBonus, short.MinValue, short.MaxValue);
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => BaseFormIndex);
            yield return FormField(() => PreEvolutionIndex);
            yield return new SingleSelectDropDownFormFieldDefinition(() => MainRequirement,
                Enum.GetValues<PokemonEvolutionMethod>()
                    .Select(m => new ListItem(m.ToString(), ((ushort)m).ToString()))
                    .ToList());
            yield return FormField(() => Parameter);
            yield return new SingleSelectDropDownFormFieldDefinition(() => AdditionalRequirement,
                MonsterConstants.AdditionalRequirementNames.Select((n, i) => new ListItem(n, i.ToString())).ToList());

            var evolvesIntoField = Table(() => EvolvesInto, TableEditMode.IndividualInline);
            evolvesIntoField.IsVisible = HasMdEvo;
            yield return evolvesIntoField;

            var childrenField = Table(() => Children, TableEditMode.IndividualInline);
            childrenField.IsVisible = HasMdEvo;
            yield return childrenField;

            var hpBonusField = FormField(() => HpBonus);
            hpBonusField.IsVisible = HasMdEvo;
            yield return hpBonusField;

            var atkBonusField = FormField(() => AttackBonus);
            atkBonusField.IsVisible = HasMdEvo;
            yield return atkBonusField;

            var spAtkBonusField = FormField(() => SpecialAttackBonus);
            spAtkBonusField.IsVisible = HasMdEvo;
            yield return spAtkBonusField;

            var defBonusField = FormField(() => DefenseBonus);
            defBonusField.IsVisible = HasMdEvo;
            yield return defBonusField;

            var spDefBonusField = FormField(() => SpecialDefenseBonus);
            spDefBonusField.IsVisible = HasMdEvo;
            yield return spDefBonusField;
        }

        public class EvoTargetRow : ViewModel
        {
            [Display(Name = "Pokémon ID")]
            public int PokemonId { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => PokemonId);
            }
        }
    }
}
