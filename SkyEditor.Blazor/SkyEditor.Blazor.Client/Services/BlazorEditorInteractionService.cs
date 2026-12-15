using Radzen;
using SkyEditor.Blazor.Client.Components;
using SkyEditor.Core;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.Blazor.Client.Services
{
    public class BlazorEditorInteractionService : IEditorInteractionService
    {
        private readonly IFileDialogService fileDialogs;
        private readonly DialogService dialogService;

        public BlazorEditorInteractionService(IFileDialogService fileDialogs, DialogService dialogService)
        {
            this.fileDialogs = fileDialogs ?? throw new ArgumentNullException(nameof(fileDialogs));
            this.dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
        }

        public bool SupportsFolderPicker => fileDialogs.IsNative;

        public Task<string?> PickFolderAsync(string title)
        {
            return fileDialogs.ShowOpenFolderDialogAsync(title);
        }

        public async Task RunWithProgressAsync(string title, string message, Func<ProgressReportToken, Task> action)
        {
            var token = new ProgressReportToken { IsIndeterminate = true };
            var result = await dialogService.OpenAsync<SaveProgressDialog>(
                title,
                new Dictionary<string, object?>
                {
                    [nameof(SaveProgressDialog.ProgressToken)] = token,
                    [nameof(SaveProgressDialog.Message)] = message,
                    [nameof(SaveProgressDialog.SaveAction)] = action
                },
                new DialogOptions
                {
                    ShowClose = false,
                    CloseDialogOnOverlayClick = false,
                    CloseDialogOnEsc = false
                });

            if (result is Exception ex)
            {
                await dialogService.Alert($"Operation failed: {ex.Message}", "Error");
            }
        }

        public Task ShowMessageAsync(string title, string message)
        {
            return dialogService.Alert(message, title);
        }
    }
}
