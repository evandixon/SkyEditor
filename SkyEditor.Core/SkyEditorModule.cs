using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.Core
{
    public abstract class SkyEditorModule
    {
        public abstract IEnumerable<FileType> FileTypes { get; }
        public virtual IEnumerable<EditorMenuItem> MenuItems => [];
    }
}
