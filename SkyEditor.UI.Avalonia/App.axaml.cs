using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using SkyEditor.SaveEditor;
using SkyEditor.UI.Avalonia.ViewModels;
using SkyEditor.UI.Avalonia.Views;
using System;

namespace SkyEditor.UI.Avalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        
        var serviceProvider = BuildServiceProvider();
        this.Resources[typeof(IServiceProvider)] = serviceProvider;
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
            desktop.MainWindow.DataContext = CreateEditorViewModel(desktop.MainWindow);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private MainViewModel CreateEditorViewModel(Window mainWindow)
    {
        var viewModel = new MainViewModel(mainWindow);
        viewModel.RegisterModule(new PmdSaveEditorModule());
        return viewModel;
    }

    private IServiceProvider BuildServiceProvider()
    {
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddLogging();
        serviceCollection.AddLocalization();
        serviceCollection.AddSingleton<IStringLocalizer, StringLocalizer<Language>>();
        return serviceCollection.BuildServiceProvider();
    }
}
