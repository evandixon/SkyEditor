using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Domain.Gti.Structures;
using SkyEditor.RomEditor.ViewModels.Gti;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Gti
{
    public class CodeBinGtiUSFileType : BinaryFileTypeBase<CodeBinGtiUSViewModel>
    {
        public override string Name => "GTI code.bin (US)";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override async Task<CodeBinGtiUSViewModel> Load(BinaryFile file)
        {
            return new CodeBinGtiUSViewModel(
                new CodeBinGtiUS(new BinaryFile(await ReadAllBytesAsync(file).ConfigureAwait(false))));
        }

        public override async Task<BinaryFile> SaveAsNew(CodeBinGtiUSViewModel file, ProgressReportToken? progressReportToken = null)
        {
            var model = await file.ApplyToModelAsync().ConfigureAwait(false);
            return await SaveUsingTempFileSystemAsync((dest, fs) => model.Save(dest, fs)).ConfigureAwait(false);
        }
    }
}
