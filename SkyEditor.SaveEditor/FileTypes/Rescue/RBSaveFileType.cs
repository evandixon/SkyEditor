using SkyEditor.Core.FileTypes;
using SkyEditor.IO.Binary;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using SkyEditor.SaveEditor.ViewModels.Rescue;
using SkyEditor.Utilities.AsyncFor;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.FileTypes.Rescue
{
    public class RBSaveFileType : FileTypeBase<RBSaveViewModel>
    {
        public override string Name => "Red/Blue Rescue Team Save File";
        public override List<string> FileExtensions { get; } = ["sav"];
        public override List<string> FileMimeTypes { get; } = ["application/x-skyeditor-rbsave"];

        public override bool ShouldConfirmClose(RBSaveViewModel file)
        {
            // TODO: Detect dirty state from the view model later
            return true;
        }

        public override Task<bool> CanLoad(BinaryFile file)
        {
            return RBSave.IsOfType(file);
        }

        public override Task<RBSaveViewModel> Load(BinaryFile file)
        {
            return Task.FromResult(new RBSaveViewModel(new RBSave(file)));
        }

        public override Task<BinaryFile> SaveAsNew(RBSaveViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return file.ToModel().ToBinary();
        }
    }
}
