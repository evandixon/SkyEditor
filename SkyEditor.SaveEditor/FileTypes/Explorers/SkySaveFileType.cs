using SkyEditor.Core.FileTypes;
using SkyEditor.IO.Binary;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using SkyEditor.SaveEditor.ViewModels.Explorers;
using SkyEditor.Utilities.AsyncFor;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.FileTypes.Explorers
{
    public class SkySaveFileType : FileTypeBase<SkySaveViewModel>
    {
        public override string Name => "Explorers of Sky Save File";
        public override List<string> FileExtensions { get; } = ["sav"];
        public override List<string> FileMimeTypes { get; } = ["application/x-skyeditor-skysave"];

        public override bool ShouldConfirmClose(SkySaveViewModel file)
        {
            // TODO: Detect dirty state from the view model later
            return true;
        }

        public override Task<bool> CanLoad(BinaryFile file)
        {
            return SkySave.IsOfType(file);
        }

        public override Task<SkySaveViewModel> Load(BinaryFile file)
        {
            return Task.FromResult(new SkySaveViewModel(new SkySave(file)));
        }

        public override Task<BinaryFile> SaveAsNew(SkySaveViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return file.ToModel().ToBinary();
        }
    }
}
