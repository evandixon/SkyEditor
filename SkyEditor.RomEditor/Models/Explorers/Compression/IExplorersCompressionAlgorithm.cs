using SkyEditor.IO.Binary;

namespace SkyEditor.RomEditor.Models.Explorers.Compression
{
    /// <summary>
    /// Represents a container-based compression (or uncompressed framing) algorithm used in Explorers ROMs
    /// (e.g., AT4PX, AT4PN, PKDPX).
    /// </summary>
    public interface IExplorersCompressionAlgorithm
    {
        string Name { get; }

        /// <summary>
        /// Maximum uncompressed payload length supported by this algorithm.
        /// </summary>
        int MaxDecompressedSize { get; }

        bool CanDecompress(ReadOnlySpan<byte> data);

        Task<bool> CanDecompressAsync(IBinaryDataAccessor file);

        byte[] Decompress(ReadOnlySpan<byte> compressedData);

        Task<byte[]> DecompressAsync(IBinaryDataAccessor file);

        byte[] Compress(
            ReadOnlySpan<byte> decompressedData,
            PxCompLevel compressionLevel = PxCompLevel.Level3,
            bool zealousSearch = true);
    }

    /// <summary>
    /// Base implementation for magic-header-based Explorers compression containers.
    /// </summary>
    public abstract class MagicHeaderCompressionAlgorithm : IExplorersCompressionAlgorithm
    {
        public abstract string Name { get; }
        public virtual int MaxDecompressedSize => int.MaxValue;

        protected abstract ReadOnlySpan<byte> MagicBytes { get; }
        protected abstract int MinimumHeaderSize { get; }

        public virtual bool CanDecompress(ReadOnlySpan<byte> data)
        {
            return data.Length >= MinimumHeaderSize
                && data.Slice(0, MagicBytes.Length).SequenceEqual(MagicBytes);
        }

        public virtual async Task<bool> CanDecompressAsync(IBinaryDataAccessor file)
        {
            if (file == null || file.Length < MinimumHeaderSize)
            {
                return false;
            }

            var header = await file.ReadArrayAsync(0, MagicBytes.Length).ConfigureAwait(false);
            return header.AsSpan().SequenceEqual(MagicBytes);
        }

        public abstract byte[] Decompress(ReadOnlySpan<byte> compressedData);

        public virtual async Task<byte[]> DecompressAsync(IBinaryDataAccessor file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            var data = await file.ReadArrayAsync(0, (int)file.Length).ConfigureAwait(false);
            return Decompress(data);
        }

        public abstract byte[] Compress(
            ReadOnlySpan<byte> decompressedData,
            PxCompLevel compressionLevel = PxCompLevel.Level3,
            bool zealousSearch = true);
    }
}
