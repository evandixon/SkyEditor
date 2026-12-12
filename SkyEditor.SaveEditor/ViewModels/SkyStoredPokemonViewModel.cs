using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.ViewModels
{
    public class SkyStoredPokemonViewModel : ViewModel
    {
        private static readonly List<ListItem> SkyLocationOptions =
            Lists.SkyLocations.Select(l => new ListItem(l.Value, l.Key.ToString())).ToList();

        public SkyStoredPokemonViewModel() : this(new SkyStoredPokemon { IsValid = true })
        {
        }

        public SkyStoredPokemonViewModel(SkyStoredPokemon pokemon)
        {
            this.Name = pokemon.Name;
            this.ID = new ExplorersPokemonIdViewModel(pokemon.ID);
            this.Level = pokemon.Level;
            this.HP = pokemon.HP;
            this.Attack = pokemon.Attack;
            this.Defense = pokemon.Defense;
            this.SpAttack = pokemon.SpAttack;
            this.SpDefense = pokemon.SpDefense;
            this.Exp = pokemon.Exp;
            this.IQ = pokemon.IQ;
            this.Tactic = pokemon.Tactic;
            this.MetAt = pokemon.MetAt.ToString();
            this.MetFloor = pokemon.MetFloor;
            this.EvolvedAtLevel1 = pokemon.EvolvedAtLevel1;
            this.EvolvedAtLevel2 = pokemon.EvolvedAtLevel2;
            this.Attack1 = new ExplorersAttackViewModel(pokemon.Attack1);
            this.Attack2 = new ExplorersAttackViewModel(pokemon.Attack2);
            this.Attack3 = new ExplorersAttackViewModel(pokemon.Attack3);
            this.Attack4 = new ExplorersAttackViewModel(pokemon.Attack4);
            this.IQMap = BitBlockHelper.FormatBitBlock(pokemon.IQMap, 69);
            this.IsValid = pokemon.IsValid;
            this.Unk1 = pokemon.Unk1;
        }

        public SkyStoredPokemon ToModel()
        {
            return new SkyStoredPokemon
            {
                Name = this.Name,
                ID = this.ID.ToModel(),
                Level = this.Level,
                HP = this.HP,
                Attack = this.Attack,
                Defense = this.Defense,
                SpAttack = this.SpAttack,
                SpDefense = this.SpDefense,
                Exp = this.Exp,
                IQ = this.IQ,
                Tactic = this.Tactic,
                MetAt = int.TryParse(this.MetAt, out var metAt) ? metAt : 0,
                MetFloor = this.MetFloor,
                EvolvedAtLevel1 = this.EvolvedAtLevel1,
                EvolvedAtLevel2 = this.EvolvedAtLevel2,
                Attack1 = this.Attack1.ToModel(),
                Attack2 = this.Attack2.ToModel(),
                Attack3 = this.Attack3.ToModel(),
                Attack4 = this.Attack4.ToModel(),
                IQMap = BitBlockHelper.ParseBitBlock(this.IQMap, 69),
                IsValid = this.IsValid,
                Unk1 = this.Unk1
            };
        }

        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Pokemon")]
        public ExplorersPokemonIdViewModel ID { get; set; }

        [Display(Name = "Level")]
        public int Level { get; set; }

        [Display(Name = "HP")]
        public int HP { get; set; }

        [Display(Name = "Attack")]
        public int Attack { get; set; }

        [Display(Name = "Defense")]
        public int Defense { get; set; }

        [Display(Name = "Sp. Attack")]
        public int SpAttack { get; set; }

        [Display(Name = "Sp. Defense")]
        public int SpDefense { get; set; }

        [Display(Name = "Exp")]
        public int Exp { get; set; }

        [Display(Name = "IQ")]
        public int IQ { get; set; }

        [Display(Name = "Tactic")]
        public int Tactic { get; set; }

        [Display(Name = "Met At")]
        public string MetAt { get; set; }

        [Display(Name = "Met Floor")]
        public int MetFloor { get; set; }

        [Display(Name = "Evolved At Level 1")]
        public int EvolvedAtLevel1 { get; set; }

        [Display(Name = "Evolved At Level 2")]
        public int EvolvedAtLevel2 { get; set; }

        [Display(Name = "Attack 1")]
        public ExplorersAttackViewModel Attack1 { get; set; }

        [Display(Name = "Attack 2")]
        public ExplorersAttackViewModel Attack2 { get; set; }

        [Display(Name = "Attack 3")]
        public ExplorersAttackViewModel Attack3 { get; set; }

        [Display(Name = "Attack 4")]
        public ExplorersAttackViewModel Attack4 { get; set; }

        [Display(Name = "IQ Map")]
        public string IQMap { get; set; }

        [Display(Name = "Is Valid")]
        public bool IsValid { get; set; }

        [Display(Name = "Unknown 1")]
        public bool Unk1 { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetListFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Name);
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => Name);
            yield return FormField(() => ID);
            yield return FormField(() => Level);
            yield return FormField(() => HP);
            yield return FormField(() => Attack);
            yield return FormField(() => Defense);
            yield return FormField(() => SpAttack);
            yield return FormField(() => SpDefense);
            yield return FormField(() => Exp);
            yield return FormField(() => IQ);
            yield return FormField(() => Tactic);
            yield return new SingleSelectDropDownFormFieldDefinition(() => MetAt, SkyLocationOptions);
            yield return FormField(() => MetFloor);
            yield return FormField(() => EvolvedAtLevel1);
            yield return FormField(() => EvolvedAtLevel2);
            yield return FormField(() => Attack1);
            yield return FormField(() => Attack2);
            yield return FormField(() => Attack3);
            yield return FormField(() => Attack4);
            yield return FormField(() => IQMap);
            yield return FormField(() => IsValid);
            yield return FormField(() => Unk1);
        }
    }
}
