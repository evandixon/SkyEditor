using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.Utilities.AsyncFor;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.Core
{
    public interface IFileType
    {
        string Name { get; }
        List<string> FileExtensions { get; }
        List<string> FileMimeTypes { get; }
        bool SupportsFiles => true;
        bool SupportsDirectories => false;
        bool CanSave(FileViewModel file) => file.Filename != null && (!file.IsDirectory || !SupportsFiles);
        bool CanSaveAs(FileViewModel file) => true;
        bool ShouldConfirmClose(object file);
        Task<bool> CanLoad(BinaryFile file);
        Task<object> Load(BinaryFile file);
        Task<bool> CanLoadDirectory(string path, IFileSystem fileSystem) => Task.FromResult(false);
        Task<object> LoadDirectory(string path, IFileSystem fileSystem) => throw new NotSupportedException();
        Task<BinaryFile> SaveAsNew(object file, ProgressReportToken? progressReportToken = null);
        Task SaveTo(object file, BinaryFile destination, ProgressReportToken? progressReportToken = null);
        Task SaveToFile(object file, string filename, ProgressReportToken? progressReportToken = null);
    }

    public class FileType : IFileType
    {
        public required string Name { get; set; }
        public required List<string> FileExtensions { get; set; }
        public required List<string> FileMimeTypes { get; set; }
        public Func<object, bool>? ConfirmOnCloseDelegate { get; set; }
        public Func<FileViewModel, bool>? CanSaveDelegate { get; set; }
        public Func<FileViewModel, bool>? CanSaveAsDelegate { get; set; }
        public Func<BinaryFile, Task<bool>>? CanLoadDelegate { get; set; }
        public Func<BinaryFile, Task<object>>? LoadDelegate { get; set; }
        public Func<string, IFileSystem, Task<bool>>? CanLoadDirectoryDelegate { get; set; }
        public Func<string, IFileSystem, Task<object>>? LoadDirectoryDelegate { get; set; }
        public required Func<object, ProgressReportToken?, Task<BinaryFile>> SaveAsNewDelegate { get; set; }
        public Func<object, BinaryFile, ProgressReportToken?, Task>? SaveToDelegate { get; set; }
        public Func<object, string, ProgressReportToken?, Task>? SaveToFileDelegate { get; set; }

        public bool SupportsFiles => LoadDelegate != null;
        public bool SupportsDirectories => LoadDirectoryDelegate != null;

        public bool CanSave(FileViewModel file)
        {
            return CanSaveDelegate?.Invoke(file) ?? (file.Filename != null && (!file.IsDirectory || !SupportsFiles));
        }

        public bool CanSaveAs(FileViewModel file)
        {
            return CanSaveAsDelegate?.Invoke(file) ?? true;
        }

        public bool ShouldConfirmClose(object file)
        {
            return ConfirmOnCloseDelegate?.Invoke(file) ?? false;
        }

        public Task<bool> CanLoad(BinaryFile file)
        {
            return CanLoadDelegate != null ? CanLoadDelegate.Invoke(file) : Task.FromResult(false);
        }

        public Task<object> Load(BinaryFile file)
        {
            if (LoadDelegate == null)
            {
                throw new NotSupportedException($"{Name} does not support loading individual files.");
            }
            return LoadDelegate.Invoke(file);
        }

        public Task<bool> CanLoadDirectory(string path, IFileSystem fileSystem)
        {
            return CanLoadDirectoryDelegate != null ? CanLoadDirectoryDelegate.Invoke(path, fileSystem) : Task.FromResult(false);
        }

        public Task<object> LoadDirectory(string path, IFileSystem fileSystem)
        {
            if (LoadDirectoryDelegate == null)
            {
                throw new NotSupportedException($"{Name} does not support loading directories.");
            }
            return LoadDirectoryDelegate.Invoke(path, fileSystem);
        }

        public Task<BinaryFile> SaveAsNew(object file, ProgressReportToken? progressReportToken = null)
        {
            return SaveAsNewDelegate.Invoke(file, progressReportToken);
        }

        public async Task SaveTo(object file, BinaryFile destination, ProgressReportToken? progressReportToken = null)
        {
            if (SaveToDelegate != null)
            {
                await SaveToDelegate.Invoke(file, destination, progressReportToken);
            }
            else
            {
                using var newFile = await SaveAsNew(file, progressReportToken);
                destination.SetLength(newFile.Length);
                await destination.WriteAsync(await newFile.ReadMemoryAsync());
            }
        }

        public async Task SaveToFile(object file, string filename, ProgressReportToken? progressReportToken = null)
        {
            if (SaveToFileDelegate != null)
            {
                await SaveToFileDelegate.Invoke(file, filename, progressReportToken);
            }
            else
            {
                using var stream = File.Open(filename, FileMode.Create, FileAccess.ReadWrite);
                using var destination = new BinaryFile(stream);
                await SaveTo(file, destination, progressReportToken);
            }
        }
    }
}
