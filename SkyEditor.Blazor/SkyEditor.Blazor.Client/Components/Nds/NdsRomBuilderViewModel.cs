using SkyEditor.Core;

namespace SkyEditor.Blazor.Client.Components.Nds
{
    public class NdsRomBuilderViewModel
    {
        public NdsRomBuilderViewModel(EditorViewModel editor)
        {
            Editor = editor ?? throw new ArgumentNullException(nameof(editor));
        }

        public string Name { get; set; } = "NDS ROM Builder";

        public EditorViewModel Editor { get; }
    }
}
