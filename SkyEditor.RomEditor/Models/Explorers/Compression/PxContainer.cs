using System.Diagnostics.CodeAnalysis;

namespace SkyEditor.RomEditor.Models.Explorers.Compression
{
    /// <summary>
    /// Dispatches AT4PX and PKDPX container compression and decompression.
    /// </summary>
    public static class PxContainer
    {
        public static bool IsCompressed(ReadOnlySpan<byte> data)
            => At4px.IsOfType(data) || Pkdpx.IsOfType(data);

        public static bool TryDecompress(ReadOnlySpan<byte> data, [NotNullWhen(true)] out byte[]? decompressed)
        {
            if (At4px.IsOfType(data))
            {
                decompressed = At4px.Decompress(data);
                return true;
            }

            if (Pkdpx.IsOfType(data))
            {
                decompressed = Pkdpx.Decompress(data);
                return true;
            }

            decompressed = null;
            return false;
        }

        public static byte[] Decompress(ReadOnlySpan<byte> data)
        {
            if (TryDecompress(data, out var decompressed))
            {
                return decompressed;
            }

            throw new InvalidDataException("Unknown PX compression format (expected AT4PX or PKDPX).");
        }

        public static byte[] DecompressIfCompressed(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            return TryDecompress(data, out var decompressed) ? decompressed : data;
        }

        public static byte[] CompressSmallest(
            byte[] data,
            PxCompLevel compressionLevel = PxCompLevel.Level3,
            bool zealousSearch = true)
        {
            byte[] at4px = At4px.Compress(data, compressionLevel, zealousSearch);
            byte[] pkdpx = Pkdpx.Compress(data, compressionLevel, zealousSearch);
            return pkdpx.Length < at4px.Length ? pkdpx : at4px;
        }
    }
}
