using System.Text.Json;
using Microsoft.JSInterop;
using SkyEditor.Core;

namespace SkyEditor.Blazor.Client.Services
{
    public class WebUserSettingsService : IUserSettingsService
    {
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
            try
            {
                var json = await js.InvokeAsync<string?>("userSettingsInterop.load");
                if (!string.IsNullOrWhiteSpace(json))
                {
                    var loaded = JsonSerializer.Deserialize<SkyEditorOptions>(json, JsonOptions);
                    if (loaded != null)
                    {
                        options.DeveloperMode = loaded.DeveloperMode;
                        options.Theme = loaded.Theme;
                    }
                }
            }
            catch (Exception ex) when (ex is JsonException or JSException or JSDisconnectedException or TaskCanceledException or InvalidOperationException)
            {
                // Ignore invalid stored settings or JS interop unavailability during prerender.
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
            try
            {
                await js.InvokeVoidAsync("userSettingsInterop.save", json);
            }
            catch (Exception ex) when (ex is JSException or JSDisconnectedException or TaskCanceledException)
            {
                // Ignore JS interop errors if the circuit is disconnected or cancelled.
            }

            SettingsSaved?.Invoke(LoadUserSettings());
        }
    }
}
