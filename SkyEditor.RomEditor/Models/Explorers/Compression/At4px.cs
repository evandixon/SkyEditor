// Ported from PsyCommando's ppmdu (src/ppmdu/fmts/at4px.hpp & at4px.cpp)
// Original license: Creative Commons 0 (Public Domain)

using SkyEditor.IO.Binary;
using System;
using System.Buffers.Binary;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Compression
{
    public struct At4pxHeader
    {
        public const int MagicLength = 5;
        public const int NbFlags = 9;
        public const int HeaderSize = 18;

        public static ReadOnlySpan<byte> MagicBytes => "AT4PX"u8;

        public ushort CompressedSize { get; set; }
        public byte[] FlagList { get; set; }
        public ushort DecompressedSize { get; set; }

        public static At4pxHeader Read(ReadOnlySpan<byte> data)
        {
            if (data.Length < HeaderSize)
            {
                throw new InvalidDataException($"AT4PX data is too short ({data.Length} bytes; expected at least {HeaderSize}).");
            }

            if (!data.Slice(0, MagicLength).SequenceEqual(MagicBytes))
            {
                throw new InvalidDataException("Invalid AT4PX magic header.");
            }

            ushort compressedSize = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(MagicLength, 2));
            byte[] flagList = data.Slice(MagicLength + 2, NbFlags).ToArray();
            ushort decompressedSize = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(MagicLength + 2 + NbFlags, 2));

            return new At4pxHeader
            {
                CompressedSize = compressedSize,
                FlagList = flagList,
                DecompressedSize = decompressedSize
            };
        }

        public readonly void Write(Span<byte> destination)
        {
            if (destination.Length < HeaderSize)
            {
                throw new ArgumentException($"Destination buffer must be at least {HeaderSize} bytes.", nameof(destination));
            }
            if (FlagList == null || FlagList.Length != NbFlags)
            {
                throw new InvalidOperationException($"FlagList must contain {NbFlags} elements.");
            }

            MagicBytes.CopyTo(destination.Slice(0, MagicLength));
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(MagicLength, 2), CompressedSize);
            FlagList.AsSpan().CopyTo(destination.Slice(MagicLength + 2, NbFlags));
            BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(MagicLength + 2 + NbFlags, 2), DecompressedSize);
        }

        public readonly PxInfoHeader ToPxInfo()
        {
            return new PxInfoHeader
            {
                CompressedSize = (ushort)(CompressedSize - HeaderSize),
                ControlFlags = FlagList,
                DecompressedSize = DecompressedSize
            };
        }

        public static At4pxHeader FromPxInfo(PxInfoHeader pxInfo)
        {
            if (pxInfo.DecompressedSize > ushort.MaxValue)
            {
                throw new OverflowException($"Decompressed size ({pxInfo.DecompressedSize}) exceeds UInt16.MaxValue ({ushort.MaxValue}) for AT4PX.");
            }

            int totalCompressedSize = pxInfo.CompressedSize + HeaderSize;
            if (totalCompressedSize > ushort.MaxValue)
            {
                throw new OverflowException($"Total AT4PX compressed size ({totalCompressedSize}) exceeds UInt16.MaxValue ({ushort.MaxValue}).");
            }

            return new At4pxHeader
            {
                CompressedSize = (ushort)totalCompressedSize,
                FlagList = pxInfo.ControlFlags,
                DecompressedSize = (ushort)pxInfo.DecompressedSize
            };
        }
    }

    public static class At4px
    {
        public static IExplorersCompressionAlgorithm Algorithm { get; } = new At4pxAlgorithm();

        public static bool IsOfType(ReadOnlySpan<byte> data) => Algorithm.CanDecompress(data);

        public static Task<bool> IsOfType(IBinaryDataAccessor file) => Algorithm.CanDecompressAsync(file);

        public static byte[] Decompress(ReadOnlySpan<byte> compressedData) => Algorithm.Decompress(compressedData);

        public static Task<byte[]> DecompressAsync(IBinaryDataAccessor file) => Algorithm.DecompressAsync(file);

        public static byte[] Compress(
            ReadOnlySpan<byte> decompressedData,
            PxCompLevel compressionLevel = PxCompLevel.Level3,
            bool zealousSearch = true)
            => Algorithm.Compress(decompressedData, compressionLevel, zealousSearch);

        private sealed class At4pxAlgorithm : MagicHeaderCompressionAlgorithm
        {
            public override string Name => "AT4PX";
            public override int MaxDecompressedSize => ushort.MaxValue;
            protected override ReadOnlySpan<byte> MagicBytes => At4pxHeader.MagicBytes;
            protected override int MinimumHeaderSize => At4pxHeader.HeaderSize;

            public override byte[] Decompress(ReadOnlySpan<byte> compressedData)
            {
                var header = At4pxHeader.Read(compressedData);
                var pxInfo = header.ToPxInfo();
                return PxCompression.DecompressPx(pxInfo, compressedData.Slice(At4pxHeader.HeaderSize));
            }

            public override byte[] Compress(
                ReadOnlySpan<byte> decompressedData,
                PxCompLevel compressionLevel = PxCompLevel.Level3,
                bool zealousSearch = true)
            {
                if (decompressedData.Length > ushort.MaxValue)
                {
                    throw new OverflowException($"AT4PX Compression Error: Decompressed size ({decompressedData.Length}) exceeds UInt16.MaxValue ({ushort.MaxValue}).");
                }

                byte[] pxCompressed = PxCompression.CompressPx(decompressedData, out var pxInfo, compressionLevel, zealousSearch);
                var header = At4pxHeader.FromPxInfo(pxInfo);

                var result = new byte[At4pxHeader.HeaderSize + pxCompressed.Length];
                header.Write(result.AsSpan(0, At4pxHeader.HeaderSize));
                pxCompressed.CopyTo(result, At4pxHeader.HeaderSize);
                return result;
            }
        }
    }
}
