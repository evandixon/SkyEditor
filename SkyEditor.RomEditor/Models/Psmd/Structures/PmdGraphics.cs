using EveryFileExplorer;
using SkiaSharp;

namespace SkyEditor.RomEditor.Models.Psmd.Structures
{
    public static class PmdGraphics
    {
        public static SKBitmap? ReadPortrait(byte[] data)
        {
            using var portrait = Textures.ToBitmap(data, 0, 64, 64, Textures.ImageFormat.RGB8);
            if (portrait == null)
            {
                return null;
            }
            return FlipVertical(portrait);
        }

        public static byte[]? SavePortrait(SKBitmap image)
        {
            using var flipped = FlipVertical(image);
            return Textures.FromBitmap(flipped, Textures.ImageFormat.RGB8);
        }

        // Equivalent to System.Drawing's Rotate180FlipX
        private static SKBitmap FlipVertical(SKBitmap source)
        {
            var result = new SKBitmap(source.Width, source.Height, source.ColorType, source.AlphaType);
            using var canvas = new SKCanvas(result);
            canvas.Scale(1, -1);
            canvas.Translate(0, -source.Height);
            using var sourceImage = SKImage.FromBitmap(source);
            canvas.DrawImage(sourceImage, 0, 0, SKSamplingOptions.Default);
            canvas.Flush();
            return result;
        }
    }
}
