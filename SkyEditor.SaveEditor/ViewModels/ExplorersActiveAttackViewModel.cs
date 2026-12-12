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
    public class ExplorersActiveAttackViewModel : ViewModel
    {
        private static readonly List<ListItem> ExplorersMoveOptions =
            Lists.ExplorersMoves.Select(m => new ListItem(m.Value, m.Key.ToString())).ToList();

        public ExplorersActiveAttackViewModel() : this(new ExplorersActiveAttack())
        {
        }

        public ExplorersActiveAttackViewModel(ExplorersActiveAttack attack)
        {
            _moveId = attack.ID.ToString();
            _pp = attack.PP;
            _powerBoost = attack.PowerBoost;
            _isValid = attack.IsValid;
            _isLinked = attack.IsLinked;
            _isSwitched = attack.IsSwitched;
            _isSet = attack.IsSet;
            _isSealed = attack.IsSealed;
        }

        public ExplorersActiveAttack ToModel()
        {
            return new ExplorersActiveAttack
            {
                ID = int.TryParse(this.MoveId, out var id) ? id : 0,
                PP = this.PP,
                PowerBoost = this.PowerBoost,
                IsValid = this.IsValid,
                IsLinked = this.IsLinked,
                IsSwitched = this.IsSwitched,
                IsSet = this.IsSet,
                IsSealed = this.IsSealed
            };
        }

        [Display(Name = "Move")]
        public string MoveId
        {
            get => _moveId;
            set
            {
                if (_moveId == value) return;
                _moveId = value;
                RaisePropertyChanged(nameof(MoveId));
            }
        }
        private string _moveId;

        [Display(Name = "PP")]
        public int PP
        {
            get => _pp;
            set
            {
                if (_pp == value) return;
                _pp = value;
                RaisePropertyChanged(nameof(PP));
            }
        }
        private int _pp;

        [Display(Name = "Power Boost")]
        public int PowerBoost
        {
            get => _powerBoost;
            set
            {
                if (_powerBoost == value) return;
                _powerBoost = value;
                RaisePropertyChanged(nameof(PowerBoost));
            }
        }
        private int _powerBoost;

        [Display(Name = "Is Valid")]
        public bool IsValid
        {
            get => _isValid;
            set
            {
                if (_isValid == value) return;
                _isValid = value;
                RaisePropertyChanged(nameof(IsValid));
            }
        }
        private bool _isValid;

        [Display(Name = "Is Linked")]
        public bool IsLinked
        {
            get => _isLinked;
            set
            {
                if (_isLinked == value) return;
                _isLinked = value;
                RaisePropertyChanged(nameof(IsLinked));
            }
        }
        private bool _isLinked;

        [Display(Name = "Is Switched")]
        public bool IsSwitched
        {
            get => _isSwitched;
            set
            {
                if (_isSwitched == value) return;
                _isSwitched = value;
                RaisePropertyChanged(nameof(IsSwitched));
            }
        }
        private bool _isSwitched;

        [Display(Name = "Is Set")]
        public bool IsSet
        {
            get => _isSet;
            set
            {
                if (_isSet == value) return;
                _isSet = value;
                RaisePropertyChanged(nameof(IsSet));
            }
        }
        private bool _isSet;

        [Display(Name = "Is Sealed")]
        public bool IsSealed
        {
            get => _isSealed;
            set
            {
                if (_isSealed == value) return;
                _isSealed = value;
                RaisePropertyChanged(nameof(IsSealed));
            }
        }
        private bool _isSealed;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new SingleSelectDropDownFormFieldDefinition(() => MoveId, ExplorersMoveOptions);
            yield return FormField(() => PP);
            yield return FormField(() => PowerBoost);
            yield return FormField(() => IsValid);
            yield return FormField(() => IsLinked);
            yield return FormField(() => IsSwitched);
            yield return FormField(() => IsSet);
            yield return FormField(() => IsSealed);
        }
    }
}
