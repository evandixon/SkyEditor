using SkyEditor.Core.FileTypes;
using SkyEditor.Core.MenuItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.Core
{
    public abstract class SkyEditorModule
    {
        public abstract IEnumerable<IFileType> FileTypes { get; }
        public virtual IEnumerable<IEditorMenuItem> MenuItems => [];
    }
}
