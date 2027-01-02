using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Localization;
using Mimeo.DynamicUI;
using Mimeo.DynamicUI.Blazor.Services;
using Radzen;
using SkyEditor.Blazor.Client.Services;
using SkyEditor.Core;
using SkyEditor.Core.MenuItems;
using SkyEditor.DsRomPatcher;
using SkyEditor.RomEditor;
using SkyEditor.SaveEditor;

namespace SkyEditor.Blazor.Client
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the services the Client components need. Call from every host (WASM, web server, Electron).
        /// A host may register its own <see cref="IFileDialogService"/> or <see cref="IUserSettingsService"/> afterwards to override the browser one.
        /// </summary>
        public static IServiceCollection AddSkyEditorClientServices(
            this IServiceCollection services,
            IConfiguration configuration,
            ServiceLifetime editorViewModelLifetime = ServiceLifetime.Scoped)
        {
            var options = new SkyEditorOptions();
            configuration.Bind(options);
            services.AddSingleton(options);

            services.AddRadzenComponents();
            services.AddLocalization();
            services.AddSingleton<IStringLocalizer, StringLocalizer<Language>>();
            services.AddSingleton<IDateTimeConverter, DateTimeConverter>();
            services.AddSingleton<TaskRunningService>();
            services.TryAddScoped<IFileDialogService, BrowserFileDialogService>();
            services.TryAddScoped<IUserSettingsService, WebUserSettingsService>();
            services.TryAdd(new ServiceDescriptor(typeof(EditorViewModel), CreateEditorViewModel, editorViewModelLifetime));
            services.AddScoped<AppThemeService>();
            services.AddScoped<IEditorInteractionService, BlazorEditorInteractionService>();
            return services;
        }

        private static EditorViewModel CreateEditorViewModel(IServiceProvider sp)
        {
            var editor = new EditorViewModel();
            var opts = sp.GetRequiredService<SkyEditorOptions>();
            var userSettings = sp.GetRequiredService<IUserSettingsService>();
            editor.RegisterModule(new SkyEditorCoreModule(userSettings));
            editor.RegisterModule(new PmdSaveEditorModule());
            editor.RegisterModule(new RomEditorModule(opts));
            editor.RegisterModule(new DsRomPatcherModule(opts));
            return editor;
        }
    }
}
