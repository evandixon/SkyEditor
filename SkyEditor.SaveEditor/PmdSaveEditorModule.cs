using SkyEditor.Core;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using SkyEditor.SaveEditor.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
                CanLoadDelegate = file => SkySave.IsOfType(file),
                LoadDelegate = file => Task.FromResult<object>(new SkySaveViewModel(new SkySave(file))),
                SaveAsNewDelegate = file => (file as SkySaveViewModel)?.ToModel().ToBinary() ?? throw new ArgumentException("File must be SkySaveViewModel")
            }
        };
    }
}
