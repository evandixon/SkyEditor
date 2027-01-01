// Ported from PsyCommando's ppmdu (src/ppmdu/fmts/pkdpx.hpp & pkdpx.cpp)
// Original license: Creative Commons 0 (Public Domain)

using SkyEditor.IO.Binary;
using System.Buffers.Binary;

namespace SkyEditor.RomEditor.Models.Explorers.Compression
{
    public struct PkdpxHeader
    {
        public const int MagicLength = 5;
        public const int NbFlags = 9;
        public const int HeaderSize = 20;

        public static ReadOnlySpan<byte> MagicBytes => "PKDPX"u8;

        public ushort CompressedSize { get; set; }
        public byte[] FlagList { get; set; }
        public uint DecompressedSize { get; set; }

        public static PkdpxHeader Read(ReadOnlySpan<byte> data)
        {
            if (data.Length < HeaderSize)
            {
                throw new InvalidDataException($"PKDPX data is too short ({data.Length} bytes; expected at least {HeaderSize}).");
            }

            if (!data.Slice(0, MagicLength).SequenceEqual(MagicBytes))
            {
                throw new InvalidDataException("Invalid PKDPX magic header.");
            }

            ushort compressedSize = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(MagicLength, 2));
            byte[] flagList = data.Slice(MagicLength + 2, NbFlags).ToArray();
            uint decompressedSize = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(MagicLength + 2 + NbFlags, 4));

            return new PkdpxHeader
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
            BinaryPrimitives.WriteUInt32LittleEndian(destination.Slice(MagicLength + 2 + NbFlags, 4), DecompressedSize);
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

        public static PkdpxHeader FromPxInfo(PxInfoHeader pxInfo)
        {
            int totalCompressedSize = pxInfo.CompressedSize + HeaderSize;
            if (totalCompressedSize > ushort.MaxValue)
            {
                throw new OverflowException($"Total PKDPX compressed size ({totalCompressedSize}) exceeds UInt16.MaxValue ({ushort.MaxValue}).");
            }

            return new PkdpxHeader
            {
                CompressedSize = (ushort)totalCompressedSize,
                FlagList = pxInfo.ControlFlags,
                DecompressedSize = pxInfo.DecompressedSize
            };
        }
    }

    public static class Pkdpx
    {
        public static IExplorersCompressionAlgorithm Algorithm { get; } = new PkdpxAlgorithm();

        public static bool IsOfType(ReadOnlySpan<byte> data) => Algorithm.CanDecompress(data);

        public static Task<bool> IsOfType(IBinaryDataAccessor file) => Algorithm.CanDecompressAsync(file);

        public static byte[] Decompress(ReadOnlySpan<byte> compressedData) => Algorithm.Decompress(compressedData);

        public static Task<byte[]> DecompressAsync(IBinaryDataAccessor file) => Algorithm.DecompressAsync(file);

        public static byte[] Compress(
            ReadOnlySpan<byte> decompressedData,
            PxCompLevel compressionLevel = PxCompLevel.Level3,
            bool zealousSearch = true)
            => Algorithm.Compress(decompressedData, compressionLevel, zealousSearch);

        private sealed class PkdpxAlgorithm : MagicHeaderCompressionAlgorithm
        {
            public override string Name => "PKDPX";
            protected override ReadOnlySpan<byte> MagicBytes => PkdpxHeader.MagicBytes;
            protected override int MinimumHeaderSize => PkdpxHeader.HeaderSize;

            public override byte[] Decompress(ReadOnlySpan<byte> compressedData)
            {
                var header = PkdpxHeader.Read(compressedData);
                var pxInfo = header.ToPxInfo();
                return PxCompression.DecompressPx(pxInfo, compressedData.Slice(PkdpxHeader.HeaderSize));
            }

            public override byte[] Compress(
                ReadOnlySpan<byte> decompressedData,
                PxCompLevel compressionLevel = PxCompLevel.Level3,
                bool zealousSearch = true)
            {
                byte[] pxCompressed = PxCompression.CompressPx(decompressedData, out var pxInfo, compressionLevel, zealousSearch);
                var header = PkdpxHeader.FromPxInfo(pxInfo);

                var result = new byte[PkdpxHeader.HeaderSize + pxCompressed.Length];
                header.Write(result.AsSpan(0, PkdpxHeader.HeaderSize));
                pxCompressed.CopyTo(result, PkdpxHeader.HeaderSize);
                return result;
            }
        }
    }
}
