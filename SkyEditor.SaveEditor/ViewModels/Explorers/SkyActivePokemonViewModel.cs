using SkyEditor.SaveEditor.ViewModels;
using SkyEditor.SaveEditor.Infrastructure;
using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    public class SkyActivePokemonViewModel : ViewModel
    {
        private static readonly List<ListItem> SkyLocationOptions =
            Lists.SkyLocations.Select(l => new ListItem(l.Value, l.Key.ToString())).ToList();

        public SkyActivePokemonViewModel() : this(new SkyActivePokemon { IsValid = true, RosterNumber = -1 })
        {
        }

        public SkyActivePokemonViewModel(SkyActivePokemon pokemon)
        {
            _name = pokemon.Name;
            _id = new ExplorersPokemonIdViewModel(pokemon.ID);
            this.RosterNumber = pokemon.RosterNumber;
            _level = pokemon.Level;
            _currentHP = pokemon.CurrentHP;
            _maxHP = pokemon.MaxHP;
            _attack = pokemon.Attack;
            _defense = pokemon.Defense;
            _spAttack = pokemon.SpAttack;
            _spDefense = pokemon.SpDefense;
            _exp = pokemon.Exp;
            _iq = pokemon.IQ;
            _tactic = pokemon.Tactic;
            _metAt = pokemon.MetAt.ToString();
            _metFloor = pokemon.MetFloor;
            _attack1 = new ExplorersActiveAttackViewModel(pokemon.Attack1);
            _attack2 = new ExplorersActiveAttackViewModel(pokemon.Attack2);
            _attack3 = new ExplorersActiveAttackViewModel(pokemon.Attack3);
            _attack4 = new ExplorersActiveAttackViewModel(pokemon.Attack4);
            _iqMap = BitBlock.FormatBitBlock(pokemon.IQMap, 69);
            _isValid = pokemon.IsValid;
            this.Unk1 = BitBlock.FormatBitBlock(pokemon.Unk1, 4);
            this.Unk2 = pokemon.Unk2;
            this.Unk3 = BitBlock.FormatBitBlock(pokemon.Unk3, 22);
            this.Unk4 = BitBlock.FormatBitBlock(pokemon.Unk4, 105);
            this.Unk5 = BitBlock.FormatBitBlock(pokemon.Unk5, 15);

            SubscribeNested(_id);
            SubscribeNested(_attack1);
            SubscribeNested(_attack2);
            SubscribeNested(_attack3);
            SubscribeNested(_attack4);
        }

        private SkyStoredPokemonViewModel? linkedStoredPokemon;
        internal bool IsSyncing { get; set; }

        internal void LinkStoredPokemon(SkyStoredPokemonViewModel storedPokemon)
        {
            this.linkedStoredPokemon = storedPokemon;
        }

        private void SubscribeNested(ViewModel nested)
        {
            nested.PropertyChanged += (_, _) => SyncToStoredPokemon();
        }

        private void SyncToStoredPokemon()
        {
            if (IsSyncing || linkedStoredPokemon == null)
            {
                return;
            }

            PokemonSyncHelper.SyncActiveToStored(this, linkedStoredPokemon);
        }

        private void SetSharedProperty<T>(ref T field, T value, string propertyName)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return;
            }

            field = value;
            RaisePropertyChanged(propertyName);
            SyncToStoredPokemon();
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
                IQMap = BitBlock.ParseBitBlock(this.IQMap, 69),
                IsValid = this.IsValid,
                Unk1 = BitBlock.ParseBitBlock(this.Unk1, 4),
                Unk2 = this.Unk2,
                Unk3 = BitBlock.ParseBitBlock(this.Unk3, 22),
                Unk4 = BitBlock.ParseBitBlock(this.Unk4, 105),
                Unk5 = BitBlock.ParseBitBlock(this.Unk5, 15)
            };
        }

        [Display(Name = "Name")]
        public string Name
        {
            get => _name;
            set => SetSharedProperty(ref _name, value, nameof(Name));
        }
        private string _name;

        [Display(Name = "Pokemon")]
        public ExplorersPokemonIdViewModel ID
        {
            get => _id;
            set
            {
                if (_id == value) return;
                _id = value;
                SubscribeNested(_id);
                RaisePropertyChanged(nameof(ID));
                SyncToStoredPokemon();
            }
        }
        private ExplorersPokemonIdViewModel _id;

        [Display(Name = "Roster Number")]
        public int RosterNumber { get; set; }

        [Display(Name = "Level")]
        public int Level
        {
            get => _level;
            set => SetSharedProperty(ref _level, value, nameof(Level));
        }
        private int _level;

        [Display(Name = "Current HP")]
        public int CurrentHP
        {
            get => _currentHP;
            set
            {
                if (_currentHP == value) return;
                _currentHP = value;
                RaisePropertyChanged(nameof(CurrentHP));
            }
        }
        private int _currentHP;

        [Display(Name = "Max HP")]
        public int MaxHP
        {
            get => _maxHP;
            set => SetSharedProperty(ref _maxHP, value, nameof(MaxHP));
        }
        private int _maxHP;

        [Display(Name = "Attack")]
        public int Attack
        {
            get => _attack;
            set => SetSharedProperty(ref _attack, value, nameof(Attack));
        }
        private int _attack;

        [Display(Name = "Defense")]
        public int Defense
        {
            get => _defense;
            set => SetSharedProperty(ref _defense, value, nameof(Defense));
        }
        private int _defense;

        [Display(Name = "Sp. Attack")]
        public int SpAttack
        {
            get => _spAttack;
            set => SetSharedProperty(ref _spAttack, value, nameof(SpAttack));
        }
        private int _spAttack;

        [Display(Name = "Sp. Defense")]
        public int SpDefense
        {
            get => _spDefense;
            set => SetSharedProperty(ref _spDefense, value, nameof(SpDefense));
        }
        private int _spDefense;

        [Display(Name = "Exp")]
        public int Exp
        {
            get => _exp;
            set => SetSharedProperty(ref _exp, value, nameof(Exp));
        }
        private int _exp;

        [Display(Name = "IQ")]
        public int IQ
        {
            get => _iq;
            set => SetSharedProperty(ref _iq, value, nameof(IQ));
        }
        private int _iq;

        [Display(Name = "Tactic")]
        public int Tactic
        {
            get => _tactic;
            set => SetSharedProperty(ref _tactic, value, nameof(Tactic));
        }
        private int _tactic;

        [Display(Name = "Met At")]
        public string MetAt
        {
            get => _metAt;
            set => SetSharedProperty(ref _metAt, value, nameof(MetAt));
        }
        private string _metAt;

        [Display(Name = "Met Floor")]
        public int MetFloor
        {
            get => _metFloor;
            set => SetSharedProperty(ref _metFloor, value, nameof(MetFloor));
        }
        private int _metFloor;

        [Display(Name = "Attack 1")]
        public ExplorersActiveAttackViewModel Attack1
        {
            get => _attack1;
            set
            {
                if (_attack1 == value) return;
                _attack1 = value;
                SubscribeNested(_attack1);
                RaisePropertyChanged(nameof(Attack1));
                SyncToStoredPokemon();
            }
        }
        private ExplorersActiveAttackViewModel _attack1;

        [Display(Name = "Attack 2")]
        public ExplorersActiveAttackViewModel Attack2
        {
            get => _attack2;
            set
            {
                if (_attack2 == value) return;
                _attack2 = value;
                SubscribeNested(_attack2);
                RaisePropertyChanged(nameof(Attack2));
                SyncToStoredPokemon();
            }
        }
        private ExplorersActiveAttackViewModel _attack2;

        [Display(Name = "Attack 3")]
        public ExplorersActiveAttackViewModel Attack3
        {
            get => _attack3;
            set
            {
                if (_attack3 == value) return;
                _attack3 = value;
                SubscribeNested(_attack3);
                RaisePropertyChanged(nameof(Attack3));
                SyncToStoredPokemon();
            }
        }
        private ExplorersActiveAttackViewModel _attack3;

        [Display(Name = "Attack 4")]
        public ExplorersActiveAttackViewModel Attack4
        {
            get => _attack4;
            set
            {
                if (_attack4 == value) return;
                _attack4 = value;
                SubscribeNested(_attack4);
                RaisePropertyChanged(nameof(Attack4));
                SyncToStoredPokemon();
            }
        }
        private ExplorersActiveAttackViewModel _attack4;

        [Display(Name = "IQ Map")]
        public string IQMap
        {
            get => _iqMap;
            set => SetSharedProperty(ref _iqMap, value, nameof(IQMap));
        }
        private string _iqMap;

        [Display(Name = "Is Valid")]
        public bool IsValid
        {
            get => _isValid;
            set => SetSharedProperty(ref _isValid, value, nameof(IsValid));
        }
        private bool _isValid;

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
            yield return new CustomFormFieldDefinition(() => Name, nameof(SkyActivePokemonViewModel));
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => Name);
            yield return new CustomFormFieldDefinition(() => ID, nameof(ExplorersPokemonIdViewModel));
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
            yield return new CustomFormFieldDefinition(() => Attack1, nameof(ExplorersActiveAttackViewModel));
            yield return new CustomFormFieldDefinition(() => Attack2, nameof(ExplorersActiveAttackViewModel));
            yield return new CustomFormFieldDefinition(() => Attack3, nameof(ExplorersActiveAttackViewModel));
            yield return new CustomFormFieldDefinition(() => Attack4, nameof(ExplorersActiveAttackViewModel));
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
