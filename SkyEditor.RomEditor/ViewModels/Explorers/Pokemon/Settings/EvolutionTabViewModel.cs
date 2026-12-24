using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Settings
{
    public class EvolutionTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;

        public EvolutionTabViewModel(PokemonFormViewModel form)
        {
            _form = form;
            var rom = form.Parent.Rom;
            var e = rom.MonsterMd?.Entries[form.MdIndex]
                ?? throw new InvalidOperationException($"Could not load MonsterMd entry for form {form.MdIndex}");

            BaseFormIndex = e.BaseFormIndex;
            PreEvolutionIndex = e.EvolveFrom;
            MainRequirement = ((ushort)e.EvolveMethod).ToString();
            Parameter = e.EvolveParam;
            AdditionalRequirement = ((ushort)e.EvolveItem).ToString();

            if (rom.MdEvo != null && form.MdIndex < rom.MdEvo.Entries.Count)
            {
                HasMdEvo = true;
                var evo = rom.MdEvo.Entries[form.MdIndex];
                EvolvesInto = evo.Evos.Select(id => new EvoTargetRow { PokemonId = id }).ToList();
                Children = evo.Eggs.Select(id => new EvoTargetRow { PokemonId = id }).ToList();
            }

            if (rom.MdEvo != null && form.MdIndex < rom.MdEvo.Stats.Count)
            {
                var stats = rom.MdEvo.Stats[form.MdIndex];
                HpBonus = stats.HpBonus;
                AtkBonus = stats.AtkBonus;
                SpAtkBonus = stats.SpAtkBonus;
                DefBonus = stats.DefBonus;
                SpDefBonus = stats.SpDefBonus;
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
        [Display(Name = "Atk Bonus")] public int AtkBonus { get; set; }
        [Display(Name = "Sp. Atk Bonus")] public int SpAtkBonus { get; set; }
        [Display(Name = "Def Bonus")] public int DefBonus { get; set; }
        [Display(Name = "Sp. Def Bonus")] public int SpDefBonus { get; set; }

        public void CommitToModel()
        {
            var rom = _form.Parent.Rom;
            var e = rom.MonsterMd!.Entries[_form.MdIndex];
            e.BaseFormIndex = (short)Math.Clamp(BaseFormIndex, short.MinValue, short.MaxValue);
            e.EvolveFrom = (ushort)Math.Clamp(PreEvolutionIndex, 0, ushort.MaxValue);
            if (ushort.TryParse(MainRequirement, out ushort method))
            {
                e.EvolveMethod = (MonsterMDEntry.PokemonEvolutionMethod)method;
            }
            e.EvolveParam = (ushort)Math.Clamp(Parameter, 0, ushort.MaxValue);
            if (ushort.TryParse(AdditionalRequirement, out ushort addReq))
            {
                e.EvolveItem = (MonsterMDEntry.EvolutionaryItem)addReq;
            }
            rom.IsMonsterMdDirty = true;

            if (rom.MdEvo != null && _form.MdIndex < rom.MdEvo.Entries.Count)
            {
                var evo = rom.MdEvo.Entries[_form.MdIndex];
                evo.Evos = EvolvesInto.Take(MdEvo.MaxEvos).Select(x => (ushort)Math.Clamp(x.PokemonId, 0, ushort.MaxValue)).ToList();
                evo.Eggs = Children.Take(MdEvo.MaxEggs).Select(x => (ushort)Math.Clamp(x.PokemonId, 0, ushort.MaxValue)).ToList();
                rom.IsMdEvoDirty = true;
            }

            if (rom.MdEvo != null && _form.MdIndex < rom.MdEvo.Stats.Count)
            {
                var stats = rom.MdEvo.Stats[_form.MdIndex];
                stats.HpBonus = (short)Math.Clamp(HpBonus, short.MinValue, short.MaxValue);
                stats.AtkBonus = (short)Math.Clamp(AtkBonus, short.MinValue, short.MaxValue);
                stats.SpAtkBonus = (short)Math.Clamp(SpAtkBonus, short.MinValue, short.MaxValue);
                stats.DefBonus = (short)Math.Clamp(DefBonus, short.MinValue, short.MaxValue);
                stats.SpDefBonus = (short)Math.Clamp(SpDefBonus, short.MinValue, short.MaxValue);
                rom.IsMdEvoDirty = true;
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => BaseFormIndex);
            yield return FormField(() => PreEvolutionIndex);
            yield return new SingleSelectDropDownFormFieldDefinition(() => MainRequirement,
                Enum.GetValues<MonsterMDEntry.PokemonEvolutionMethod>()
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

            var atkBonusField = FormField(() => AtkBonus);
            atkBonusField.IsVisible = HasMdEvo;
            yield return atkBonusField;

            var spAtkBonusField = FormField(() => SpAtkBonus);
            spAtkBonusField.IsVisible = HasMdEvo;
            yield return spAtkBonusField;

            var defBonusField = FormField(() => DefBonus);
            defBonusField.IsVisible = HasMdEvo;
            yield return defBonusField;

            var spDefBonusField = FormField(() => SpDefBonus);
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
