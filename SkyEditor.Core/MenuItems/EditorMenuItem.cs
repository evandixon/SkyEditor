using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkyEditor.Core.MenuItems
{
    public interface IEditorMenuItem
    {
        string Text { get; }
        string? Icon { get; }
        IReadOnlyList<string> ParentPath { get; }
        bool IsVisible(object? activeViewModel);
        Task OnClickAsync(MenuItemContext context);
    }

    public abstract class EditorMenuItemBase : IEditorMenuItem
    {
        public abstract string Text { get; }
        public virtual string? Icon => null;
        public virtual IReadOnlyList<string> ParentPath => [];

        public virtual bool IsVisible(object? activeViewModel) => true;

        public abstract Task OnClickAsync(MenuItemContext context);
    }
}
