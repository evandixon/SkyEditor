using SkyEditor.IO.Binary;
using System.Diagnostics.CodeAnalysis;

namespace SkyEditor.RomEditor.Models.Explorers.Compression
{
    /// <summary>
    /// Dispatches Explorers container compression/framing algorithms (e.g., AT4PX, AT4PN, PKDPX).
    /// To add a new algorithm, implement <see cref="IExplorersCompressionAlgorithm"/> and register it in <see cref="Algorithms"/>.
    /// </summary>
    public static class PxContainer
    {
        /// <summary>
        /// Registered Explorers container compression algorithms, checked in order for detection and smallest-size compression.
        /// </summary>
        public static IReadOnlyList<IExplorersCompressionAlgorithm> Algorithms { get; } =
        [
            At4px.Algorithm,
            At4pn.Algorithm,
            Pkdpx.Algorithm
        ];

        public static IExplorersCompressionAlgorithm? DetectAlgorithm(ReadOnlySpan<byte> data)
        {
            foreach (var algorithm in Algorithms)
            {
                if (algorithm.CanDecompress(data))
                {
                    return algorithm;
                }
            }

            return null;
        }

        public static async Task<IExplorersCompressionAlgorithm?> DetectAlgorithmAsync(IBinaryDataAccessor file)
        {
            if (file == null)
            {
                return null;
            }

            foreach (var algorithm in Algorithms)
            {
                if (await algorithm.CanDecompressAsync(file).ConfigureAwait(false))
                {
                    return algorithm;
                }
            }

            return null;
        }

        public static bool IsCompressed(ReadOnlySpan<byte> data)
            => DetectAlgorithm(data) != null;

        public static async Task<bool> IsCompressedAsync(IBinaryDataAccessor file)
            => await DetectAlgorithmAsync(file).ConfigureAwait(false) != null;

        public static bool TryDecompress(ReadOnlySpan<byte> data, [NotNullWhen(true)] out byte[]? decompressed)
        {
            var algorithm = DetectAlgorithm(data);
            if (algorithm != null)
            {
                decompressed = algorithm.Decompress(data);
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

            string supported = string.Join(", ", Algorithms.Select(a => a.Name));
            throw new InvalidDataException($"Unknown compression format (expected one of: {supported}).");
        }

        public static async Task<byte[]> DecompressAsync(IBinaryDataAccessor file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            var data = await file.ReadArrayAsync(0, (int)file.Length).ConfigureAwait(false);
            return Decompress(data);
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
            ReadOnlySpan<byte> data,
            PxCompLevel compressionLevel = PxCompLevel.Level3,
            bool zealousSearch = true,
            IEnumerable<IExplorersCompressionAlgorithm>? allowedAlgorithms = null)
        {
            byte[]? smallest = null;
            foreach (var algorithm in allowedAlgorithms ?? Algorithms)
            {
                if (data.Length > algorithm.MaxDecompressedSize)
                {
                    continue;
                }

                byte[] candidate;
                try
                {
                    candidate = algorithm.Compress(data, compressionLevel, zealousSearch);
                }
                catch (OverflowException)
                {
                    continue;
                }

                if (smallest == null || candidate.Length < smallest.Length)
                {
                    smallest = candidate;
                }
            }

            if (smallest == null)
            {
                throw new InvalidOperationException("No compression algorithm could encode the provided data.");
            }

            return smallest;
        }
    }
}
