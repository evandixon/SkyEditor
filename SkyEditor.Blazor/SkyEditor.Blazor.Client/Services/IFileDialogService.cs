namespace SkyEditor.Blazor.Client.Services
{
    public record FileDialogFilter(string Name, IReadOnlyList<string> Extensions);

    /// <summary>
    /// Abstracts file open/save so pages work both in a browser (upload/download) and in Electron (native dialogs).
    /// </summary>
    public interface IFileDialogService
    {
        /// <summary>
        /// True when native file dialogs are available (Electron). When false, pages should use browser upload controls.
        /// </summary>
        bool IsNative { get; }

        /// <summary>Shows a native open dialog. Only valid when <see cref="IsNative"/> is true.</summary>
        Task<IPickedFile?> OpenFileAsync(string title, IEnumerable<FileDialogFilter>? filters = null);

        /// <summary>Shows a native folder picker dialog and returns the selected path, or null if cancelled. Only valid when <see cref="IsNative"/> is true.</summary>
        Task<string?> ShowOpenFolderDialogAsync(string title);

        /// <summary>Shows a native save dialog and returns the selected path, or null if cancelled. Only valid when <see cref="IsNative"/> is true.</summary>
        Task<string?> ShowSaveFileDialogAsync(string suggestedName, IEnumerable<FileDialogFilter>? filters = null);

        /// <summary>Saves a file: a browser download, or a native save dialog.</summary>
        Task SaveFileAsync(string suggestedName, byte[] data);

        /// <summary>Writes a file to an exact path without prompting. Only valid when <see cref="IsNative"/> is true.</summary>
        Task SaveFileToPathAsync(string path, byte[] data);
    }
}
