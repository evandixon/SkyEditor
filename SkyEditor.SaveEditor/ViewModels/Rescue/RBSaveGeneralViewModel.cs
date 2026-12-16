using SkyEditor.SaveEditor.Infrastructure;
using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Rescue
{
    public class RBSaveGeneralViewModel : SectionViewModel
    {
        private static readonly List<ListItem> RBBaseTypeOptions =
            Lists.RBBaseTypes.Select(b => new ListItem(b.Value, b.Key.ToString())).ToList();

        public RBSaveGeneralViewModel(RBSave model)
        {
            this.TeamName = model.TeamName;
            this.HeldMoney = model.HeldMoney;
            this.StoredMoney = model.StoredMoney;
            this.RescueTeamPoints = model.RescueTeamPoints;
            this.BaseType = model.BaseType.ToString();
        }

        public override string? HeaderName => "rbsaveviewmodel_general";

        public void UpdateModel(RBSave model)
        {
            model.TeamName = this.TeamName;
            model.HeldMoney = this.HeldMoney;
            model.StoredMoney = this.StoredMoney;
            model.RescueTeamPoints = this.RescueTeamPoints;
            model.BaseType = int.TryParse(this.BaseType, out var baseType) ? baseType : 0;
        }

        [Display(Name = "Team Name")]
        public string TeamName { get; set; }

        [Display(Name = "Held Money")]
        public int HeldMoney { get; set; }

        [Display(Name = "Stored Money")]
        public int StoredMoney { get; set; }

        [Display(Name = "Rescue Points")]
        public int RescueTeamPoints { get; set; }

        [Display(Name = "Base Type")]
        public string BaseType { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => TeamName);
            yield return FormField(() => HeldMoney);
            yield return FormField(() => StoredMoney);
            yield return FormField(() => RescueTeamPoints);
            yield return new SingleSelectDropDownFormFieldDefinition(() => BaseType, RBBaseTypeOptions);
        }
    }
}
