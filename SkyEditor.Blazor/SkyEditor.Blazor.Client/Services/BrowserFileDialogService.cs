using Microsoft.JSInterop;

namespace SkyEditor.Blazor.Client.Services
{
    /// <summary>
    /// Browser implementation: uploads happen through <c>InputFile</c> (see FileInput.razor), downloads through JS.
    /// </summary>
    public class BrowserFileDialogService : IFileDialogService
    {
        private readonly IJSRuntime js;

        public BrowserFileDialogService(IJSRuntime js)
        {
            this.js = js;
        }

        public bool IsNative => false;

        public Task<IPickedFile?> OpenFileAsync(string title, IEnumerable<FileDialogFilter>? filters = null)
            => throw new NotSupportedException("Browsers can't show open dialogs on demand; use the FileInput component.");

        public Task<string?> ShowOpenFolderDialogAsync(string title)
            => throw new NotSupportedException("Browsers can't show folder picker dialogs.");

        public Task<string?> ShowSaveFileDialogAsync(string suggestedName, IEnumerable<FileDialogFilter>? filters = null)
            => throw new NotSupportedException("Browsers can't show save dialogs on demand; use SaveFileAsync.");

        public Task SaveFileToPathAsync(string path, byte[] data)
            => throw new NotSupportedException("Browsers can't write to a specific path; use SaveFileAsync.");

        public async Task SaveFileAsync(string suggestedName, byte[] data)
        {
            using var streamRef = new DotNetStreamReference(new MemoryStream(data));
            try
            {
                await js.InvokeVoidAsync("downloadFileFromStream", suggestedName, streamRef);
            }
            catch (JSDisconnectedException)
            {
            }
            catch (TaskCanceledException)
            {
            }
        }
    }
}
