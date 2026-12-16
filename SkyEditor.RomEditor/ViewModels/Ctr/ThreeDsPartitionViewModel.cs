using Mimeo.DynamicUI;
using SkyEditor.CtrToolkit.Ctr;

namespace SkyEditor.RomEditor.ViewModels.Ctr
{
    public class ThreeDsPartitionViewModel : SectionViewModel
    {
        private readonly int index;

        public ThreeDsPartitionViewModel(int index, NcchPartition partition)
        {
            this.index = index;
            General = new ThreeDsPartitionGeneralViewModel(partition);
            Header = new ThreeDsPartitionHeaderViewModel(partition?.Header);
            ExtendedHeader = new ThreeDsPartitionExHeaderViewModel(partition?.ExHeader);
            Tabs = [General, Header, ExtendedHeader];
        }

        public override string? HeaderName => $"Partition {index}";

        public override bool HideFieldNames => true;

        public ThreeDsPartitionGeneralViewModel General { get; }
        public ThreeDsPartitionHeaderViewModel Header { get; }
        public ThreeDsPartitionExHeaderViewModel ExtendedHeader { get; }

        public List<ViewModel> Tabs { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Top
            };
        }
    }
}
