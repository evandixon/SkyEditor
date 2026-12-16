using SkyEditor.Core.MenuItems;
using SkyEditor.RomEditor.ViewModels;

namespace SkyEditor.RomEditor.MenuItems
{
    public class ExtractRomMenuItem : EditorMenuItemBase
    {
        public override string Text => "Extract ROM";
        public override string? Icon => "folder_zip";
        public override IReadOnlyList<string> ParentPath { get; } = ["Utilities"];

        public override bool IsVisible(object? activeViewModel)
        {
            return activeViewModel is IUnpackableRomViewModel;
        }

        public override async Task OnClickAsync(MenuItemContext context)
        {
            if (context.ViewModel is not IUnpackableRomViewModel romViewModel || context.InteractionService == null)
            {
                return;
            }

            if (!context.InteractionService.SupportsFolderPicker)
            {
                await context.InteractionService.ShowMessageAsync(
                    "Extract ROM",
                    "Extracting a ROM to a folder is only supported in Electron mode.");
                return;
            }

            var directory = await context.InteractionService.PickFolderAsync("Select destination folder for extracted ROM");
            if (string.IsNullOrEmpty(directory))
            {
                return;
            }

            await context.InteractionService.RunWithProgressAsync(
                "Extracting ROM",
                $"Extracting ROM to '{directory}'...",
                token => romViewModel.Unpack(directory, token));
        }
    }
}
