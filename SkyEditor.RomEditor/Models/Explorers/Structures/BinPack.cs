// Ported from PsyCommando's ppmdu (src/ppmdu/fmts/pack_file.hpp & pack_file.cpp)
// Original license: Creative Commons 0 (Public Domain)

using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class BinPack
    {
        private const int HeaderSize = 8;
        private const int TocEntrySize = 8;
        private const int TocDelimiterSize = 8;
        private const int Alignment = 16;
        private const byte PaddingByte = 0xFF;

        public List<byte[]> SubFiles { get; set; } = new List<byte[]>();

        /// <summary>
        /// Optional forced offset for the first subfile. When greater than the minimum padded header size,
        /// extra 0xFF padding is written between the TOC and the first subfile.
        /// </summary>
        public uint ForcedFirstFileOffset { get; set; }

        public BinPack()
        {
        }

        public BinPack(IEnumerable<byte[]> subFiles)
        {
            SubFiles = new List<byte[]>(subFiles);
        }

        public static BinPack FromBytes(byte[] rawData)
        {
            if (rawData == null)
            {
                throw new ArgumentNullException(nameof(rawData));
            }
            if (rawData.Length < HeaderSize)
            {
                throw new InvalidDataException($"BinPack data is too short ({rawData.Length} bytes).");
            }

            uint zeros = BinaryPrimitives.ReadUInt32LittleEndian(rawData.AsSpan(0, 4));
            if (zeros != 0)
            {
                throw new InvalidDataException($"Invalid BinPack header: expected 0 at offset 0, got 0x{zeros:X8}.");
            }

            uint nbFiles = BinaryPrimitives.ReadUInt32LittleEndian(rawData.AsSpan(4, 4));
            int tocEnd = HeaderSize + checked((int)nbFiles * TocEntrySize);
            if (rawData.Length < tocEnd)
            {
                throw new InvalidDataException($"BinPack data is too short for {nbFiles} TOC entries.");
            }

            var result = new BinPack();
            uint expectedHeaderSize = PredictHeaderSizeWithPadding(nbFiles);

            for (int i = 0; i < nbFiles; i++)
            {
                int entryOffset = HeaderSize + i * TocEntrySize;
                uint fileOffset = BinaryPrimitives.ReadUInt32LittleEndian(rawData.AsSpan(entryOffset, 4));
                uint fileLength = BinaryPrimitives.ReadUInt32LittleEndian(rawData.AsSpan(entryOffset + 4, 4));

                if (i == 0 && fileOffset > expectedHeaderSize)
                {
                    result.ForcedFirstFileOffset = fileOffset;
                }

                if ((ulong)fileOffset + fileLength > (ulong)rawData.Length)
                {
                    throw new InvalidDataException($"BinPack entry {i} (offset 0x{fileOffset:X}, length {fileLength}) exceeds file size ({rawData.Length}).");
                }

                var subFile = new byte[fileLength];
                Buffer.BlockCopy(rawData, (int)fileOffset, subFile, 0, (int)fileLength);
                result.SubFiles.Add(subFile);
            }

            return result;
        }

        public static async Task<BinPack> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData);
        }

        public byte[] ToByteArray()
        {
            uint nbFiles = (uint)SubFiles.Count;
            uint minHeaderWithPadding = PredictHeaderSizeWithPadding(nbFiles);
            uint firstFileOffset = ForcedFirstFileOffset > minHeaderWithPadding
                ? ForcedFirstFileOffset
                : minHeaderWithPadding;

            var toc = new (uint Offset, uint Length)[SubFiles.Count];
            uint currentOffset = firstFileOffset;
            for (int i = 0; i < SubFiles.Count; i++)
            {
                uint length = (uint)SubFiles[i].Length;
                toc[i] = (currentOffset, length);
                currentOffset = AlignTo16(currentOffset + length);
            }

            var output = new byte[currentOffset];
            var span = output.AsSpan();

            // Header
            BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(0, 4), 0);
            BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(4, 4), nbFiles);

            // TOC
            for (int i = 0; i < toc.Length; i++)
            {
                int pos = HeaderSize + i * TocEntrySize;
                BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(pos, 4), toc[i].Offset);
                BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(pos + 4, 4), toc[i].Length);
            }

            // 8-byte zero delimiter
            int delimStart = HeaderSize + toc.Length * TocEntrySize;
            span.Slice(delimStart, TocDelimiterSize).Clear();

            // Header 0xFF padding
            int headerPaddingStart = delimStart + TocDelimiterSize;
            if (firstFileOffset > headerPaddingStart)
            {
                span.Slice(headerPaddingStart, (int)firstFileOffset - headerPaddingStart).Fill(PaddingByte);
            }

            // Subfiles + 16-byte 0xFF alignment padding
            for (int i = 0; i < SubFiles.Count; i++)
            {
                var subFile = SubFiles[i];
                int offset = (int)toc[i].Offset;
                subFile.CopyTo(span.Slice(offset, subFile.Length));

                int nextAligned = (int)AlignTo16((uint)(offset + subFile.Length));
                int padLen = nextAligned - (offset + subFile.Length);
                if (padLen > 0)
                {
                    span.Slice(offset + subFile.Length, padLen).Fill(PaddingByte);
                }
            }

            return output;
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }

        private static uint PredictHeaderSize(uint nbSubFiles)
        {
            return HeaderSize + nbSubFiles * TocEntrySize + TocDelimiterSize;
        }

        private static uint PredictHeaderSizeWithPadding(uint nbSubFiles)
        {
            return AlignTo16(PredictHeaderSize(nbSubFiles));
        }

        private static uint AlignTo16(uint value)
        {
            uint rem = value % Alignment;
            return rem == 0 ? value : value + (Alignment - rem);
        }
    }
}
