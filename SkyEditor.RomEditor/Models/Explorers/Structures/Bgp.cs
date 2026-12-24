using SkiaSharp;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Explorers.Structures.Compression;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class Bgp : IDisposable
    {
        private const int PaletteOffset = 0x20;
        private const int PaletteLength = 0x400;
        private const int MapOffset = 0x420;
        private const int MapLength = 0x600;
        private const int ImageDataOffset = 0xC40;

        public Bgp(byte[] rawData)
        {
            _rawData = rawData ?? throw new ArgumentNullException(nameof(rawData));
        }

        private byte[] _rawData;
        private SKBitmap? _image;

        public int Width => 256;
        public int Height => 192;

        private byte[] ImageData => _rawData.Length > ImageDataOffset
            ? _rawData.AsSpan(ImageDataOffset).ToArray()
            : Array.Empty<byte>();

        private byte[] MapData => _rawData.Length >= MapOffset + MapLength
            ? _rawData.AsSpan(MapOffset, MapLength).ToArray()
            : Array.Empty<byte>();

        private byte[] PaletteData => _rawData.Length >= PaletteOffset + PaletteLength
            ? _rawData.AsSpan(PaletteOffset, PaletteLength).ToArray()
            : Array.Empty<byte>();

        private List<byte[]> ChunkData
        {
            get
            {
                var imageData = ImageData;
                var chunks = new List<byte[]>();
                int chunkCount = Math.Min((int)Math.Floor((imageData.Length - 1) / 32.0), 0x1400);
                for (int count = 0; count <= chunkCount; count++)
                {
                    int offset = count * 32;
                    if (offset + 32 <= imageData.Length)
                    {
                        chunks.Add(imageData.AsSpan(offset, 32).ToArray());
                    }
                    else if (offset < imageData.Length)
                    {
                        chunks.Add(imageData.AsSpan(offset).ToArray());
                    }
                }
                return chunks;
            }
        }

        public static async Task<bool> IsOfType(IBinaryDataAccessor file)
        {
            if (file == null || !await At4px.IsOfType(file).ConfigureAwait(false))
            {
                return false;
            }

            try
            {
                var decompressed = await At4px.DecompressAsync(file).ConfigureAwait(false);
                return IsDecompressedBgp(decompressed);
            }
            catch
            {
                return false;
            }
        }

        private static bool IsDecompressedBgp(ReadOnlySpan<byte> data)
        {
            return data.Length >= ImageDataOffset
                && BinaryPrimitives.ReadInt32LittleEndian(data.Slice(0x00, 4)) == PaletteOffset
                && BinaryPrimitives.ReadInt32LittleEndian(data.Slice(0x04, 4)) == PaletteLength
                && BinaryPrimitives.ReadInt32LittleEndian(data.Slice(0x10, 4)) == MapOffset;
        }

        public static async Task<Bgp> OpenFile(string filename, IFileSystem provider)
        {
            using var file = new BinaryFile(filename, provider);
            return await OpenFile(file).ConfigureAwait(false);
        }

        public static async Task<Bgp> OpenFile(IBinaryDataAccessor file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            var data = await file.ReadArrayAsync(0, (int)file.Length).ConfigureAwait(false);
            var rawData = At4px.IsOfType(data)
                ? At4px.Decompress(data)
                : data;

            return new Bgp(rawData);
        }

        public byte[] ToBytes(PxCompLevel compressionLevel = PxCompLevel.Level3, bool zealousSearch = true)
        {
            return At4px.Compress(_rawData, compressionLevel, zealousSearch);
        }

        public async Task Save(string destination, IFileSystem provider, PxCompLevel compressionLevel = PxCompLevel.Level3, bool zealousSearch = true)
        {
            var compressed = ToBytes(compressionLevel, zealousSearch);
            await Task.Run(() => provider.WriteAllBytes(destination, compressed)).ConfigureAwait(false);
        }

        public SKBitmap GetImage()
        {
            _image ??= ProcessMapping(MapData, ChunkData, PaletteData);
            return _image;
        }

        public byte[] ToPngBytes()
        {
            var bitmap = GetImage();
            using var skImage = SKImage.FromBitmap(bitmap);
            using var data = skImage.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }

        public void LoadFromPng(byte[] pngBytes)
        {
            if (pngBytes == null)
            {
                throw new ArgumentNullException(nameof(pngBytes));
            }

            using var decoded = SKBitmap.Decode(pngBytes)
                ?? throw new InvalidDataException("Could not decode the selected PNG file.");

            if (decoded.Width != Width || decoded.Height != Height)
            {
                throw new InvalidDataException($"BGP images must be {Width}x{Height} pixels (got {decoded.Width}x{decoded.Height}).");
            }

            using var converted = ConvertFromBitmap(decoded);
            _rawData = converted._rawData;
            _image?.Dispose();
            _image = null;
        }

        private static SKBitmap ChunkToImage(byte[] data, byte[] palData, byte palIndex)
        {
            var bitmap = new SKBitmap(8, 8, SKColorType.Bgra8888, SKAlphaType.Unpremul);
            var colors = new List<byte>(data.Length * 2);
            foreach (var b in data)
            {
                colors.Add((byte)(b & 0xF));
                colors.Add((byte)((b >> 4) & 0xF));
            }

            int colorIndex = 0;
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    if (colors.Count <= colorIndex)
                    {
                        throw new InvalidDataException("The tile size is too small.");
                    }

                    bitmap.SetPixel(x, y, GetColor(colors[colorIndex], palData, palIndex));
                    colorIndex++;
                }
            }

            return bitmap;
        }

        private static SKColor GetColor(byte colorIndex, byte[] palData, byte palNumber)
        {
            int offset = palNumber * 64 + colorIndex * 4;
            byte r = palData[offset + 0];
            byte g = palData[offset + 1];
            byte b = palData[offset + 2];
            return new SKColor(r, g, b, 255);
        }

        private static SKBitmap ProcessMapping(byte[] mapData, List<byte[]> chunks, byte[] palData)
        {
            var image = new SKBitmap(256, 192, SKColorType.Bgra8888, SKAlphaType.Unpremul);
            using var canvas = new SKCanvas(image);
            canvas.Clear(SKColors.Transparent);

            int dataIndex = 0;
            for (int y = 0; y < 24; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    ushort index = (ushort)(mapData[dataIndex * 2] | ((mapData[dataIndex * 2 + 1] & 0x03) << 8));
                    if (index > 0 && index - 1 < chunks.Count)
                    {
                        byte palette = (byte)((mapData[dataIndex * 2 + 1] >> 4) & 0x0F);
                        using var tile = ChunkToImage(chunks[index - 1], palData, palette);

                        bool flipX = (mapData[dataIndex * 2 + 1] & 4) == 4;
                        bool flipY = (mapData[dataIndex * 2 + 1] & 8) == 8;

                        canvas.Save();
                        canvas.Translate(x * 8 + (flipX ? 8 : 0), y * 8 + (flipY ? 8 : 0));
                        canvas.Scale(flipX ? -1 : 1, flipY ? -1 : 1);
                        using var tileImage = SKImage.FromBitmap(tile);
                        canvas.DrawImage(tileImage, 0, 0, SKSamplingOptions.Default);
                        canvas.Restore();
                    }
                    dataIndex++;
                }
            }

            return image;
        }

        /// <summary>
        /// Creates a new <see cref="Bgp"/> from a 256x192 <see cref="SKBitmap"/>.
        /// Each 8x8 tile must use 1 of 16 palettes, each with 16 colors.
        /// Throws <see cref="InvalidDataException"/> if there is not enough room in the palette for all colors.
        /// </summary>
        public static Bgp ConvertFromBitmap(SKBitmap image, bool checkForTransform = false)
        {
            if (image == null)
            {
                throw new ArgumentNullException(nameof(image));
            }

            var mapData = new byte[0x820];
            var chunks = new byte[0x7FE0];
            var paletteMaster = new Palette();
            var localPaletteList = new List<List<SKColor>>();

            for (int y = 0; y < 24; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    var colors = new List<SKColor>();
                    for (int y2 = 0; y2 < 8; y2++)
                    {
                        for (int x2 = 0; x2 < 8; x2++)
                        {
                            SKColor c = image.GetPixel(x * 8 + x2, y * 8 + y2);
                            if (!colors.Contains(c))
                            {
                                colors.Add(c);
                            }
                        }
                    }
                    localPaletteList.Add(colors);
                }
            }

            localPaletteList.Sort((x, y) => y.Count - x.Count);
            foreach (var localPalette in localPaletteList)
            {
                paletteMaster.GetPaletteOffset(localPalette);
            }

            for (int y = 0; y < 24; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    int chunkIndex = (y * 32) + x;

                    var colors = new List<SKColor>();
                    for (int y2 = 0; y2 < 8; y2++)
                    {
                        for (int x2 = 0; x2 < 8; x2++)
                        {
                            SKColor c = image.GetPixel(x * 8 + x2, y * 8 + y2);
                            if (!colors.Contains(c))
                            {
                                colors.Add(c);
                            }
                        }
                    }

                    byte paletteOffset = paletteMaster.GetPaletteOffset(colors);

                    byte[] chunkIndexBytes = BitConverter.GetBytes(chunkIndex + 1);
                    mapData[chunkIndex * 2 + 0] = chunkIndexBytes[0];
                    mapData[chunkIndex * 2 + 1] = (byte)((chunkIndexBytes[1] & 0x03) | ((paletteOffset & 0x0F) << 4));

                    var localPalette = paletteMaster.GetLocalPalette(paletteOffset);
                    var colorList = new List<byte>(64);
                    for (int y2 = 0; y2 < 8; y2++)
                    {
                        for (int x2 = 0; x2 < 8; x2++)
                        {
                            int colorIndex = localPalette.Colors.IndexOf(image.GetPixel(x * 8 + x2, y * 8 + y2));
                            if (colorIndex == -1)
                            {
                                colorIndex = 0;
                            }
                            colorList.Add((byte)colorIndex);
                        }
                    }

                    for (int count = 0; count < 32; count++)
                    {
                        chunks[chunkIndex * 32 + count] = (byte)((colorList[count * 2] & 0x0F) | ((colorList[count * 2 + 1] & 0x0F) << 4));
                    }
                }
            }

            var fileOutput = new List<byte>(0x20 + PaletteLength + mapData.Length + chunks.Length)
            {
                // Header line 1
                0x20, 0x00, 0x00, 0x00,
                0x00, 0x04, 0x00, 0x00,
                0x20, 0x0C, 0x00, 0x00,
                0x00, 0x80, 0x00, 0x00,
                // Header line 2
                0x20, 0x04, 0x00, 0x00,
                0x00, 0x08, 0x00, 0x00,
                0x01, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00
            };

            fileOutput.AddRange(paletteMaster.ToBytes());
            fileOutput.AddRange(mapData);
            fileOutput.AddRange(chunks);

            return new Bgp(fileOutput.ToArray());
        }

        public void Dispose()
        {
            _image?.Dispose();
            _image = null;
            GC.SuppressFinalize(this);
        }

        private sealed class Palette
        {
            public List<SKColor?> Colors { get; private set; }

            public Palette()
            {
                Colors = new List<SKColor?>(256);
                for (int count = 0; count < 256; count++)
                {
                    Colors.Add(null);
                }
            }

            private Palette(List<SKColor?> colors)
            {
                Colors = colors;
            }

            public byte[] ToBytes()
            {
                var paletteData = new byte[PaletteLength];
                for (int count = 0; count < paletteData.Length; count += 4)
                {
                    int colorNum = count / 4;
                    SKColor color = Colors[colorNum] ?? SKColors.Black;
                    Colors[colorNum] = color;
                    paletteData[count + 0] = color.Red;
                    paletteData[count + 1] = color.Green;
                    paletteData[count + 2] = color.Blue;
                    paletteData[count + 3] = 0x80;
                }
                return paletteData;
            }

            public byte GetPaletteOffset(List<SKColor> localPalette)
            {
                int foundIndex = -1;
                for (int i = 0; i < 16; i++)
                {
                    var part = Colors.GetRange(i * 16, 16);
                    bool isMatch = true;
                    var missing = new List<SKColor>();
                    var nullOffsets = new List<int>();

                    for (int count = 0; count < part.Count; count++)
                    {
                        if (!part[count].HasValue)
                        {
                            nullOffsets.Add(count);
                        }
                    }

                    foreach (var color in localPalette)
                    {
                        if (!part.Contains(color))
                        {
                            isMatch = false;
                            missing.Add(color);
                        }
                    }

                    if (isMatch)
                    {
                        foundIndex = i;
                    }
                    else if (nullOffsets.Count >= missing.Count)
                    {
                        for (int count = 0; count < missing.Count; count++)
                        {
                            part[nullOffsets[count]] = missing[count];
                        }
                        for (int count = 0; count < part.Count; count++)
                        {
                            Colors[i * 16 + count] = part[count];
                        }
                        foundIndex = i;
                    }

                    if (foundIndex > -1)
                    {
                        break;
                    }
                }

                if (foundIndex == -1)
                {
                    throw new InvalidDataException("There was not enough space in the palette for all the colors.");
                }

                return (byte)foundIndex;
            }

            public Palette GetLocalPalette(byte paletteIndex)
            {
                var part = Colors.GetRange(paletteIndex * 16, 16);
                return new Palette(part);
            }
        }
    }
}
