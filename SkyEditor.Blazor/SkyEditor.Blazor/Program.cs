using Microsoft.AspNetCore.Components.Web;
using SkyEditor.Blazor.Client;
using SkyEditor.Blazor.Client.Services;
using SkyEditor.Blazor.Components;
using SkyEditor.Core;
using SkyEditor.Core.MenuItems;

#if !WEB_ONLY
using SkyEditor.Blazor.Services;
using ElectronNET.API;
using ElectronNET.API.Entities;
#endif

namespace SkyEditor.Blazor
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            // "--web" runs as a regular ASP.NET Core app. Otherwise (in non-Web configurations) the app runs in Electron.
            var webMode = args.Any(a => string.Equals(a, "--web", StringComparison.OrdinalIgnoreCase));
            args = args.Where(a => !string.Equals(a, "--web", StringComparison.OrdinalIgnoreCase)).ToArray();

#if WEB_ONLY
            webMode = true;
            AppRenderMode.Interactive = RenderMode.InteractiveWebAssembly;
#else
            var electronMode = !webMode;
            if (electronMode)
            {
                // Pages that use AppRenderMode.Interactive run on the (local) server in Electron, so they can
                // reach the Electron services (native dialogs, file system). This must be set before any component renders.
                AppRenderMode.Interactive = RenderMode.InteractiveServer;
            }
            else
            {
                AppRenderMode.Interactive = RenderMode.InteractiveWebAssembly;
            }
#endif

            var builder = WebApplication.CreateBuilder(args);

            WebApplication? app = null;

#if !WEB_ONLY
            if (electronMode)
            {
                try
                {
                    builder.Configuration.AddJsonFile(ElectronUserSettingsService.GetSettingsFilePath(), optional: true, reloadOnChange: true);
                }
                catch (Exception ex) when (ex is InvalidDataException or FormatException or IOException or UnauthorizedAccessException)
                {
                    Console.Error.WriteLine($"Failed to load user settings override: {ex.Message}");
                }
            }
#endif

            // Add services to the container.
            var razorComponents = builder.Services.AddRazorComponents()
                .AddInteractiveWebAssemblyComponents();

#if !WEB_ONLY
            if (electronMode)
            {
                razorComponents.AddInteractiveServerComponents();
            }
#endif

#if !WEB_ONLY
            if (electronMode)
            {
                // Register Electron platform-specific services before AddSkyEditorClientServices so TryAdd* preserves them.
                builder.Services.AddScoped<IFileDialogService, ElectronFileDialogService>();
                builder.Services.AddSingleton<IUserSettingsService, ElectronUserSettingsService>();

                builder.Services.AddElectron();

                builder.UseElectron(args, async () =>
                {
                    var skyEditorOptions = builder.Configuration.Get<SkyEditorOptions>() ?? new SkyEditorOptions();
                    bool isDark = skyEditorOptions.Theme switch
                    {
                        ThemeMode.Dark => true,
                        ThemeMode.Light => false,
                        _ => await Electron.NativeTheme.ShouldUseDarkColorsAsync(),
                    };
                    var options = new BrowserWindowOptions
                    {
                        Show = false,
                        IsRunningBlazor = true, // required for Blazor apps
                        BackgroundColor = isDark ? "#1e1e1e" : "#ffffff",
                        Height = 800,
                        Width = 1200,
                    };

                    if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux())
                    {
                        options.AutoHideMenuBar = true;
                    }

                    var browserWindow = await ElectronNET.API.Electron.WindowManager.CreateWindowAsync(options);
                    browserWindow.OnReadyToShow += () => browserWindow.Show();

                    ElectronNET.API.Electron.App.BeforeQuit += async _ =>
                    {
                        var editorVm = app?.Services.GetService<EditorViewModel>();
                        if (editorVm?.HasUnsavedChanges == true)
                        {
                            var result = await ElectronNET.API.Electron.Dialog.ShowMessageBoxAsync(
                                browserWindow,
                                new MessageBoxOptions("You have unsaved changes. Are you sure you want to close?")
                                {
                                    Type = MessageBoxType.warning,
                                    Title = "Unsaved Changes",
                                    Buttons = ["Close without saving", "Cancel"],
                                    DefaultId = 1,
                                    CancelId = 1
                                });

                            if (result.Response == 0)
                            {
                                ElectronNET.API.Electron.App.Exit(0);
                            }
                        }
                        else
                        {
                            ElectronNET.API.Electron.App.Exit(0);
                        }
                    };
                });
            }
#endif

#if !WEB_ONLY
            builder.Services.AddSkyEditorClientServices(
                builder.Configuration,
                electronMode ? ServiceLifetime.Singleton : ServiceLifetime.Scoped);
#else
            builder.Services.AddSkyEditorClientServices(builder.Configuration);
#endif

            app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            if (webMode)
            {
                app.UseHttpsRedirection();
            }

            app.UseAntiforgery();

            app.MapStaticAssets();
            var razorApp = app.MapRazorComponents<Components.App>()
                .AddInteractiveWebAssemblyRenderMode()
                .AddAdditionalAssemblies(typeof(Client._Imports).Assembly);

#if !WEB_ONLY
            if (electronMode)
            {
                razorApp.AddInteractiveServerRenderMode();
            }
#endif

            await app.RunAsync();
        }
    }
}
