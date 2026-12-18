using System;
using System.Collections.Generic;
using SkyEditor.Core.FileTypes;
using SkyEditor.Core.MenuItems;

namespace SkyEditor.Core
{
    public class SkyEditorCoreModule : SkyEditorModule
    {
        public SkyEditorCoreModule(IUserSettingsService userSettingsService)
        {
            ArgumentNullException.ThrowIfNull(userSettingsService);
            MenuItems = [new SettingsMenuItem(userSettingsService)];
        }

        public override IEnumerable<IFileType> FileTypes => [];

        public override IEnumerable<IEditorMenuItem> MenuItems { get; }
    }
}
