using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using ReactiveUI;
using SkyEditor.Core;
using System;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Tabalonia.Events;
using static System.Net.Mime.MediaTypeNames;

namespace SkyEditor.UI.Avalonia.ViewModels;

public class MainViewModel : EditorViewModel
{
    public MainViewModel(Window window)
    {
        this.window = window;

        OpenFileCommand = ReactiveCommand.CreateFromTask(OnOpenFileClick);
        OnLastTabClosedEventHandler = (_,_) => { };
    }

    private readonly Window window;

    public string Greeting => "Welcome to Avalonia!";

    public ReactiveCommand<Unit, Unit> OpenFileCommand { get; }
    public EventHandler<CloseLastTabEventArgs> OnLastTabClosedEventHandler { get; }

    protected async Task OnOpenFileClick()
    {
        var files = await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = true,
            FileTypeFilter = base.fileTypes.Select(t => new FilePickerFileType(t.Name)
            {
                Patterns = t.FileExtensions.Select(e => $"*.{e}").ToList(),
                MimeTypes = t.FileMimeTypes
            }).Concat([new FilePickerFileType("All Files")
            {
                Patterns = ["*"]
            }]).ToList()
        });

        foreach (var file in files)
        {
            await base.OpenFile(file.Path);
        }
    }
}
