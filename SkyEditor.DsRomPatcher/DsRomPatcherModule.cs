using SkyEditor.Core;
using SkyEditor.Core.FileTypes;
using SkyEditor.Core.MenuItems;
using SkyEditor.DsRomPatcher.FileTypes;
using SkyEditor.DsRomPatcher.MenuItems;

namespace SkyEditor.DsRomPatcher
{
    public class DsRomPatcherModule : SkyEditorModule
    {
        public DsRomPatcherModule(SkyEditorOptions? options = null)
        {
            FileTypes = options?.DeveloperMode == true
                ? [new ModFileType(), new XdeltaFileType()]
                : [];
            MenuItems = options?.DeveloperMode == true
                ? [new DsPatchCreatorMenuItem()]
                : [];
        }

        public override IEnumerable<IFileType> FileTypes { get; }
        public override IEnumerable<IEditorMenuItem> MenuItems { get; }
    }
}
