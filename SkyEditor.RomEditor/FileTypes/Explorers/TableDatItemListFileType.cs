using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class TableDatItemListFileType : BinaryFileTypeBase<TableDatItemListViewModel>
    {
        public override string Name => "Explorers TableDat Item List";
        public override List<string> FileExtensions { get; } = ["dat"];

        public override async Task<TableDatItemListViewModel> Load(BinaryFile file)
        {
            return new TableDatItemListViewModel(await TableDatItemList.OpenFile(file).ConfigureAwait(false));
        }

        public override async Task<BinaryFile> SaveAsNew(TableDatItemListViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return await SaveUsingTempFileSystemAsync((dest, fs) => file.ToModel().Save(dest, fs)).ConfigureAwait(false);
        }
    }
}
