using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.Infrastructure
{
    public class ZLibFile
    {
        public static async Task<ZLibFile> OpenFile(string filename, IFileSystem provider)
        {
            using (var file = new BinaryFile(filename, provider))
            {
                using (var compressed = new MemoryStream(await file.ReadArrayAsync()))
                {
                    compressed.Seek(2, SeekOrigin.Begin);
                    using (var decompressed = new MemoryStream())
                    {
                        using (var zlib = new DeflateStream(compressed, CompressionMode.Decompress))
                        {
                            zlib.CopyTo(decompressed);
                        }
                        return new ZLibFile(decompressed.ToArray());
                    }
                }
            }
        }

        public ZLibFile(byte[] rawData)
        {
            RawData = rawData;
        }

        /// <remarks>
        /// Auto-detection only supports up to 32MB files to avoid hogging all the ram.
        /// </remarks>
        public async Task<bool> IsOfType(BinaryFile file)
        {
            if (file.Length > 2 && await file.ReadByteAsync(0) == 0x78 && new byte[] { 0x1, 0x9C, 0xDA}.Contains(await file.ReadByteAsync(1)) && file.Length < 32 * 1024 * 1024)
            {
                try
                {
                    using (var compressed = new MemoryStream(await file.ReadArrayAsync()))
                    {
                        compressed.Seek(2, SeekOrigin.Begin);
                        using (var decompressed = new MemoryStream())
                        {
                            using (var zlib = new DeflateStream(compressed, CompressionMode.Decompress))
                            {
                                zlib.CopyTo(decompressed);
                            }
                            var rawData = decompressed.ToArray();
                        }
                    }
                }
                catch (Exception)
                {
                    return false;
                }

                return true;
            }
            else
            {
                return false;
            }
        }
        
        public byte[] RawData { get; set; }
    }
}
