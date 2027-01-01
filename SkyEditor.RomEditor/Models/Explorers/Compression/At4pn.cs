using SkyEditor.IO.Binary;
using System.Buffers.Binary;

namespace SkyEditor.RomEditor.Models.Explorers.Compression
{
    public struct At4pnHeader
    {
        public const int MagicLength = 5;
        public const int HeaderSize = 7;

        public static ReadOnlySpan<byte> MagicBytes => "AT4PN"u8;

        /// <summary>
        /// Length of the raw uncompressed payload immediately following the 7-byte header.
        /// </summary>
        public ushort DataLength { get; set; }

        public static At4pnHeader Read(ReadOnlySpan<byte> data)
        {
            if (data.Length < HeaderSize)
            {
                throw new InvalidDataException($"AT4PN data is too short ({data.Length} bytes; expected at least {HeaderSize}).");
            }

            if (!data.Slice(0, MagicLength).SequenceEqual(MagicBytes))
            {
                throw new InvalidDataException("Invalid AT4PN magic header.");
            }

            ushort dataLength = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(MagicLength, 2));
            return new At4pnHeader
            {
                DataLength = dataLength
            };
        }

        public readonly void Write(Span<byte> destination)
        {
            if (destination.Length < HeaderSize)
            {
                throw new ArgumentException($"Destination buffer must be at least {HeaderSize} bytes.", nameof(destination));
            }

            MagicBytes.CopyTo(destination.Slice(0, MagicLength));
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(MagicLength, 2), DataLength);
        }
    }

    /// <summary>
    /// Uncompressed framing variant of AT4PX ("AT4PN" + 2-byte LE payload length + raw data).
    /// </summary>
    public static class At4pn
    {
        public static IExplorersCompressionAlgorithm Algorithm { get; } = new At4pnAlgorithm();

        public static bool IsOfType(ReadOnlySpan<byte> data) => Algorithm.CanDecompress(data);

        public static Task<bool> IsOfType(IBinaryDataAccessor file) => Algorithm.CanDecompressAsync(file);

        public static byte[] Decompress(ReadOnlySpan<byte> compressedData) => Algorithm.Decompress(compressedData);

        public static Task<byte[]> DecompressAsync(IBinaryDataAccessor file) => Algorithm.DecompressAsync(file);

        public static byte[] Compress(ReadOnlySpan<byte> decompressedData) => Algorithm.Compress(decompressedData);

        private sealed class At4pnAlgorithm : MagicHeaderCompressionAlgorithm
        {
            public override string Name => "AT4PN";
            public override int MaxDecompressedSize => ushort.MaxValue;
            protected override ReadOnlySpan<byte> MagicBytes => At4pnHeader.MagicBytes;
            protected override int MinimumHeaderSize => At4pnHeader.HeaderSize;

            public override byte[] Decompress(ReadOnlySpan<byte> compressedData)
            {
                var header = At4pnHeader.Read(compressedData);
                int requiredLength = At4pnHeader.HeaderSize + header.DataLength;
                if (compressedData.Length < requiredLength)
                {
                    throw new InvalidDataException(
                        $"AT4PN data is truncated ({compressedData.Length} bytes; expected at least {requiredLength}).");
                }

                return compressedData.Slice(At4pnHeader.HeaderSize, header.DataLength).ToArray();
            }

            public override byte[] Compress(
                ReadOnlySpan<byte> decompressedData,
                PxCompLevel compressionLevel = PxCompLevel.Level3,
                bool zealousSearch = true)
            {
                if (decompressedData.Length > ushort.MaxValue)
                {
                    throw new OverflowException($"AT4PN Error: Data size ({decompressedData.Length}) exceeds UInt16.MaxValue ({ushort.MaxValue}).");
                }

                var header = new At4pnHeader
                {
                    DataLength = (ushort)decompressedData.Length
                };

                var result = new byte[At4pnHeader.HeaderSize + decompressedData.Length];
                header.Write(result.AsSpan(0, At4pnHeader.HeaderSize));
                decompressedData.CopyTo(result.AsSpan(At4pnHeader.HeaderSize));
                return result;
            }
        }
    }
}
