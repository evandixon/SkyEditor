using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class FlowDataFileType : BinaryFileTypeBase<FlowDataViewModel>
    {
        public override string Name => "PSMD Flow Data";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override async Task<FlowDataViewModel> Load(BinaryFile file)
        {
            return new FlowDataViewModel(await FlowData.OpenFile(file).ConfigureAwait(false));
        }
    }
}
