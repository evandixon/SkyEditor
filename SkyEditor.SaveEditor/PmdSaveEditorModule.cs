using SkyEditor.SaveEditor.ViewModels.Explorers;
using SkyEditor.SaveEditor.ViewModels.Rescue;
using SkyEditor.Core;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using SkyEditor.SaveEditor.ViewModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor
{
    public class PmdSaveEditorModule : SkyEditorModule
    {
        public override IEnumerable<FileType> FileTypes { get; } = new[]
        {
            new FileType
            {
                Name = "Explorers of Sky Save File",
                FileExtensions = ["sav"],
                FileMimeTypes = ["application/x-skyeditor-skysave"],
                // TODO: Detect dirty state from the view model later
                ConfirmOnCloseDelegate = _ => true,
                CanLoadDelegate = file => SkySave.IsOfType(file),
                LoadDelegate = file => Task.FromResult<object>(new SkySaveViewModel(new SkySave(file))),
                SaveAsNewDelegate = (file, _) => (file as SkySaveViewModel)?.ToModel().ToBinary() ?? throw new ArgumentException("File must be SkySaveViewModel")
            },
            new FileType
            {
                Name = "Explorers of Time/Darkness Save File",
                FileExtensions = ["sav"],
                FileMimeTypes = ["application/x-skyeditor-tdsave"],
                // TODO: Detect dirty state from the view model later
                ConfirmOnCloseDelegate = _ => true,
                CanLoadDelegate = file => TDSave.IsOfType(file),
                LoadDelegate = file => Task.FromResult<object>(new TDSaveViewModel(new TDSave(file))),
                SaveAsNewDelegate = (file, _) => (file as TDSaveViewModel)?.ToModel().ToBinary() ?? throw new ArgumentException("File must be TDSaveViewModel")
            },
            new FileType
            {
                Name = "Red/Blue Rescue Team Save File",
                FileExtensions = ["sav"],
                FileMimeTypes = ["application/x-skyeditor-rbsave"],
                // TODO: Detect dirty state from the view model later
                ConfirmOnCloseDelegate = _ => true,
                CanLoadDelegate = file => RBSave.IsOfType(file),
                LoadDelegate = file => Task.FromResult<object>(new RBSaveViewModel(new RBSave(file))),
                SaveAsNewDelegate = (file, _) => (file as RBSaveViewModel)?.ToModel().ToBinary() ?? throw new ArgumentException("File must be RBSaveViewModel")
            },
            new FileType
            {
                Name = "Red/Blue Rescue Team Save File (EU)",
                FileExtensions = ["sav"],
                FileMimeTypes = ["application/x-skyeditor-rbsave-eu"],
                // TODO: Detect dirty state from the view model later
                ConfirmOnCloseDelegate = _ => true,
                CanLoadDelegate = file => RBSaveEU.IsOfType(file),
                LoadDelegate = file => Task.FromResult<object>(new RBSaveViewModel(new RBSaveEU(file))),
                SaveAsNewDelegate = (file, _) => (file as RBSaveViewModel)?.ToModel().ToBinary() ?? throw new ArgumentException("File must be RBSaveViewModel")
            }
        };
    }
}
