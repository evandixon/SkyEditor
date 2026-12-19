using SkyEditor.Core;

namespace SkyEditor.Blazor.Client.Services
{
    public class WebUserSettingsService : IUserSettingsService
    {
        private readonly SkyEditorOptions options;

        public WebUserSettingsService(SkyEditorOptions options)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));
        }

        public event Action<SkyEditorOptions>? SettingsSaved
        {
            add { }
            remove { }
        }

        public bool CanEditUserSettings => false;

        public SkyEditorOptions LoadUserSettings()
        {
            return new SkyEditorOptions
            {
                DeveloperMode = options.DeveloperMode,
                Theme = options.Theme
            };
        }

        public Task SaveUserSettingsAsync(SkyEditorOptions options)
        {
            throw new NotSupportedException("User settings overrides are only supported in Electron mode.");
        }
    }
}
