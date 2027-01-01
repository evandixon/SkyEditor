using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class SsbFileType : BinaryFileTypeBase<SsbViewModel>
    {
        public override string Name => "Explorers Script (SSB)";
        public override List<string> FileExtensions { get; } = ["ssb"];

        public override Task<bool> CanLoad(BinaryFile file)
        {
            return Task.FromResult(Ssb.IsOfType(file.Filename));
        }

        public override async Task<SsbViewModel> Load(BinaryFile file)
        {
            return new SsbViewModel(await Ssb.OpenFile(file).ConfigureAwait(false));
        }

        public override Task<BinaryFile> SaveAsNew(SsbViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().ToByteArray()));
        }
    }
}
