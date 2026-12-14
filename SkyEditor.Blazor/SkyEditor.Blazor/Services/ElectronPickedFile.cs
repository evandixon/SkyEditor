#if !WEB_ONLY
using SkyEditor.Blazor.Client.Services;

namespace SkyEditor.Blazor.Services
{
    /// <summary>
    /// Native file system <see cref="IPickedFile"/> for Electron.
    /// </summary>
    public class ElectronPickedFile : IPickedFile
    {
        public ElectronPickedFile(string fullPath)
        {
            FullPath = fullPath;
            Name = Path.GetFileName(fullPath);
            Size = new FileInfo(fullPath).Length;
        }

        public string Name { get; }

        public long Size { get; }

        public string FullPath { get; }

        public Task<byte[]> ReadAllBytesAsync() => File.ReadAllBytesAsync(FullPath);

        public Task<Stream> OpenReadStreamAsync() => Task.FromResult<Stream>(File.OpenRead(FullPath));
    }
}
#endif
