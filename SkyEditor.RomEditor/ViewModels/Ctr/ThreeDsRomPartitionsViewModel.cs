using Mimeo.DynamicUI;
using SkyEditor.CtrToolkit.Ctr;

namespace SkyEditor.RomEditor.ViewModels.Ctr
{
    public class ThreeDsRomPartitionsViewModel : SectionViewModel
    {
        public ThreeDsRomPartitionsViewModel(NcchPartition[]? partitions)
        {
            PartitionTabs = [];
            if (partitions != null)
            {
                for (int i = 0; i < partitions.Length; i++)
                {
                    if (partitions[i] != null)
                    {
                        PartitionTabs.Add(new ThreeDsPartitionViewModel(i, partitions[i]));
                    }
                }
            }
        }

        public override string? HeaderName => "Partitions";

        public override bool HideFieldNames => true;

        public List<ViewModel> PartitionTabs { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => PartitionTabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }
    }
}
