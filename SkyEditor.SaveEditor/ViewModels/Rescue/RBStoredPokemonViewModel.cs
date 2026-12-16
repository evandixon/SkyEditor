using SkyEditor.SaveEditor.ViewModels;
using SkyEditor.SaveEditor.Infrastructure;
using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Rescue
{
    public class RBStoredPokemonViewModel : ViewModel
    {
        private static readonly List<ListItem> RBPokemonOptions =
            Lists.RBPokemon.Select(p => new ListItem(p.Value, p.Key.ToString())).ToList();

        private static readonly List<ListItem> RBLocationOptions =
            Lists.RBLocations.Select(l => new ListItem(l.Value, l.Key.ToString())).ToList();

        public RBStoredPokemonViewModel() : this(new RBStoredPokemon { ID = 1, Level = 1 })
        {
        }

        public RBStoredPokemonViewModel(RBStoredPokemon pokemon)
        {
            this.Name = pokemon.Name;
            this.ID = pokemon.ID.ToString();
            this.Level = pokemon.Level;
            this.HP = pokemon.HP;
            this.Attack = pokemon.Attack;
            this.Defense = pokemon.Defense;
            this.SpAttack = pokemon.SpAttack;
            this.SpDefense = pokemon.SpDefense;
            this.Exp = pokemon.Exp;
            this.IQ = pokemon.IQ;
            this.MetAt = pokemon.MetAt.ToString();
            this.Attack1 = new RBAttackViewModel(pokemon.Attack1);
            this.Attack2 = new RBAttackViewModel(pokemon.Attack2);
            this.Attack3 = new RBAttackViewModel(pokemon.Attack3);
            this.Attack4 = new RBAttackViewModel(pokemon.Attack4);
            this.Unk1 = BitBlock.FormatBitBlock(pokemon.Unk1, 21);
            this.Unk2 = BitBlock.FormatBitBlock(pokemon.Unk2, 43);
        }

        public RBStoredPokemon ToModel()
        {
            return new RBStoredPokemon
            {
                Name = this.Name,
                ID = int.TryParse(this.ID, out var id) ? id : 0,
                Level = this.Level,
                HP = this.HP,
                Attack = this.Attack,
                Defense = this.Defense,
                SpAttack = this.SpAttack,
                SpDefense = this.SpDefense,
                Exp = this.Exp,
                IQ = this.IQ,
                MetAt = int.TryParse(this.MetAt, out var metAt) ? metAt : 0,
                Attack1 = this.Attack1.ToModel(),
                Attack2 = this.Attack2.ToModel(),
                Attack3 = this.Attack3.ToModel(),
                Attack4 = this.Attack4.ToModel(),
                Unk1 = BitBlock.ParseBitBlock(this.Unk1, 21),
                Unk2 = BitBlock.ParseBitBlock(this.Unk2, 43)
            };
        }

        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Pokemon")]
        public string ID { get; set; }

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

        [Display(Name = "Met At")]
        public string MetAt { get; set; }

        [Display(Name = "Attack 1")]
        public RBAttackViewModel Attack1 { get; set; }

        [Display(Name = "Attack 2")]
        public RBAttackViewModel Attack2 { get; set; }

        [Display(Name = "Attack 3")]
        public RBAttackViewModel Attack3 { get; set; }

        [Display(Name = "Attack 4")]
        public RBAttackViewModel Attack4 { get; set; }

        [Display(Name = "Unknown 1")]
        public string Unk1 { get; set; }

        [Display(Name = "Unknown 2")]
        public string Unk2 { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetListFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Name, nameof(RBStoredPokemonViewModel));
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => Name);
            yield return new SingleSelectDropDownFormFieldDefinition(() => ID, RBPokemonOptions);
            yield return FormField(() => Level);
            yield return FormField(() => HP);
            yield return FormField(() => Attack);
            yield return FormField(() => Defense);
            yield return FormField(() => SpAttack);
            yield return FormField(() => SpDefense);
            yield return FormField(() => Exp);
            yield return FormField(() => IQ);
            yield return new SingleSelectDropDownFormFieldDefinition(() => MetAt, RBLocationOptions);
            yield return new CustomFormFieldDefinition(() => Attack1, nameof(RBAttackViewModel));
            yield return new CustomFormFieldDefinition(() => Attack2, nameof(RBAttackViewModel));
            yield return new CustomFormFieldDefinition(() => Attack3, nameof(RBAttackViewModel));
            yield return new CustomFormFieldDefinition(() => Attack4, nameof(RBAttackViewModel));
            yield return FormField(() => Unk1);
            yield return FormField(() => Unk2);
        }
    }
}
