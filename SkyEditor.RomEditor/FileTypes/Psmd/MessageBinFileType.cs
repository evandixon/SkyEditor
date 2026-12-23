using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class MessageBinFileType : BinaryFileTypeBase<MessageBinViewModel>
    {
        public override string Name => "PSMD/GTI Message Bin";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => MessageBin.IsOfType(file);

        public override async Task<MessageBinViewModel> Load(BinaryFile file)
        {
            return new MessageBinViewModel(await MessageBin.OpenFile(file).ConfigureAwait(false));
        }

        public override Task<BinaryFile> SaveAsNew(MessageBinViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().ToByteArray()));
        }
    }
}
