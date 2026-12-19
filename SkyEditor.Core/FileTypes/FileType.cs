using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.Utilities.AsyncFor;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.Core.FileTypes
{
    public interface IFileType
    {
        string Name { get; }
        List<string> FileExtensions { get; }
        List<string> FileMimeTypes { get; }
        bool SupportsFiles { get; }
        bool SupportsDirectories { get; }
        bool CanSave(FileViewModel file);
        bool CanSaveAs(FileViewModel file);
        bool ShouldConfirmClose(object file);
        Task<bool> CanLoad(BinaryFile file);
        Task<object> Load(BinaryFile file);
        Task<bool> CanLoadDirectory(string path, IFileSystem fileSystem);
        Task<object> LoadDirectory(string path, IFileSystem fileSystem);
        Task<BinaryFile> SaveAsNew(object file, ProgressReportToken? progressReportToken = null);
        Task SaveTo(object file, BinaryFile destination, ProgressReportToken? progressReportToken = null);
        Task SaveToFile(object file, string filename, ProgressReportToken? progressReportToken = null);
    }

    public abstract class FileTypeBase<TViewModel> : IFileType
    {
        public abstract string Name { get; }
        public abstract List<string> FileExtensions { get; }
        public abstract List<string> FileMimeTypes { get; }

        public virtual bool SupportsFiles => true;
        public virtual bool SupportsDirectories => false;

        public virtual bool CanSave(FileViewModel file)
        {
            if (file.Filename == null)
            {
                return false;
            }

            if (SupportsFiles)
            {
                return file.FileSystem != null && !file.IsDirectory;
            }

            return true;
        }

        public virtual bool CanSaveAs(FileViewModel file) => true;

        public virtual bool ShouldConfirmClose(TViewModel file) => false;

        public virtual Task<bool> CanLoad(BinaryFile file) => Task.FromResult(false);

        public virtual Task<TViewModel> Load(BinaryFile file)
        {
            throw new NotSupportedException($"{Name} does not support loading individual files.");
        }

        public virtual Task<bool> CanLoadDirectory(string path, IFileSystem fileSystem) => Task.FromResult(false);

        public virtual Task<TViewModel> LoadDirectory(string path, IFileSystem fileSystem)
        {
            throw new NotSupportedException($"{Name} does not support loading directories.");
        }

        public virtual Task<BinaryFile> SaveAsNew(TViewModel file, ProgressReportToken? progressReportToken = null)
        {
            throw new NotSupportedException($"{Name} does not support saving.");
        }

        public virtual async Task SaveTo(TViewModel file, BinaryFile destination, ProgressReportToken? progressReportToken = null)
        {
            using var newFile = await SaveAsNew(file, progressReportToken);
            destination.SetLength(newFile.Length);
            await destination.WriteAsync(await newFile.ReadMemoryAsync());
        }

        public virtual async Task SaveToFile(TViewModel file, string filename, ProgressReportToken? progressReportToken = null)
        {
            using var stream = File.Open(filename, FileMode.Create, FileAccess.ReadWrite);
            using var destination = new BinaryFile(stream);
            await SaveTo(file, destination, progressReportToken);
        }

        protected static TViewModel CastFile(object file)
        {
            if (file is not TViewModel typedFile)
            {
                throw new ArgumentException($"File must be {typeof(TViewModel).Name}", nameof(file));
            }

            return typedFile;
        }

        bool IFileType.ShouldConfirmClose(object file) => ShouldConfirmClose(CastFile(file));

        async Task<object> IFileType.Load(BinaryFile file) => (await Load(file).ConfigureAwait(false))!;

        async Task<object> IFileType.LoadDirectory(string path, IFileSystem fileSystem) => (await LoadDirectory(path, fileSystem).ConfigureAwait(false))!;

        Task<BinaryFile> IFileType.SaveAsNew(object file, ProgressReportToken? progressReportToken) => SaveAsNew(CastFile(file), progressReportToken);

        Task IFileType.SaveTo(object file, BinaryFile destination, ProgressReportToken? progressReportToken) => SaveTo(CastFile(file), destination, progressReportToken);

        Task IFileType.SaveToFile(object file, string filename, ProgressReportToken? progressReportToken) => SaveToFile(CastFile(file), filename, progressReportToken);
    }
}
