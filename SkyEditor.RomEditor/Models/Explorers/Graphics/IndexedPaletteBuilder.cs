using SkiaSharp;

namespace SkyEditor.RomEditor.Models.Explorers.Graphics
{
    /// <summary>
    /// Builds a bounded indexed color palette from RGBA pixels, mapping transparent pixels to index 0
    /// and falling back to nearest-color Euclidean RGB matching once full.
    /// </summary>
    public sealed class IndexedPaletteBuilder
    {
        private readonly int _maxColors;
        private readonly bool _reserveTransparentIndex0;
        private readonly byte _alphaThreshold;
        private readonly List<SKColor> _palette;
        private readonly Dictionary<uint, byte> _colorToIndex = new();

        public IndexedPaletteBuilder(int maxColors = 16, bool reserveTransparentIndex0 = true, byte alphaThreshold = 128)
        {
            if (maxColors < 1 || maxColors > 256)
            {
                throw new ArgumentOutOfRangeException(nameof(maxColors), "Palette size must be between 1 and 256.");
            }

            _maxColors = maxColors;
            _reserveTransparentIndex0 = reserveTransparentIndex0;
            _alphaThreshold = alphaThreshold;
            _palette = new List<SKColor>(maxColors);
            if (_reserveTransparentIndex0)
            {
                _palette.Add(SKColors.Transparent);
            }
        }

        public IReadOnlyList<SKColor> Colors => _palette;

        public byte GetOrAddColor(SKColor color)
        {
            if (_reserveTransparentIndex0 && color.Alpha < _alphaThreshold)
            {
                return 0;
            }

            uint rgbKey = ((uint)color.Red << 16) | ((uint)color.Green << 8) | color.Blue;
            if (_colorToIndex.TryGetValue(rgbKey, out byte existingIndex))
            {
                return existingIndex;
            }

            if (_palette.Count < _maxColors)
            {
                byte newIndex = (byte)_palette.Count;
                _palette.Add(new SKColor(color.Red, color.Green, color.Blue, 255));
                _colorToIndex[rgbKey] = newIndex;
                return newIndex;
            }

            int startIndex = _reserveTransparentIndex0 ? 1 : 0;
            int bestIndex = startIndex;
            int bestDistance = int.MaxValue;
            for (int i = startIndex; i < _palette.Count; i++)
            {
                SKColor candidate = _palette[i];
                int dr = color.Red - candidate.Red;
                int dg = color.Green - candidate.Green;
                int db = color.Blue - candidate.Blue;
                int distance = dr * dr + dg * dg + db * db;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestIndex = i;
                }
            }

            return (byte)bestIndex;
        }
    }

    /// <summary>
    /// Helpers for reading and writing 24-bit RGB and 32-bit RGBX palette formats used by Explorers graphics.
    /// </summary>
    public static class PaletteEncoding
    {
        public static SKColor ReadRgb24(ReadOnlySpan<byte> paletteData, int colorIndex, bool transparentIndex0 = true)
        {
            int offset = colorIndex * 3;
            byte a = transparentIndex0 && colorIndex == 0 ? (byte)0 : (byte)255;
            return new SKColor(paletteData[offset], paletteData[offset + 1], paletteData[offset + 2], a);
        }

        public static void WriteRgb24(Span<byte> paletteData, int colorIndex, SKColor color)
        {
            int offset = colorIndex * 3;
            paletteData[offset] = color.Red;
            paletteData[offset + 1] = color.Green;
            paletteData[offset + 2] = color.Blue;
        }

        public static SKColor ReadRgbx32(ReadOnlySpan<byte> paletteData, int colorIndex, bool transparentIndex0 = false)
        {
            int offset = colorIndex * 4;
            byte a = transparentIndex0 && colorIndex == 0 ? (byte)0 : (byte)255;
            return new SKColor(paletteData[offset], paletteData[offset + 1], paletteData[offset + 2], a);
        }

        public static void WriteRgbx32(Span<byte> paletteData, int colorIndex, SKColor color, byte x = 0x80)
        {
            int offset = colorIndex * 4;
            paletteData[offset] = color.Red;
            paletteData[offset + 1] = color.Green;
            paletteData[offset + 2] = color.Blue;
            paletteData[offset + 3] = x;
        }
    }
}
