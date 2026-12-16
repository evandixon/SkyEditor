using System.Collections.Generic;

namespace SkyEditor.Core.MenuItems
{
    public class EditorMenuNode
    {
        public required string Text { get; set; }
        public string? Icon { get; set; }
        public IEditorMenuItem? MenuItem { get; set; }
        public List<EditorMenuNode> Children { get; } = [];

        public bool IsVisible(object? activeViewModel)
        {
            if (Children.Count > 0)
            {
                var anyChildVisible = false;
                foreach (var child in Children)
                {
                    if (child.IsVisible(activeViewModel))
                    {
                        anyChildVisible = true;
                        break;
                    }
                }

                if (!anyChildVisible)
                {
                    return false;
                }

                return MenuItem?.IsVisible(activeViewModel) ?? true;
            }

            return MenuItem?.IsVisible(activeViewModel) ?? false;
        }
    }
}
