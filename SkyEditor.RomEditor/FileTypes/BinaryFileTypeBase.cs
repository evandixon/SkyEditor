using SkyEditor.Core.FileTypes;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.FileTypes
{
    public abstract class BinaryFileTypeBase<TViewModel> : FileTypeBase<TViewModel>
    {
        public override List<string> FileMimeTypes { get; } = ["application/octet-stream"];

        protected static Task<byte[]> ReadAllBytesAsync(BinaryFile file)
        {
            return file.ReadArrayAsync(0, (int)file.Length);
        }

        protected static async Task<BinaryFile> SaveUsingTempFileSystemAsync(Func<string, IFileSystem, Task> saveAction)
        {
            var memFs = new InMemoryFileSystem();
            await saveAction("/output.bin", memFs).ConfigureAwait(false);
            return new BinaryFile(memFs.ReadAllBytes("/output.bin"));
        }

        protected static Task<bool> HasFilenameAsync(BinaryFile file, string expectedFilename)
        {
            return Task.FromResult(string.Equals(Path.GetFileName(file.Filename), expectedFilename, StringComparison.OrdinalIgnoreCase));
        }

        protected static async Task SaveToTempFileAndCopyAsync(
            BinaryFile destination,
            string extension,
            Func<string, Task> saveAction)
        {
            var tempPath = Path.Combine(Path.GetTempPath(), $"SkyEditor_RomEditor_{Guid.NewGuid()}.{extension}");
            try
            {
                await saveAction(tempPath);

                using var fs = File.OpenRead(tempPath);
                destination.SetLength(fs.Length);
                var buffer = new byte[81920];
                long offset = 0;
                int bytesRead;
                while ((bytesRead = await fs.ReadAsync(buffer)) > 0)
                {
                    await destination.WriteAsync(offset, buffer.AsMemory(0, bytesRead));
                    offset += bytesRead;
                }
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }
    }
}
