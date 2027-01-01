using SkiaSharp;

namespace SkyEditor.RomEditor.Models.Explorers.Graphics
{
    /// <summary>
    /// Shared SkiaSharp bitmap helpers for Explorers graphics models.
    /// </summary>
    public static class SkiaBitmapExtensions
    {
        public static readonly SKSamplingOptions NearestNeighborSampling = new(SKFilterMode.Nearest, SKMipmapMode.None);

        public static SKBitmap CreateBgraBitmap(int width, int height)
        {
            return new SKBitmap(width, height, SKColorType.Bgra8888, SKAlphaType.Unpremul);
        }

        public static SKBitmap ScaleNearest(this SKBitmap bitmap, int scale)
        {
            if (bitmap == null)
            {
                throw new ArgumentNullException(nameof(bitmap));
            }

            if (scale <= 1)
            {
                return bitmap.Copy();
            }

            return bitmap.Resize(
                new SKImageInfo(bitmap.Width * scale, bitmap.Height * scale, SKColorType.Bgra8888, SKAlphaType.Unpremul),
                NearestNeighborSampling);
        }

        public static byte[] ToPngBytes(this SKBitmap bitmap, int scale = 1)
        {
            if (bitmap == null)
            {
                throw new ArgumentNullException(nameof(bitmap));
            }

            if (scale <= 1)
            {
                return EncodePngCore(bitmap);
            }

            using var scaled = bitmap.ScaleNearest(scale);
            return EncodePngCore(scaled);
        }

        private static byte[] EncodePngCore(SKBitmap bitmap)
        {
            using var image = SKImage.FromBitmap(bitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }
    }
}
