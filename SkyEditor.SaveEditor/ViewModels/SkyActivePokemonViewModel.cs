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
    public class SkyActivePokemonViewModel : ViewModel
    {
        private static readonly List<ListItem> SkyLocationOptions =
            Lists.SkyLocations.Select(l => new ListItem(l.Value, l.Key.ToString())).ToList();

        public SkyActivePokemonViewModel() : this(new SkyActivePokemon { IsValid = true })
        {
        }

        public SkyActivePokemonViewModel(SkyActivePokemon pokemon)
        {
            this.Name = pokemon.Name;
            this.ID = new ExplorersPokemonIdViewModel(pokemon.ID);
            this.RosterNumber = pokemon.RosterNumber;
            this.Level = pokemon.Level;
            this.CurrentHP = pokemon.CurrentHP;
            this.MaxHP = pokemon.MaxHP;
            this.Attack = pokemon.Attack;
            this.Defense = pokemon.Defense;
            this.SpAttack = pokemon.SpAttack;
            this.SpDefense = pokemon.SpDefense;
            this.Exp = pokemon.Exp;
            this.IQ = pokemon.IQ;
            this.Tactic = pokemon.Tactic;
            this.MetAt = pokemon.MetAt.ToString();
            this.MetFloor = pokemon.MetFloor;
            this.Attack1 = new ExplorersActiveAttackViewModel(pokemon.Attack1);
            this.Attack2 = new ExplorersActiveAttackViewModel(pokemon.Attack2);
            this.Attack3 = new ExplorersActiveAttackViewModel(pokemon.Attack3);
            this.Attack4 = new ExplorersActiveAttackViewModel(pokemon.Attack4);
            this.IQMap = BitBlockHelper.FormatBitBlock(pokemon.IQMap, 69);
            this.IsValid = pokemon.IsValid;
            this.Unk1 = BitBlockHelper.FormatBitBlock(pokemon.Unk1, 4);
            this.Unk2 = pokemon.Unk2;
            this.Unk3 = BitBlockHelper.FormatBitBlock(pokemon.Unk3, 22);
            this.Unk4 = BitBlockHelper.FormatBitBlock(pokemon.Unk4, 105);
            this.Unk5 = BitBlockHelper.FormatBitBlock(pokemon.Unk5, 15);
        }

        public SkyActivePokemon ToModel()
        {
            return new SkyActivePokemon
            {
                Name = this.Name,
                ID = this.ID.ToModel(),
                RosterNumber = this.RosterNumber,
                Level = this.Level,
                CurrentHP = this.CurrentHP,
                MaxHP = this.MaxHP,
                Attack = this.Attack,
                Defense = this.Defense,
                SpAttack = this.SpAttack,
                SpDefense = this.SpDefense,
                Exp = this.Exp,
                IQ = this.IQ,
                Tactic = this.Tactic,
                MetAt = int.TryParse(this.MetAt, out var metAt) ? metAt : 0,
                MetFloor = this.MetFloor,
                Attack1 = this.Attack1.ToModel(),
                Attack2 = this.Attack2.ToModel(),
                Attack3 = this.Attack3.ToModel(),
                Attack4 = this.Attack4.ToModel(),
                IQMap = BitBlockHelper.ParseBitBlock(this.IQMap, 69),
                IsValid = this.IsValid,
                Unk1 = BitBlockHelper.ParseBitBlock(this.Unk1, 4),
                Unk2 = this.Unk2,
                Unk3 = BitBlockHelper.ParseBitBlock(this.Unk3, 22),
                Unk4 = BitBlockHelper.ParseBitBlock(this.Unk4, 105),
                Unk5 = BitBlockHelper.ParseBitBlock(this.Unk5, 15)
            };
        }

        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Pokemon")]
        public ExplorersPokemonIdViewModel ID { get; set; }

        [Display(Name = "Roster Number")]
        public int RosterNumber { get; set; }

        [Display(Name = "Level")]
        public int Level { get; set; }

        [Display(Name = "Current HP")]
        public int CurrentHP { get; set; }

        [Display(Name = "Max HP")]
        public int MaxHP { get; set; }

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

        [Display(Name = "Attack 1")]
        public ExplorersActiveAttackViewModel Attack1 { get; set; }

        [Display(Name = "Attack 2")]
        public ExplorersActiveAttackViewModel Attack2 { get; set; }

        [Display(Name = "Attack 3")]
        public ExplorersActiveAttackViewModel Attack3 { get; set; }

        [Display(Name = "Attack 4")]
        public ExplorersActiveAttackViewModel Attack4 { get; set; }

        [Display(Name = "IQ Map")]
        public string IQMap { get; set; }

        [Display(Name = "Is Valid")]
        public bool IsValid { get; set; }

        [Display(Name = "Unknown 1")]
        public string Unk1 { get; set; }

        [Display(Name = "Unknown 2")]
        public bool Unk2 { get; set; }

        [Display(Name = "Unknown 3")]
        public string Unk3 { get; set; }

        [Display(Name = "Unknown 4")]
        public string Unk4 { get; set; }

        [Display(Name = "Unknown 5")]
        public string Unk5 { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetListFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Name);
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => Name);
            yield return FormField(() => ID);
            yield return FormField(() => RosterNumber);
            yield return FormField(() => Level);
            yield return FormField(() => CurrentHP);
            yield return FormField(() => MaxHP);
            yield return FormField(() => Attack);
            yield return FormField(() => Defense);
            yield return FormField(() => SpAttack);
            yield return FormField(() => SpDefense);
            yield return FormField(() => Exp);
            yield return FormField(() => IQ);
            yield return FormField(() => Tactic);
            yield return new SingleSelectDropDownFormFieldDefinition(() => MetAt, SkyLocationOptions);
            yield return FormField(() => MetFloor);
            yield return FormField(() => Attack1);
            yield return FormField(() => Attack2);
            yield return FormField(() => Attack3);
            yield return FormField(() => Attack4);
            yield return FormField(() => IQMap);
            yield return FormField(() => IsValid);
            yield return FormField(() => Unk1);
            yield return FormField(() => Unk2);
            yield return FormField(() => Unk3);
            yield return FormField(() => Unk4);
            yield return FormField(() => Unk5);
        }
    }
}
