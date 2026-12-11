using SkyEditor.IO.Binary;
using System;
using System.Collections.Generic;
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
        Task<BinaryFile> Save(object file);
    }

    public class FileType : IFileType
    {
        public required string Name { get; set; }
        public required List<string> FileExtensions { get; set; }
        public required List<string> FileMimeTypes { get; set; }
        public required Func<BinaryFile, Task<bool>> CanLoadDelegate { get; set; }
        public required Func<BinaryFile, Task<object>> LoadDelegate { get; set; }
        public required Func<object, Task<BinaryFile>> SaveDelegate { get; set; }

        public Task<bool> CanLoad(BinaryFile file)
        {
            return CanLoadDelegate.Invoke(file);
        }

        public Task<object> Load(BinaryFile file)
        {
            return LoadDelegate.Invoke(file);
        }

        public Task<BinaryFile> Save(object file)
        {
            return SaveDelegate.Invoke(file);
        }
    }
}
