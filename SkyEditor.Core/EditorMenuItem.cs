using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkyEditor.Core
{
    public class MenuItemContext
    {
        public object? ViewModel { get; init; }
        public EditorViewModel? Editor { get; init; }
        public IEditorInteractionService? InteractionService { get; init; }
    }

    public class EditorMenuItem
    {
        public required string Text { get; set; }
        public string? Icon { get; set; }
        public IReadOnlyList<string> ParentPath { get; set; } = [];
        public Func<object?, bool>? IsVisibleDelegate { get; set; }
        public Func<MenuItemContext, Task>? ClickDelegate { get; set; }

        public virtual bool IsVisible(object? activeViewModel)
        {
            return IsVisibleDelegate?.Invoke(activeViewModel) ?? true;
        }

        public virtual Task OnClickAsync(MenuItemContext context)
        {
            return ClickDelegate?.Invoke(context) ?? Task.CompletedTask;
        }
    }

    public class EditorMenuNode
    {
        public required string Text { get; set; }
        public string? Icon { get; set; }
        public EditorMenuItem? MenuItem { get; set; }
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
