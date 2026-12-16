using SkyEditor.Core;
using SkyEditor.Core.FileTypes;
using SkyEditor.DsRomPatcher.FileTypes;

namespace SkyEditor.DsRomPatcher
{
    public class DsRomPatcherModule : SkyEditorModule
    {
        public override IEnumerable<IFileType> FileTypes { get; } =
        [
            new ModFileType(),
            new XdeltaFileType()
        ];
    }
}
