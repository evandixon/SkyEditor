using SkiaSharp;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.RomEditor.Models.Explorers.Structures.Compression;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    /// <summary>
    /// Represents FONT/kaomado.kao (Pokémon portrait archive).
    /// </summary>
    public class Kao
    {
        public const int SubEntriesPerPokemon = 40;
        public const int NullHeaderSize = SubEntriesPerPokemon * 4; // 160 bytes
        public const int PaletteColorCount = 16;
        public const int PaletteSize = PaletteColorCount * 3; // 48 bytes (RGB)
        public const int PortraitWidth = 40;
        public const int PortraitHeight = 40;
        public const int DecompressedPayloadSize = 800; // 40x40 @ 4bpp

        public class KaoImage
        {
            /// <summary>
            /// 16-color RGB palette (48 bytes: 16 * (R, G, B)). Index 0 is transparent.
            /// </summary>
            public byte[] Palette { get; set; } = new byte[PaletteSize];

            /// <summary>
            /// Decompressed 4bpp tiled pixel data (800 bytes: 5x5 tiles of 8x8 pixels, 32 bytes/tile).
            /// </summary>
            public byte[] PixelData { get; set; } = new byte[DecompressedPayloadSize];

            /// <summary>
            /// Whether to use PKDPX instead of AT4PX when compressing.
            /// </summary>
            public bool UsePkdpx { get; set; }

            public SKColor GetPaletteColor(int index)
            {
                if (index < 0 || index >= PaletteColorCount)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }

                int offset = index * 3;
                byte a = index == 0 ? (byte)0 : (byte)255;
                return new SKColor(Palette[offset], Palette[offset + 1], Palette[offset + 2], a);
            }

            public void SetPaletteColor(int index, SKColor color)
            {
                if (index < 0 || index >= PaletteColorCount)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }

                int offset = index * 3;
                Palette[offset] = color.Red;
                Palette[offset + 1] = color.Green;
                Palette[offset + 2] = color.Blue;
            }

            /// <summary>
            /// Decodes the 5x5 tiled 4bpp portrait into a 40x40 row-major array of palette indices (0..15).
            /// </summary>
            public byte[] DecodeIndices()
            {
                var indices = new byte[PortraitWidth * PortraitHeight];
                const int tilesX = 5;
                const int tilesY = 5;
                const int tileDim = 8;
                const int bytesPerTile = 32;

                for (int ty = 0; ty < tilesY; ty++)
                {
                    for (int tx = 0; tx < tilesX; tx++)
                    {
                        int tileOffset = (ty * tilesX + tx) * bytesPerTile;
                        for (int py = 0; py < tileDim; py++)
                        {
                            for (int px = 0; px < tileDim; px += 2)
                            {
                                byte packed = PixelData[tileOffset + py * 4 + (px / 2)];
                                byte low = (byte)(packed & 0x0F);
                                byte high = (byte)((packed >> 4) & 0x0F);

                                int outY = ty * tileDim + py;
                                int outX = tx * tileDim + px;
                                indices[outY * PortraitWidth + outX] = low;
                                indices[outY * PortraitWidth + outX + 1] = high;
                            }
                        }
                    }
                }

                return indices;
            }

            /// <summary>
            /// Encodes a 40x40 row-major array of palette indices (0..15) into 5x5 tiled 4bpp PixelData.
            /// </summary>
            public void EncodeIndices(ReadOnlySpan<byte> indices)
            {
                if (indices.Length != PortraitWidth * PortraitHeight)
                {
                    throw new ArgumentException($"Expected {PortraitWidth * PortraitHeight} pixel indices.", nameof(indices));
                }

                PixelData = new byte[DecompressedPayloadSize];
                const int tilesX = 5;
                const int tilesY = 5;
                const int tileDim = 8;
                const int bytesPerTile = 32;

                for (int ty = 0; ty < tilesY; ty++)
                {
                    for (int tx = 0; tx < tilesX; tx++)
                    {
                        int tileOffset = (ty * tilesX + tx) * bytesPerTile;
                        for (int py = 0; py < tileDim; py++)
                        {
                            for (int px = 0; px < tileDim; px += 2)
                            {
                                int inY = ty * tileDim + py;
                                int inX = tx * tileDim + px;
                                byte low = (byte)(indices[inY * PortraitWidth + inX] & 0x0F);
                                byte high = (byte)(indices[inY * PortraitWidth + inX + 1] & 0x0F);
                                PixelData[tileOffset + py * 4 + (px / 2)] = (byte)(low | (high << 4));
                            }
                        }
                    }
                }
            }

            public SKBitmap ToSKBitmap()
            {
                var bitmap = new SKBitmap(PortraitWidth, PortraitHeight, SKColorType.Bgra8888, SKAlphaType.Unpremul);
                var indices = DecodeIndices();
                for (int y = 0; y < PortraitHeight; y++)
                {
                    for (int x = 0; x < PortraitWidth; x++)
                    {
                        bitmap.SetPixel(x, y, GetPaletteColor(indices[y * PortraitWidth + x]));
                    }
                }
                return bitmap;
            }

            public static KaoImage FromCompressedBytes(ReadOnlySpan<byte> data)
            {
                if (data.Length < PaletteSize)
                {
                    throw new InvalidDataException("KaoImage data is shorter than 48-byte palette.");
                }

                var image = new KaoImage();
                data.Slice(0, PaletteSize).CopyTo(image.Palette);

                var compressed = data.Slice(PaletteSize);
                if (At4px.IsOfType(compressed))
                {
                    image.UsePkdpx = false;
                    image.PixelData = At4px.Decompress(compressed);
                }
                else if (Pkdpx.IsOfType(compressed))
                {
                    image.UsePkdpx = true;
                    image.PixelData = Pkdpx.Decompress(compressed);
                }
                else
                {
                    throw new InvalidDataException("Unknown compression format in KaoImage (expected AT4PX or PKDPX).");
                }

                return image;
            }

            public byte[] ToCompressedBytes()
            {
                byte[] compressed = UsePkdpx
                    ? Pkdpx.Compress(PixelData)
                    : At4px.Compress(PixelData);

                var output = new byte[PaletteSize + compressed.Length];
                Palette.AsSpan(0, PaletteSize).CopyTo(output.AsSpan(0, PaletteSize));
                compressed.CopyTo(output.AsSpan(PaletteSize));
                return output;
            }
        }

        /// <summary>
        /// Portraits indexed by [pokemonIndex][subSlotIndex (0..39)]. Null elements represent empty slots.
        /// </summary>
        public List<KaoImage?[]> Entries { get; set; } = new List<KaoImage?[]>();

        public static Kao FromBytes(byte[] rawData)
        {
            if (rawData == null)
            {
                throw new ArgumentNullException(nameof(rawData));
            }
            if (rawData.Length < NullHeaderSize + SubEntriesPerPokemon * 4)
            {
                throw new InvalidDataException("kaomado.kao is too short.");
            }

            // Determine first_pointer from TOC starting at 0xA0
            int firstPointer = 0;
            for (int pos = NullHeaderSize; pos + 4 <= rawData.Length; pos += 4)
            {
                int val = BinaryPrimitives.ReadInt32LittleEndian(rawData.AsSpan(pos, 4));
                if (val > 0)
                {
                    firstPointer = val;
                    break;
                }
                if (pos == NullHeaderSize && val < 0)
                {
                    firstPointer = -val;
                    break;
                }
            }

            if (firstPointer < NullHeaderSize || firstPointer > rawData.Length)
            {
                throw new InvalidDataException($"Invalid kaomado.kao first_pointer: 0x{firstPointer:X}.");
            }

            int tocBytes = firstPointer - NullHeaderSize;
            int numEntries = tocBytes / (SubEntriesPerPokemon * 4);

            // Collect all positive pointers to determine slice bounds
            var allPositivePtrs = new List<int>();
            var rawPointers = new int[numEntries, SubEntriesPerPokemon];
            for (int e = 0; e < numEntries; e++)
            {
                for (int s = 0; s < SubEntriesPerPokemon; s++)
                {
                    int tocPos = NullHeaderSize + (e * SubEntriesPerPokemon + s) * 4;
                    int ptr = BinaryPrimitives.ReadInt32LittleEndian(rawData.AsSpan(tocPos, 4));
                    rawPointers[e, s] = ptr;
                    if (ptr > 0)
                    {
                        allPositivePtrs.Add(ptr);
                    }
                }
            }

            allPositivePtrs.Sort();
            var nextPtrMap = new Dictionary<int, int>();
            for (int i = 0; i < allPositivePtrs.Count; i++)
            {
                int cur = allPositivePtrs[i];
                if (!nextPtrMap.ContainsKey(cur))
                {
                    int next = rawData.Length;
                    for (int j = i + 1; j < allPositivePtrs.Count; j++)
                    {
                        if (allPositivePtrs[j] > cur)
                        {
                            next = allPositivePtrs[j];
                            break;
                        }
                    }
                    nextPtrMap[cur] = next;
                }
            }

            var result = new Kao();
            for (int e = 0; e < numEntries; e++)
            {
                var slots = new KaoImage?[SubEntriesPerPokemon];
                for (int s = 0; s < SubEntriesPerPokemon; s++)
                {
                    int ptr = rawPointers[e, s];
                    if (ptr > 0)
                    {
                        int end = nextPtrMap[ptr];
                        slots[s] = KaoImage.FromCompressedBytes(rawData.AsSpan(ptr, end - ptr));
                    }
                }
                result.Entries.Add(slots);
            }

            return result;
        }

        public static async Task<Kao> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData);
        }

        public byte[] ToByteArray()
        {
            int firstPointer = NullHeaderSize + Entries.Count * SubEntriesPerPokemon * 4;
            var toc = new int[Entries.Count * SubEntriesPerPokemon];
            var imageBlobs = new List<byte[]>();

            int currentOffset = firstPointer;
            int lastEndNeg = -firstPointer;

            for (int e = 0; e < Entries.Count; e++)
            {
                var slots = Entries[e];
                for (int s = 0; s < SubEntriesPerPokemon; s++)
                {
                    int tocIdx = e * SubEntriesPerPokemon + s;
                    var img = slots != null && s < slots.Length ? slots[s] : null;
                    if (img == null)
                    {
                        toc[tocIdx] = lastEndNeg;
                    }
                    else
                    {
                        byte[] blob = img.ToCompressedBytes();
                        toc[tocIdx] = currentOffset;
                        imageBlobs.Add(blob);
                        currentOffset += blob.Length;
                        lastEndNeg = -currentOffset;
                    }
                }
            }

            int paddedTotal = (currentOffset + 15) & ~15;
            var output = new byte[paddedTotal];
            var span = output.AsSpan();

            // 0x00000..0x0009F is already zero-filled
            for (int i = 0; i < toc.Length; i++)
            {
                BinaryPrimitives.WriteInt32LittleEndian(span.Slice(NullHeaderSize + i * 4, 4), toc[i]);
            }

            int writePos = firstPointer;
            foreach (var blob in imageBlobs)
            {
                blob.CopyTo(span.Slice(writePos, blob.Length));
                writePos += blob.Length;
            }

            return output;
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
