using SkiaSharp;
using SkyEditor.RomEditor.Models.Explorers.Graphics;

namespace SkyEditor.RomEditor.Models.Explorers.Font
{
    public class KaoImage
    {
        public const int PaletteColorCount = 16;
        public const int PaletteSize = PaletteColorCount * 3; // 48 bytes (RGB)
        public const int PortraitWidth = 40;
        public const int PortraitHeight = 40;
        public const int DecompressedPayloadSize = 800; // 40x40 @ 4bpp
        private const int TilesX = PortraitWidth / TileCodec.TileSize;
        private const int TilesY = PortraitHeight / TileCodec.TileSize;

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

            return PaletteEncoding.ReadRgb24(Palette, index, transparentIndex0: true);
        }

        public void SetPaletteColor(int index, SKColor color)
        {
            if (index < 0 || index >= PaletteColorCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            PaletteEncoding.WriteRgb24(Palette, index, color);
        }

        /// <summary>
        /// Decodes the 5x5 tiled 4bpp portrait into a 40x40 row-major array of palette indices (0..15).
        /// </summary>
        public byte[] DecodeIndices()
        {
            var indices = new byte[PortraitWidth * PortraitHeight];
            TileCodec.DecodeTiled4bpp(PixelData, TilesX, TilesY, indices);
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
            TileCodec.EncodeTiled4bpp(indices, PortraitWidth, PortraitHeight, TilesX, TilesY, PixelData);
        }

        public SKBitmap ToSKBitmap()
        {
            var bitmap = SkiaBitmapExtensions.CreateBgraBitmap(PortraitWidth, PortraitHeight);
            bitmap.Erase(SKColors.Transparent);

            Span<SKColor> palette = stackalloc SKColor[PaletteColorCount];
            for (int i = 0; i < PaletteColorCount; i++)
            {
                palette[i] = PaletteEncoding.ReadRgb24(Palette, i, transparentIndex0: true);
            }

            TileCodec.BlitTiledToBgra(
                PixelData,
                TilesX,
                TilesY,
                is8bpp: false,
                palette,
                bitmap.GetPixelSpan(),
                bitmap.RowBytes,
                PortraitWidth,
                PortraitHeight,
                transparentIndex0: true);

            return bitmap;
        }

        public byte[] ToPngBytes(int scale = 1)
        {
            using var bmp = ToSKBitmap();
            return bmp.ToPngBytes(scale);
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

            var paletteBuilder = new IndexedPaletteBuilder(PaletteColorCount, reserveTransparentIndex0: true);
            SKColor[] pixels = bmp.Pixels;
            var indices = new byte[PortraitWidth * PortraitHeight];
            for (int i = 0; i < indices.Length; i++)
            {
                indices[i] = paletteBuilder.GetOrAddColor(pixels[i]);
            }

            var result = new KaoImage();
            for (int i = 0; i < paletteBuilder.Colors.Count; i++)
            {
                result.SetPaletteColor(i, paletteBuilder.Colors[i]);
            }
            result.EncodeIndices(indices);
            return result;
        }
    }
}
