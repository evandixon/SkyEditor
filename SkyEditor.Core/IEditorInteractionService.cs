using SkyEditor.Utilities.AsyncFor;
using System;
using System.Threading.Tasks;

namespace SkyEditor.Core
{
    /// <summary>
    /// Abstracts UI interactions (such as folder selection, progress dialogs, and alerts) for module menu actions.
    /// </summary>
    public interface IEditorInteractionService
    {
        bool SupportsFolderPicker { get; }
        Task<string?> PickFolderAsync(string title);
        Task RunWithProgressAsync(string title, string message, Func<ProgressReportToken, Task> action);
        Task ShowMessageAsync(string title, string message);
    }
}
