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

            builder.Services.AddSkyEditorClientServices(builder.Configuration);

            await builder.Build().RunAsync();
        }
    }
}
