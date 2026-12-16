using SkyEditor.Core.FileTypes;
using SkyEditor.IO.Binary;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using SkyEditor.SaveEditor.ViewModels.Explorers;
using SkyEditor.Utilities.AsyncFor;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.FileTypes.Explorers
{
    public class TDSaveFileType : FileTypeBase<TDSaveViewModel>
    {
        public override string Name => "Explorers of Time/Darkness Save File";
        public override List<string> FileExtensions { get; } = ["sav"];
        public override List<string> FileMimeTypes { get; } = ["application/x-skyeditor-tdsave"];

        public override bool ShouldConfirmClose(TDSaveViewModel file)
        {
            // TODO: Detect dirty state from the view model later
            return true;
        }

        public override Task<bool> CanLoad(BinaryFile file)
        {
            return TDSave.IsOfType(file);
        }

        public override Task<TDSaveViewModel> Load(BinaryFile file)
        {
            return Task.FromResult(new TDSaveViewModel(new TDSave(file)));
        }

        public override Task<BinaryFile> SaveAsNew(TDSaveViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return file.ToModel().ToBinary();
        }
    }
}
