using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.ViewModels
{
    public class SkySaveViewModel : ViewModel
    {
        public SkySaveViewModel(SkySave model)
        {
            this.model = model;

            this.General = new SkySaveGeneralViewModel(model);
        }

        private readonly SkySave model;

        public SkySaveGeneralViewModel General { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => General);
        }

        public class SkySaveGeneralViewModel : ViewModel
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

            public string TeamName { get; set; }
            public int HeldMoney { get; set; }
            public int SpEpisodeHeldMoney { get; set; }
            public int StoredMoney { get; set; }
            public int NumberOfAdventures { get; set; }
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
}
