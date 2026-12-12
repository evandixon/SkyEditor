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
    public class ExplorersAttackViewModel : ViewModel
    {
        private static readonly List<ListItem> ExplorersMoveOptions =
            Lists.ExplorersMoves.Select(m => new ListItem(m.Value, m.Key.ToString())).ToList();

        public ExplorersAttackViewModel() : this(new ExplorersAttack())
        {
        }

        public ExplorersAttackViewModel(ExplorersAttack attack)
        {
            this.MoveId = attack.ID.ToString();
            this.PowerBoost = attack.PowerBoost;
            this.IsValid = attack.IsValid;
            this.IsLinked = attack.IsLinked;
            this.IsSwitched = attack.IsSwitched;
            this.IsSet = attack.IsSet;
        }

        public ExplorersAttack ToModel()
        {
            return new ExplorersAttack
            {
                ID = int.TryParse(this.MoveId, out var id) ? id : 0,
                PowerBoost = this.PowerBoost,
                IsValid = this.IsValid,
                IsLinked = this.IsLinked,
                IsSwitched = this.IsSwitched,
                IsSet = this.IsSet
            };
        }

        [Display(Name = "Move")]
        public string MoveId { get; set; }

        [Display(Name = "Power Boost")]
        public int PowerBoost { get; set; }

        [Display(Name = "Is Valid")]
        public bool IsValid { get; set; }

        [Display(Name = "Is Linked")]
        public bool IsLinked { get; set; }

        [Display(Name = "Is Switched")]
        public bool IsSwitched { get; set; }

        [Display(Name = "Is Set")]
        public bool IsSet { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new SingleSelectDropDownFormFieldDefinition(() => MoveId, ExplorersMoveOptions);
            yield return FormField(() => PowerBoost);
            yield return FormField(() => IsValid);
            yield return FormField(() => IsLinked);
            yield return FormField(() => IsSwitched);
            yield return FormField(() => IsSet);
        }
    }
}
