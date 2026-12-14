namespace SkyEditor.Blazor.Client.Services
{
    /// <summary>
    /// A file chosen by the user, independent of whether it came from a browser or the native file system.
    /// </summary>
    public interface IPickedFile
    {
        string Name { get; }

        long Size { get; }

        string? FullPath { get; }

        Task<byte[]> ReadAllBytesAsync();

        Task<Stream> OpenReadStreamAsync();
    }
}
