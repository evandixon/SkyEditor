using ElectronNET.API;
using ElectronNET.API.Entities;
using Microsoft.AspNetCore.Components.Web;
using SkyEditor.Blazor.Client;
using SkyEditor.Blazor.Client.Services;
using SkyEditor.Blazor.Electron;
using SkyEditor.Blazor.Electron.Components;

// Pages that use AppRenderMode.Interactive run on the (local) server in Electron instead of WebAssembly.
// This must be set before any component renders.
AppRenderMode.Interactive = RenderMode.InteractiveWebAssembly;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSkyEditorClientServices();
// Override the browser upload/download implementation with native dialogs.
builder.Services.AddScoped<IFileDialogService, ElectronFileDialogService>();

//builder.Services.AddElectron();
//builder.UseElectron(args, async () =>
//{
//    var options = new BrowserWindowOptions
//    {
//        Show = false,
//        IsRunningBlazor = true, // required for Blazor apps
//    };

//    if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux())
//    {
//        options.AutoHideMenuBar = true;
//    }

//    var browserWindow = await Electron.WindowManager.CreateWindowAsync(options);
//    //browserWindow.OnReadyToShow += () => browserWindow.Show();
//});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

// Electron.NET runs the app with its own content root, where MapStaticAssets' endpoint manifest may not be found,
// so also serve files from wwwroot directly (as the Electron.NET Blazor sample does).
//app.UseStaticFiles();
app.MapStaticAssets();
app.MapRazorComponents<SkyEditor.Blazor.Electron.Components.App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(AppRenderMode).Assembly)
    ;

await app.RunAsync();
