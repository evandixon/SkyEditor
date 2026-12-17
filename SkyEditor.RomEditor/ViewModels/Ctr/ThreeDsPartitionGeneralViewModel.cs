using Mimeo.DynamicUI;
using SkyEditor.CtrToolkit.Ctr;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Ctr
{
    public class ThreeDsPartitionGeneralViewModel : SectionViewModel
    {
        public ThreeDsPartitionGeneralViewModel(NcchPartition? partition)
        {
            PlainRegion = partition?.PlainRegion ?? string.Empty;
        }

        public override string? HeaderName => "General";

        [Display(Name = "Plain Region")]
        [ReadOnly(true)]
        public string PlainRegion { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => PlainRegion);
        }
    }
}
