using SkyEditor.Core;
using SkyEditor.Core.FileTypes;
using SkyEditor.SaveEditor.FileTypes.Explorers;
using SkyEditor.SaveEditor.FileTypes.Rescue;
using System.Collections.Generic;

namespace SkyEditor.SaveEditor
{
    public class PmdSaveEditorModule : SkyEditorModule
    {
        public override IEnumerable<IFileType> FileTypes { get; } =
        [
            new SkySaveFileType(),
            new TDSaveFileType(),
            new RBSaveFileType(),
            new RBSaveEuFileType()
        ];
    }
}
