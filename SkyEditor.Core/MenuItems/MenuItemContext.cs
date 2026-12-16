namespace SkyEditor.Core.MenuItems
{
    public class MenuItemContext
    {
        public object? ViewModel { get; init; }
        public EditorViewModel? Editor { get; init; }
        public IEditorInteractionService? InteractionService { get; init; }
    }
}
