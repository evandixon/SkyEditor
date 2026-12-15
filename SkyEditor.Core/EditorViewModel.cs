using SkyEditor.IO.Binary;
using SkyEditor.Utilities.AsyncFor;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SkyEditor.Core
{
    public class EditorViewModel
    {
        protected readonly List<IFileType> fileTypes = [];
        protected readonly List<EditorMenuItem> menuItems = [];

        public ObservableCollection<FileViewModel> OpenFiles { get; set; } = [];
        public IReadOnlyList<IFileType> FileTypes => fileTypes;
        public IReadOnlyList<EditorMenuItem> MenuItems => menuItems;

        public void RegisterModule(SkyEditorModule module)
        {
            foreach (var fileType in module.FileTypes)
            {
                fileTypes.Add(fileType);
            }

            foreach (var menuItem in module.MenuItems)
            {
                menuItems.Add(menuItem);
            }
        }

        public void RegisterMenuItem(EditorMenuItem menuItem)
        {
            ArgumentNullException.ThrowIfNull(menuItem);
            menuItems.Add(menuItem);
        }

        public IReadOnlyList<EditorMenuNode> GetMenuTree()
        {
            var roots = new List<EditorMenuNode>();

            foreach (var item in menuItems)
            {
                var currentLevel = roots;
                foreach (var segment in item.ParentPath)
                {
                    var parentNode = currentLevel.FirstOrDefault(n => string.Equals(n.Text, segment, StringComparison.Ordinal));
                    if (parentNode == null)
                    {
                        parentNode = new EditorMenuNode { Text = segment };
                        currentLevel.Add(parentNode);
                    }
                    currentLevel = parentNode.Children;
                }

                var existingNode = currentLevel.FirstOrDefault(n => string.Equals(n.Text, item.Text, StringComparison.Ordinal));
                if (existingNode != null)
                {
                    existingNode.MenuItem ??= item;
                    existingNode.Icon ??= item.Icon;
                }
                else
                {
                    currentLevel.Add(new EditorMenuNode
                    {
                        Text = item.Text,
                        Icon = item.Icon,
                        MenuItem = item
                    });
                }
            }

            return roots;
        }

        /// <summary>
        /// Opens a "file" that isn't backed by any file on disk, such as a tool or utility, or an in-memory model.
        /// </summary>
        /// <param name="name">Display name</param>
        /// <param name="content">The object to be displayed by the UI</param>
        /// <param name="fileType">Optional file type if this object can be saved</param>
        public FileViewModel OpenCustom(string name, object content, IFileType? fileType = null)
        {
            var viewModel = new FileViewModel
            {
                Name = name,
                File = content,
                FileType = fileType
            };
            OpenFiles.Add(viewModel);
            return viewModel;
        }

        public async Task<bool> OpenFile(string filename)
        {
            var binaryFile = new BinaryFile(filename);
            return await OpenFile(binaryFile);
        }

        public async Task<bool> OpenFile(Stream stream, string? filename = null)
        {
            var binaryFile = new BinaryFile(stream)
            {
                Filename = filename
            };
            return await OpenFile(binaryFile);
        }

        public async Task<bool> OpenFile(byte[] rawData, string? filename = null)
        {
            var binaryFile = new BinaryFile(rawData)
            {
                Filename = filename
            };
            return await OpenFile(binaryFile);
        }

        public async Task<bool> OpenFile(BinaryFile binaryFile)
        {
            var fileExtension = Path.GetExtension(binaryFile.Filename)?.TrimStart('.') ?? string.Empty;

            // Prioritize file types with the appropriate extension
            foreach (var fileType in fileTypes.OrderByDescending(f => f.FileExtensions.Contains(fileExtension) ? 1 : 0))
            {
                if (await fileType.CanLoad(binaryFile))
                {
                    OpenFiles.Add(new FileViewModel
                    {
                        Name = Path.GetFileName(binaryFile.Filename) ?? string.Empty,
                        Filename = binaryFile.Filename,
                        File = await fileType.Load(binaryFile),
                        FileType = fileType,
                        BinaryFile = binaryFile
                    });
                    return true;
                }
            }

            return false;
        }

        public void CloseFile(FileViewModel file)
        {
            if (OpenFiles.Remove(file))
            {
                (file.File as IDisposable)?.Dispose();
                file.BinaryFile?.Dispose();
            }
        }

        public async Task SaveFile(FileViewModel file, ProgressReportToken? progressReportToken = null)
        {
            if (file.FileType == null || file.BinaryFile == null)
            {
                throw new InvalidOperationException("Cannot save a file without a FileType and BinaryFile.");
            }

            await file.FileType.SaveTo(file.File, file.BinaryFile, progressReportToken);
            await file.BinaryFile.Save();
        }
    }
}
