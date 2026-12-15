using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Mimeo.DynamicUI;
using Mimeo.DynamicUI.Blazor.Services;
using Radzen;
using SkyEditor.Blazor.Client.Services;
using SkyEditor.Core;

namespace SkyEditor.Blazor.Client
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the services the Client components need. Call from every host (WASM, web server, Electron).
        /// A host may register its own <see cref="IFileDialogService"/> afterwards to override the browser one.
        /// </summary>
        public static IServiceCollection AddSkyEditorClientServices(this IServiceCollection services)
        {
            services.AddRadzenComponents();
            services.AddLocalization();
            services.AddSingleton<IStringLocalizer, StringLocalizer<Language>>();
            services.AddSingleton<IDateTimeConverter, DateTimeConverter>();
            services.AddSingleton<TaskRunningService>();
            services.AddScoped<IFileDialogService, BrowserFileDialogService>();
            services.AddScoped<IEditorInteractionService, BlazorEditorInteractionService>();
            return services;
        }
    }
}
