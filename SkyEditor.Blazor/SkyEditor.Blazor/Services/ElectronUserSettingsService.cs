using System.Text.Json;
using SkyEditor.Core;

namespace SkyEditor.Blazor.Services
{
    public class ElectronUserSettingsService : IUserSettingsService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        private readonly SkyEditorOptions currentOptions;

        public ElectronUserSettingsService(SkyEditorOptions currentOptions)
        {
            this.currentOptions = currentOptions ?? throw new ArgumentNullException(nameof(currentOptions));
        }

        public event Action<SkyEditorOptions>? SettingsSaved;

        public bool CanEditUserSettings => true;

        public Task InitializeAsync() => Task.CompletedTask;

        public static string GetSettingsFilePath()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "SkyEditor", "usersettings.json");
        }

        public SkyEditorOptions LoadUserSettings()
        {
            var path = GetSettingsFilePath();
            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    var loaded = JsonSerializer.Deserialize<SkyEditorOptions>(json);
                    if (loaded != null)
                    {
                        return loaded;
                    }
                }
                catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
                {
                    // Fall back to current/default options if the user override file is corrupt or unreadable.
                }
            }

            return new SkyEditorOptions
            {
                DeveloperMode = currentOptions.DeveloperMode,
                Theme = currentOptions.Theme
            };
        }

        public async Task SaveUserSettingsAsync(SkyEditorOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            var path = GetSettingsFilePath();
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(options, JsonOptions);
            await File.WriteAllTextAsync(path, json);

            currentOptions.Theme = options.Theme;
            SettingsSaved?.Invoke(options);
        }
    }
}
