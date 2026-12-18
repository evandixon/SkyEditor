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

        public bool CanEditUserSettings => false;

        public SkyEditorOptions LoadUserSettings()
        {
            return new SkyEditorOptions
            {
                DeveloperMode = options.DeveloperMode
            };
        }

        public Task SaveUserSettingsAsync(SkyEditorOptions options)
        {
            throw new NotSupportedException("User settings overrides are only supported in Electron mode.");
        }
    }
}
