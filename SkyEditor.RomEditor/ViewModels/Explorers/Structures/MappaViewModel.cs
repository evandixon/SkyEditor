using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class MappaViewModel : ViewModel
    {
        public MappaViewModel(Mappa model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Dungeons = model.Dungeons.Select((d, idx) => new DungeonSummaryViewModel
            {
                DungeonIndex = idx,
                FloorCount = d.Floors.Count
            }).ToList();
        }

        private readonly Mappa model;
        public List<DungeonSummaryViewModel> Dungeons { get; }

        public Mappa ToModel() => model;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Dungeons);
        }

        public class DungeonSummaryViewModel : ViewModel
        {
            [Display(Name = "Dungeon Index")] public int DungeonIndex { get; set; }
            [Display(Name = "Floor Count")] public int FloorCount { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => DungeonIndex);
                yield return FormField(() => FloorCount);
            }
        }
    }
}
