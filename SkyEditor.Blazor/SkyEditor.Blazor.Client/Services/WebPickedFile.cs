using Microsoft.AspNetCore.Components.Forms;

namespace SkyEditor.Blazor.Client.Services
{
    /// <summary>
    /// Browser-backed <see cref="IPickedFile"/> wrapping an <see cref="IBrowserFile"/>, with optional in-memory buffering
    /// for when the originating <c>InputFile</c> component is disposed (e.g. closing a modal dialog).
    /// </summary>
    public class WebPickedFile : IPickedFile
    {
        private const long MaxBrowserFileSize = 4L * 1024 * 1024 * 1024;

        private IBrowserFile? browserFile;
        private MemoryStream? bufferedStream;
        private readonly long maxAllowedSize;

        public WebPickedFile(IBrowserFile browserFile, long maxAllowedSize = MaxBrowserFileSize)
        {
            this.browserFile = browserFile;
            this.maxAllowedSize = maxAllowedSize;
            Name = browserFile.Name;
            Size = browserFile.Size;
        }

        public string Name { get; }

        public long Size { get; }

        public string? FullPath => null;

        /// <summary>
        /// Copies the browser file into memory so it remains readable after the <c>InputFile</c> component is disposed.
        /// </summary>
        public async Task BufferAsync()
        {
            if (bufferedStream != null || browserFile == null)
            {
                return;
            }

            if (browserFile.Size > Array.MaxLength)
            {
                throw new NotSupportedException($"Files larger than {Array.MaxLength} bytes cannot be buffered in the browser.");
            }

            using var source = browserFile.OpenReadStream(maxAllowedSize: maxAllowedSize);
            var ms = new MemoryStream((int)browserFile.Size);
            await source.CopyToAsync(ms);
            ms.Position = 0;
            bufferedStream = ms;
            browserFile = null;
        }

        public async Task<byte[]> ReadAllBytesAsync()
        {
            if (bufferedStream != null)
            {
                bufferedStream.Position = 0;
                var buffer = new byte[bufferedStream.Length];
                await bufferedStream.ReadExactlyAsync(buffer);
                bufferedStream.Position = 0;
                return buffer;
            }

            if (browserFile!.Size > Array.MaxLength)
            {
                throw new NotSupportedException($"Files larger than {Array.MaxLength} bytes cannot be read into a byte array.");
            }

            var bytes = new byte[browserFile.Size];
            using var stream = browserFile.OpenReadStream(maxAllowedSize: maxAllowedSize);
            await stream.ReadExactlyAsync(bytes);
            return bytes;
        }

        public Task<Stream> OpenReadStreamAsync()
        {
            if (bufferedStream != null)
            {
                bufferedStream.Position = 0;
                return Task.FromResult<Stream>(bufferedStream);
            }

            return Task.FromResult(browserFile!.OpenReadStream(maxAllowedSize: maxAllowedSize));
        }
    }
}
