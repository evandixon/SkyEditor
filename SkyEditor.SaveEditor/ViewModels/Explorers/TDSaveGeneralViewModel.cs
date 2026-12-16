using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    public class TDSaveGeneralViewModel : SectionViewModel
    {
        public TDSaveGeneralViewModel(TDSave model)
        {
            this.TeamName = model.TeamName;
        }

        public override string? HeaderName => "tdsaveviewmodel_general";

        public void UpdateModel(TDSave model)
        {
            model.TeamName = this.TeamName;
        }

        [Display(Name = "Team Name")]
        public string TeamName { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => TeamName);
        }
    }
}
