using SkyEditor.Core.FileTypes;
using SkyEditor.IO.Binary;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using SkyEditor.SaveEditor.ViewModels.Rescue;
using SkyEditor.Utilities.AsyncFor;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.FileTypes.Rescue
{
    public class RBSaveEuFileType : FileTypeBase<RBSaveViewModel>
    {
        public override string Name => "Red/Blue Rescue Team Save File (EU)";
        public override List<string> FileExtensions { get; } = ["sav"];
        public override List<string> FileMimeTypes { get; } = ["application/x-skyeditor-rbsave-eu"];

        public override bool ShouldConfirmClose(RBSaveViewModel file)
        {
            // TODO: Detect dirty state from the view model later
            return true;
        }

        public override Task<bool> CanLoad(BinaryFile file)
        {
            return RBSaveEU.IsOfType(file);
        }

        public override Task<RBSaveViewModel> Load(BinaryFile file)
        {
            return Task.FromResult(new RBSaveViewModel(new RBSaveEU(file)));
        }

        public override Task<BinaryFile> SaveAsNew(RBSaveViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return file.ToModel().ToBinary();
        }
    }
}
