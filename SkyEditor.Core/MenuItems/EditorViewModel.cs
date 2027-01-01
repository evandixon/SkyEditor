using SkyEditor.Core.FileTypes;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.Utilities.AsyncFor;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SkyEditor.Core.MenuItems
{
    public class EditorViewModel
    {
        protected readonly List<IFileType> fileTypes = [];
        protected readonly List<IEditorMenuItem> menuItems = [];

        public ObservableCollection<FileViewModel> OpenFiles { get; set; } = [];
        public bool HasUnsavedChanges => OpenFiles.Any(f => f.ShouldConfirmClose());
        public IReadOnlyList<IFileType> FileTypes => fileTypes;
        public IReadOnlyList<IEditorMenuItem> MenuItems => menuItems;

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

        public void RegisterMenuItem(IEditorMenuItem menuItem)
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

        public async Task<bool> OpenFile(string filename, IFileSystem? fileSystem = null, FileViewModel? parentFile = null)
        {
            fileSystem ??= PhysicalFileSystem.Instance;
            var binaryFile = new BinaryFile(filename, fileSystem)
            {
                Filename = filename
            };
            return await OpenFile(binaryFile, fileSystem, parentFile);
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

        public async Task<bool> OpenFile(BinaryFile binaryFile, IFileSystem? fileSystem = null, FileViewModel? parentFile = null)
        {
            var fileExtension = Path.GetExtension(binaryFile.Filename)?.TrimStart('.') ?? string.Empty;

            // Prioritize file types with the appropriate extension, then more derived types before base types
            foreach (var fileType in fileTypes
                .Where(f => f.SupportsFiles)
                .OrderByDescending(f => f.FileExtensions.Contains(fileExtension, StringComparer.OrdinalIgnoreCase) ? 1 : 0)
                .ThenByDescending(f => GetInheritanceDepth(f.GetType())))
            {
                if (await fileType.CanLoad(binaryFile))
                {
                    await OpenFile(binaryFile, fileType, fileSystem, parentFile);
                    return true;
                }
            }

            return false;
        }

        public async Task OpenFile(BinaryFile binaryFile, IFileType fileType, IFileSystem? fileSystem = null, FileViewModel? parentFile = null)
        {
            OpenFiles.Add(new FileViewModel
            {
                Name = Path.GetFileName(binaryFile.Filename) ?? string.Empty,
                Filename = binaryFile.Filename,
                File = await fileType.Load(binaryFile),
                FileType = fileType,
                BinaryFile = binaryFile,
                FileSystem = fileSystem,
                ParentFile = parentFile
            });
        }

        public async Task<bool> OpenDirectory(string directoryPath, IFileSystem? fileSystem = null)
        {
            fileSystem ??= PhysicalFileSystem.Instance;
            foreach (var fileType in fileTypes
                .Where(f => f.SupportsDirectories)
                .OrderByDescending(f => GetInheritanceDepth(f.GetType())))
            {
                if (await fileType.CanLoadDirectory(directoryPath, fileSystem))
                {
                    await OpenDirectory(directoryPath, fileSystem, fileType);
                    return true;
                }
            }

            return false;
        }

        public IReadOnlyList<FileViewModel> GetDescendantFiles(FileViewModel file)
        {
            ArgumentNullException.ThrowIfNull(file);

            var descendants = new List<FileViewModel>();
            var visited = new HashSet<FileViewModel> { file };
            var queue = new Queue<FileViewModel>();
            queue.Enqueue(file);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var openFile in OpenFiles)
                {
                    if (ReferenceEquals(openFile.ParentFile, current) && visited.Add(openFile))
                    {
                        descendants.Add(openFile);
                        queue.Enqueue(openFile);
                    }
                }
            }

            return descendants;
        }

        public void CloseFile(FileViewModel file)
        {
            var descendants = GetDescendantFiles(file);
            for (var i = descendants.Count - 1; i >= 0; i--)
            {
                CloseSingleFile(descendants[i]);
            }

            CloseSingleFile(file);
        }

        private void CloseSingleFile(FileViewModel file)
        {
            if (OpenFiles.Remove(file))
            {
                (file.File as IDisposable)?.Dispose();
                file.BinaryFile?.Dispose();
            }
        }

        public async Task OpenDirectory(string directoryPath, IFileSystem? fileSystem, IFileType fileType)
        {
            fileSystem ??= PhysicalFileSystem.Instance;
            var trimmed = directoryPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var name = Path.GetFileName(trimmed);
            if (string.IsNullOrEmpty(name))
            {
                name = directoryPath;
            }

            OpenFiles.Add(new FileViewModel
            {
                Name = name,
                Filename = directoryPath,
                File = await fileType.LoadDirectory(directoryPath, fileSystem),
                FileType = fileType,
                FileSystem = fileSystem,
                IsDirectory = true
            });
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

        private static int GetInheritanceDepth(Type type)
        {
            var depth = 0;
            var current = type.BaseType;
            while (current != null)
            {
                depth++;
                current = current.BaseType;
            }

            return depth;
        }
    }
}
