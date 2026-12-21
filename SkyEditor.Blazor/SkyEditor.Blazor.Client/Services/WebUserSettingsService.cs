using System.Text.Json;
using Microsoft.JSInterop;
using SkyEditor.Core;

namespace SkyEditor.Blazor.Client.Services
{
    public class WebUserSettingsService : IUserSettingsService
    {
        private const string StorageKey = "skyEditor.userSettings";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly SkyEditorOptions options;
        private readonly IJSRuntime js;

        public WebUserSettingsService(SkyEditorOptions options, IJSRuntime js)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));
            this.js = js ?? throw new ArgumentNullException(nameof(js));
        }

        public event Action<SkyEditorOptions>? SettingsSaved;

        public bool CanEditUserSettings => true;

        public async Task InitializeAsync()
        {
            var json = await js.TryInvokeAsync<string?>("localStorageInterop.getItem", StorageKey);
            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    var loaded = JsonSerializer.Deserialize<SkyEditorOptions>(json, JsonOptions);
                    if (loaded != null)
                    {
                        options.DeveloperMode = loaded.DeveloperMode;
                        options.Theme = loaded.Theme;
                    }
                }
                catch (JsonException)
                {
                    // Ignore invalid stored settings.
                }
            }
        }

        public SkyEditorOptions LoadUserSettings()
        {
            return new SkyEditorOptions
            {
                DeveloperMode = options.DeveloperMode,
                Theme = options.Theme
            };
        }

        public async Task SaveUserSettingsAsync(SkyEditorOptions newOptions)
        {
            ArgumentNullException.ThrowIfNull(newOptions);

            options.DeveloperMode = newOptions.DeveloperMode;
            options.Theme = newOptions.Theme;

            var json = JsonSerializer.Serialize(options, JsonOptions);
            await js.TryInvokeVoidAsync("localStorageInterop.setItem", StorageKey, json);

            SettingsSaved?.Invoke(LoadUserSettings());
        }
    }
}
