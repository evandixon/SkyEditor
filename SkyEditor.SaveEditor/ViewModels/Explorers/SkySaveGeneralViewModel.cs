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
    public class SkySaveGeneralViewModel : SectionViewModel
    {
        public SkySaveGeneralViewModel(SkySave model)
        {
            this.TeamName = model.TeamName;
            this.HeldMoney = model.HeldMoney;
            this.SpEpisodeHeldMoney = model.SpEpisodeHeldMoney;
            this.StoredMoney = model.StoredMoney;
            this.NumberOfAdventures = model.NumberOfAdventures;
            this.ExplorerRankPoints = model.ExplorerRankPoints;
        }

        public override string? HeaderName => "skysaveviewmodel_general";

        public void UpdateModel(SkySave model)
        {
            model.TeamName = this.TeamName;
            model.HeldMoney = this.HeldMoney;
            model.SpEpisodeHeldMoney= this.SpEpisodeHeldMoney;
            model.StoredMoney = this.StoredMoney;
            model.NumberOfAdventures = this.NumberOfAdventures;
            model.ExplorerRankPoints = this.ExplorerRankPoints;
        }

        public string TabName => "skysaveviewmodel_general";

        [Display(Name = "Team Name")]
        public string TeamName { get; set; }

        [Display(Name = "Held Money")]
        public int HeldMoney { get; set; }

        [Display(Name = "Sp. Episode Held Money")]
        public int SpEpisodeHeldMoney { get; set; }

        [Display(Name = "Stored Money")]
        public int StoredMoney { get; set; }

        [Display(Name = "Adventures")]
        public int NumberOfAdventures { get; set; }

        [Display(Name = "Rank Points")]
        public int ExplorerRankPoints { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => TeamName);
            yield return FormField(() => HeldMoney);
            yield return FormField(() => SpEpisodeHeldMoney);
            yield return FormField(() => StoredMoney);
            yield return FormField(() => NumberOfAdventures);
            yield return FormField(() => ExplorerRankPoints);
        }
    }
}
