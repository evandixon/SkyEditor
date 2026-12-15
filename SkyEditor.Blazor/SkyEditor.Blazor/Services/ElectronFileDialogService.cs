#if !WEB_ONLY
using ElectronNET.API;
using ElectronNET.API.Entities;
using SkyEditor.Blazor.Client.Services;
using ElectronApi = ElectronNET.API.Electron;

namespace SkyEditor.Blazor.Services
{
    /// <summary>
    /// Native file access via Electron dialogs and the local file system.
    /// Safe to use directly because in the Electron host the server runs on the user's machine.
    /// </summary>
    public class ElectronFileDialogService : IFileDialogService
    {
        public bool IsNative => true;

        public async Task<IPickedFile?> OpenFileAsync(string title, IEnumerable<FileDialogFilter>? filters = null)
        {
            var window = ElectronApi.WindowManager.BrowserWindows.FirstOrDefault();
            if (window == null)
            {
                return null;
            }

            var options = new OpenDialogOptions
            {
                Title = title,
                Properties = new[] { OpenDialogProperty.openFile },
                Filters = BuildElectronFilters(filters)
            };

            var paths = await ElectronApi.Dialog.ShowOpenDialogAsync(window, options);
            var path = paths?.FirstOrDefault();
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            return new ElectronPickedFile(path);
        }

        public async Task<string?> ShowOpenFolderDialogAsync(string title)
        {
            var window = ElectronApi.WindowManager.BrowserWindows.FirstOrDefault();
            if (window == null)
            {
                return null;
            }

            var options = new OpenDialogOptions
            {
                Title = title,
                Properties = new[] { OpenDialogProperty.openDirectory }
            };

            var paths = await ElectronApi.Dialog.ShowOpenDialogAsync(window, options);
            return paths?.FirstOrDefault();
        }

        public async Task SaveFileToPathAsync(string path, byte[] data)
        {
            await File.WriteAllBytesAsync(path, data);
        }

        public async Task<string?> ShowSaveFileDialogAsync(string suggestedName, IEnumerable<FileDialogFilter>? filters = null)
        {
            var window = ElectronApi.WindowManager.BrowserWindows.FirstOrDefault();
            if (window == null)
            {
                return null;
            }

            return await ElectronApi.Dialog.ShowSaveDialogAsync(window, new SaveDialogOptions
            {
                DefaultPath = suggestedName,
                Filters = BuildElectronFilters(filters)
            });
        }

        private static FileFilter[] BuildElectronFilters(IEnumerable<FileDialogFilter>? filters)
        {
            var result = new List<FileFilter>();
            var hasAllFiles = false;

            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    var extensions = filter.Extensions
                        .Select(e => e.TrimStart('.'))
                        .Where(e => !string.IsNullOrWhiteSpace(e))
                        .ToArray();

                    if (extensions.Length == 0)
                    {
                        continue;
                    }

                    if (extensions.Contains("*"))
                    {
                        hasAllFiles = true;
                    }

                    result.Add(new FileFilter
                    {
                        Name = filter.Name,
                        Extensions = extensions
                    });
                }
            }

            if (!hasAllFiles)
            {
                result.Add(new FileFilter
                {
                    Name = "All Files",
                    Extensions = new[] { "*" }
                });
            }

            return result.ToArray();
        }

        public async Task SaveFileAsync(string suggestedName, byte[] data)
        {
            var path = await ShowSaveFileDialogAsync(suggestedName);
            if (!string.IsNullOrEmpty(path))
            {
                await File.WriteAllBytesAsync(path, data);
            }
        }
    }
}
#endif
