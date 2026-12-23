using System;
using System.Linq;
using System.Threading.Tasks;
using SkyEditor.Core.FileTypes;
using SkyEditor.Core.ViewModels;

namespace SkyEditor.Core.MenuItems
{
    public class SettingsMenuItem : EditorMenuItemBase
    {
        private readonly IUserSettingsService userSettingsService;

        public SettingsMenuItem(IUserSettingsService userSettingsService)
        {
            this.userSettingsService = userSettingsService ?? throw new ArgumentNullException(nameof(userSettingsService));
        }

        public override string Text => "Settings";
        public override string? Icon => "tune";

        public override bool IsVisible(object? activeViewModel) => userSettingsService.CanEditUserSettings;

        public override Task OnClickAsync(MenuItemContext context)
        {
            if (!userSettingsService.CanEditUserSettings || context.Editor == null)
            {
                return Task.CompletedTask;
            }

            if (context.Editor.OpenFiles.Any(f => f.File is SettingsViewModel))
            {
                return Task.CompletedTask;
            }

            var viewModel = new SettingsViewModel(userSettingsService.LoadUserSettings());
            var fileViewModel = context.Editor.OpenCustom("Settings", viewModel, new SettingsFileType(userSettingsService));
            fileViewModel.Filename = "usersettings.json";
            return Task.CompletedTask;
        }
    }
}
