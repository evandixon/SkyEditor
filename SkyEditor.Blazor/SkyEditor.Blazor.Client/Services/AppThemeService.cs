using Microsoft.JSInterop;
using Radzen;
using SkyEditor.Core;

namespace SkyEditor.Blazor.Client.Services
{
    public sealed class AppThemeService : IDisposable
    {
        private readonly IJSRuntime js;
        private readonly ThemeService themeService;
        private readonly IUserSettingsService userSettings;

        private DotNetObjectReference<AppThemeService>? objRef;
        private ThemeMode currentThemeMode;
        private bool isApplyingTheme;
        private bool initialized;

        public AppThemeService(
            IJSRuntime js,
            ThemeService themeService,
            SkyEditorOptions options,
            IUserSettingsService userSettings)
        {
            this.js = js ?? throw new ArgumentNullException(nameof(js));
            this.themeService = themeService ?? throw new ArgumentNullException(nameof(themeService));
            ArgumentNullException.ThrowIfNull(options);
            this.userSettings = userSettings ?? throw new ArgumentNullException(nameof(userSettings));

            currentThemeMode = options.Theme;
            this.userSettings.SettingsSaved += OnSettingsSaved;
            this.themeService.ThemeChanged += OnThemeServiceChanged;
        }

        public async Task InitializeAsync()
        {
            if (initialized)
            {
                return;
            }

            initialized = true;
            objRef = DotNetObjectReference.Create(this);

            await userSettings.InitializeAsync();
            currentThemeMode = userSettings.LoadUserSettings().Theme;

            await ApplyConfiguredThemeAsync();

            // Listen for OS theme changes while app is running
            await js.TryInvokeVoidAsync("themeInterop.listenForThemeChanges", objRef);
        }

        [JSInvokable]
        public async Task OnSystemThemeChanged(bool isDark)
        {
            if (currentThemeMode != ThemeMode.SystemDefault)
            {
                return;
            }

            await ApplyThemeAsync(isDark);
        }

        private void OnSettingsSaved(SkyEditorOptions savedOptions)
        {
            if (isApplyingTheme)
            {
                return;
            }

            currentThemeMode = savedOptions.Theme;
            _ = ApplyConfiguredThemeAsync();
        }

        private void OnThemeServiceChanged()
        {
            if (isApplyingTheme)
            {
                return;
            }

            var isDark = themeService.Theme?.Contains("dark", StringComparison.OrdinalIgnoreCase) == true;
            var newMode = isDark ? ThemeMode.Dark : ThemeMode.Light;
            currentThemeMode = newMode;

            _ = PersistThemeChangeAsync(isDark, newMode);
        }

        private async Task PersistThemeChangeAsync(bool isDark, ThemeMode newMode)
        {
            await js.TryInvokeVoidAsync("themeInterop.setTheme", isDark);

            if (userSettings.CanEditUserSettings)
            {
                isApplyingTheme = true;
                try
                {
                    var updated = userSettings.LoadUserSettings();
                    updated.Theme = newMode;
                    await userSettings.SaveUserSettingsAsync(updated);
                }
                finally
                {
                    isApplyingTheme = false;
                }
            }
        }

        private async Task ApplyConfiguredThemeAsync()
        {
            bool isDark = currentThemeMode switch
            {
                ThemeMode.Dark => true,
                ThemeMode.Light => false,
                _ => await js.TryInvokeAsync<bool>("themeInterop.isDarkMode"),
            };

            await ApplyThemeAsync(isDark);
        }

        private async Task ApplyThemeAsync(bool isDark)
        {
            var targetTheme = isDark ? "material-dark" : "material";
            if (themeService.Theme != targetTheme)
            {
                isApplyingTheme = true;
                try
                {
                    themeService.SetTheme(targetTheme);
                }
                finally
                {
                    isApplyingTheme = false;
                }
            }

            await js.TryInvokeVoidAsync("themeInterop.setTheme", isDark);
        }

        public void Dispose()
        {
            userSettings.SettingsSaved -= OnSettingsSaved;
            themeService.ThemeChanged -= OnThemeServiceChanged;
            objRef?.Dispose();
        }
    }
}
