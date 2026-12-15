using SkyEditor.IO.FileSystem;
using System.IO.Compression;
using System.Text.Json;

namespace SkyEditor.DsRomPatcher.ViewModels
{
    public class ModFileViewModel : IDisposable
    {
        public ModFileViewModel(MemoryStream memoryStream, ModFile modFile, ZipArchive archive)
        {
            this.memoryStream = memoryStream ?? throw new ArgumentNullException(nameof(memoryStream));
            ModFile = modFile ?? throw new ArgumentNullException(nameof(modFile));
            Archive = archive ?? throw new ArgumentNullException(nameof(archive));
            MetadataViewModel = new ModMetadataViewModel(modFile.ModDetails);
        }

        private readonly MemoryStream memoryStream;

        public ZipArchive Archive { get; private set; }

        public ModFile ModFile { get; private set; }

        public ModMetadata Metadata => ModFile.ModDetails;

        public ModMetadataViewModel MetadataViewModel { get; }

        public static async Task<ModFileViewModel> LoadAsync(byte[] archiveBytes)
        {
            var stream = new MemoryStream();
            stream.Write(archiveBytes, 0, archiveBytes.Length);
            stream.Position = 0;
            var archive = new ZipArchive(stream, ZipArchiveMode.Update, leaveOpen: true);
            try
            {
                var zipFs = new ZipFileSystem(archive);
                var modFile = await ModFile.Load("/", zipFs);
                return new ModFileViewModel(stream, modFile, archive);
            }
            catch
            {
                archive.Dispose();
                stream.Dispose();
                throw;
            }
        }

        public ModMetadata GetUpdatedMetadata()
        {
            var updated = MetadataViewModel.ToModMetadata();
            updated.ToAdd = ModFile.ModDetails.ToAdd;
            updated.ToDelete = ModFile.ModDetails.ToDelete;
            updated.ToRename = ModFile.ModDetails.ToRename;
            updated.ToUpdate = ModFile.ModDetails.ToUpdate;
            updated.Filename = ModFile.ModDetails.Filename;
            return updated;
        }

        public async Task<byte[]> GetBytesAsync()
        {
            var updatedMetadata = GetUpdatedMetadata();
            var entry = Archive.GetEntry("mod.json") ?? Archive.CreateEntry("mod.json", CompressionLevel.SmallestSize);
            using (var modJsonStream = entry.Open())
            {
                modJsonStream.SetLength(0);
                using var writer = new StreamWriter(modJsonStream);
                await writer.WriteAsync(JsonSerializer.Serialize(updatedMetadata));
            }

            Archive.Dispose();
            var bytes = memoryStream.ToArray();

            memoryStream.Position = 0;
            Archive = new ZipArchive(memoryStream, ZipArchiveMode.Update, leaveOpen: true);
            ModFile = await ModFile.Load("/", new ZipFileSystem(Archive));
            return bytes;
        }

        public void Dispose()
        {
            Archive.Dispose();
            memoryStream.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
