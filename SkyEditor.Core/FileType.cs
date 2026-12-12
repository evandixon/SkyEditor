using SkyEditor.IO.Binary;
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
        Task<bool> CanLoad(BinaryFile file);
        Task<object> Load(BinaryFile file);
        Task<BinaryFile> SaveAsNew(object file);
        Task SaveTo(object file, BinaryFile destination);
        Task SaveToFile(object file, string filename);
    }

    public class FileType : IFileType
    {
        public required string Name { get; set; }
        public required List<string> FileExtensions { get; set; }
        public required List<string> FileMimeTypes { get; set; }
        public required Func<BinaryFile, Task<bool>> CanLoadDelegate { get; set; }
        public required Func<BinaryFile, Task<object>> LoadDelegate { get; set; }
        public required Func<object, Task<BinaryFile>> SaveAsNewDelegate { get; set; }
        public Func<object, BinaryFile, Task>? SaveToDelegate { get; set; }
        public Func<object, string, Task>? SaveToFileDelegate { get; set; }

        public Task<bool> CanLoad(BinaryFile file)
        {
            return CanLoadDelegate.Invoke(file);
        }

        public Task<object> Load(BinaryFile file)
        {
            return LoadDelegate.Invoke(file);
        }

        public Task<BinaryFile> SaveAsNew(object file)
        {
            return SaveAsNewDelegate.Invoke(file);
        }

        public async Task SaveTo(object file, BinaryFile destination)
        {
            if (SaveToDelegate != null)
            {
                await SaveToDelegate.Invoke(file, destination);
            }
            else
            {
                using var newFile = await SaveAsNew(file);
                destination.SetLength(newFile.Length);
                await destination.WriteAsync(await newFile.ReadMemoryAsync());
            }
        }

        public async Task SaveToFile(object file, string filename)
        {
            if (SaveToFileDelegate != null)
            {
                await SaveToFileDelegate.Invoke(file, filename);
            }
            else
            {
                using var stream = File.Open(filename, FileMode.Create, FileAccess.ReadWrite);
                using var destination = new BinaryFile(stream);
                await SaveTo(file, destination);
            }
        }
    }
}
