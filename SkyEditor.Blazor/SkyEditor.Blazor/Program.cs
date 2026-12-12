using Microsoft.AspNetCore.Components.Web;
using SkyEditor.Blazor.Client;
using SkyEditor.Blazor.Client.Services;
using SkyEditor.Blazor.Components;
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
#else
            var electronMode = !webMode;
            if (electronMode)
            {
                // Pages that use AppRenderMode.Interactive run in the given mode in Electron.
                // This must be set before any component renders.
                AppRenderMode.Interactive = RenderMode.InteractiveWebAssembly;
            }
#endif

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveWebAssemblyComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddSkyEditorClientServices();

#if !WEB_ONLY
            if (electronMode)
            {
                // Override the browser upload/download implementation with native dialogs.
                builder.Services.AddScoped<IFileDialogService, ElectronFileDialogService>();

                builder.Services.AddElectron();
                builder.UseElectron(args, async () =>
                {
                    var options = new BrowserWindowOptions
                    {
                        Show = false,
                        IsRunningBlazor = true, // required for Blazor apps
                    };

                    if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux())
                    {
                        options.AutoHideMenuBar = true;
                    }

                    var browserWindow = await ElectronNET.API.Electron.WindowManager.CreateWindowAsync(options);
                    browserWindow.OnReadyToShow += () => browserWindow.Show();
                });
            }
#endif

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseWebAssemblyDebugging();
            }
            else if (webMode)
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
            app.MapRazorComponents<Components.App>()
                .AddInteractiveWebAssemblyRenderMode()
                .AddInteractiveServerRenderMode()
                .AddAdditionalAssemblies(typeof(Client._Imports).Assembly);

            await app.RunAsync();
        }
    }
}
