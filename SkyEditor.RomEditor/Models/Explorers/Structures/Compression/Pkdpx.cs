// Ported from PsyCommando's ppmdu (src/ppmdu/fmts/pkdpx.hpp & pkdpx.cpp)
// Original license: Creative Commons 0 (Public Domain)

using SkyEditor.IO.Binary;
using System.Buffers.Binary;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Compression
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
        public static bool IsOfType(ReadOnlySpan<byte> data)
        {
            return data.Length >= PkdpxHeader.HeaderSize
                && data.Slice(0, PkdpxHeader.MagicLength).SequenceEqual(PkdpxHeader.MagicBytes);
        }

        public static async Task<bool> IsOfType(IBinaryDataAccessor file)
        {
            if (file == null || file.Length < PkdpxHeader.HeaderSize)
            {
                return false;
            }

            var header = await file.ReadArrayAsync(0, PkdpxHeader.MagicLength).ConfigureAwait(false);
            return header.AsSpan().SequenceEqual(PkdpxHeader.MagicBytes);
        }

        public static byte[] Decompress(ReadOnlySpan<byte> compressedData)
        {
            var header = PkdpxHeader.Read(compressedData);
            var pxInfo = header.ToPxInfo();
            return PxCompression.DecompressPx(pxInfo, compressedData.Slice(PkdpxHeader.HeaderSize));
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

        public static byte[] Compress(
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
