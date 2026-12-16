using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Explorers.Structures;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class BgpFileType : BinaryFileTypeBase<Bgp>
    {
        public override string Name => "Explorers Background Image (BGP)";
        public override List<string> FileExtensions { get; } = ["bgp"];

        public override Task<bool> CanLoad(BinaryFile file) => Bgp.IsOfType(file);

        public override async Task<Bgp> Load(BinaryFile file)
        {
            return await Bgp.OpenFile(file).ConfigureAwait(false);
        }

        public override Task<BinaryFile> SaveAsNew(Bgp file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToBytes()));
        }
    }
}
