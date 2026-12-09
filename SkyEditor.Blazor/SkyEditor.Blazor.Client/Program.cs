using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Localization;
using Mimeo.DynamicUI;
using Mimeo.DynamicUI.Blazor.Services;
using Radzen;
using SkyEditor.SaveEditor.Resources;

namespace SkyEditor.Blazor.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            builder.Services.AddRadzenComponents();
            builder.Services.AddLocalization();
            builder.Services.AddSingleton<IStringLocalizer, StringLocalizer<SkyEditor.Blazor.Client.Language>>(); // Substitute Language for the name of your resources file.
            builder.Services.AddSingleton<IDateTimeConverter, DateTimeConverter>(); // Optionally substitute your own implementation of IDateTimeConverter. See Form Fields/DateTime below for details.
            builder.Services.AddSingleton<TaskRunningService>();

            await builder.Build().RunAsync();
        }
    }
}
