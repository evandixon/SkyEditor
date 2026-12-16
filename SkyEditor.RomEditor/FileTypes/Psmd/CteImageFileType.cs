using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class CteImageFileType : BinaryFileTypeBase<CteImageViewModel>
    {
        public override string Name => "PSMD CTE Image";
        public override List<string> FileExtensions { get; } = ["cte"];

        public override Task<bool> CanLoad(BinaryFile file) => CteImage.IsOfType(file);

        public override async Task<CteImageViewModel> Load(BinaryFile file)
        {
            return new CteImageViewModel(await CteImage.OpenFile(file).ConfigureAwait(false));
        }

        public override async Task<BinaryFile> SaveAsNew(CteImageViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return await SaveUsingTempFileSystemAsync((dest, fs) => file.ToModel().Save(dest, fs)).ConfigureAwait(false);
        }
    }
}
