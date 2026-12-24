using SkiaSharp;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class KaoImage
    {
        public const int PaletteColorCount = 16;
        public const int PaletteSize = PaletteColorCount * 3; // 48 bytes (RGB)
        public const int PortraitWidth = 40;
        public const int PortraitHeight = 40;
        public const int DecompressedPayloadSize = 800; // 40x40 @ 4bpp

        /// <summary>
        /// 16-color RGB palette (48 bytes: 16 * (R, G, B)). Index 0 is transparent.
        /// </summary>
        public byte[] Palette { get; set; } = new byte[PaletteSize];

        /// <summary>
        /// Decompressed 4bpp tiled pixel data (800 bytes: 5x5 tiles of 8x8 pixels, 32 bytes/tile).
        /// </summary>
        public byte[] PixelData { get; set; } = new byte[DecompressedPayloadSize];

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

        public byte[] ToPngBytes(int scale = 1)
        {
            using var bmp = ToSKBitmap();
            if (scale <= 1)
            {
                using var img = SKImage.FromBitmap(bmp);
                using var data = img.Encode(SKEncodedImageFormat.Png, 100);
                return data.ToArray();
            }

            using var scaled = bmp.Resize(
                new SKImageInfo(PortraitWidth * scale, PortraitHeight * scale, SKColorType.Bgra8888, SKAlphaType.Unpremul),
                new SKSamplingOptions(SKFilterMode.Nearest, SKMipmapMode.None));
            using var scaledImg = SKImage.FromBitmap(scaled);
            using var scaledData = scaledImg.Encode(SKEncodedImageFormat.Png, 100);
            return scaledData.ToArray();
        }

        public static KaoImage FromSKBitmap(SKBitmap source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            using var resized = source.Width == PortraitWidth && source.Height == PortraitHeight
                ? null
                : source.Resize(new SKImageInfo(PortraitWidth, PortraitHeight, SKColorType.Bgra8888, SKAlphaType.Unpremul), SKSamplingOptions.Default);
            var bmp = resized ?? source;

            // Collect up to 15 opaque colors (index 0 is transparent)
            var palette = new List<SKColor> { SKColors.Transparent };
            var colorToIndex = new Dictionary<uint, byte>();
            var indices = new byte[PortraitWidth * PortraitHeight];

            for (int y = 0; y < PortraitHeight; y++)
            {
                for (int x = 0; x < PortraitWidth; x++)
                {
                    var c = bmp.GetPixel(x, y);
                    if (c.Alpha < 128)
                    {
                        indices[y * PortraitWidth + x] = 0;
                        continue;
                    }

                    uint rgbKey = ((uint)c.Red << 16) | ((uint)c.Green << 8) | c.Blue;
                    if (!colorToIndex.TryGetValue(rgbKey, out byte idx))
                    {
                        if (palette.Count < PaletteColorCount)
                        {
                            idx = (byte)palette.Count;
                            palette.Add(new SKColor(c.Red, c.Green, c.Blue, 255));
                            colorToIndex[rgbKey] = idx;
                        }
                        else
                        {
                            int bestIdx = 1;
                            int bestDist = int.MaxValue;
                            for (int p = 1; p < palette.Count; p++)
                            {
                                int dr = c.Red - palette[p].Red;
                                int dg = c.Green - palette[p].Green;
                                int db = c.Blue - palette[p].Blue;
                                int dist = dr * dr + dg * dg + db * db;
                                if (dist < bestDist)
                                {
                                    bestDist = dist;
                                    bestIdx = p;
                                }
                            }
                            idx = (byte)bestIdx;
                        }
                    }
                    indices[y * PortraitWidth + x] = idx;
                }
            }

            var result = new KaoImage();
            for (int i = 0; i < palette.Count; i++)
            {
                result.SetPaletteColor(i, palette[i]);
            }
            result.EncodeIndices(indices);
            return result;
        }
    }
}
