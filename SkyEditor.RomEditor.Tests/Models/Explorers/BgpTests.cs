using AwesomeAssertions;
using SkiaSharp;
using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Graphics;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers
{
    public class BgpTests
    {
        [Fact]
        public async Task Bgp_Should_Roundtrip_Bitmap_At4px_And_Png()
        {
            using var source = SkiaBitmapExtensions.CreateBgraBitmap(256, 192);
            for (int y = 0; y < 192; y++)
            {
                for (int x = 0; x < 256; x++)
                {
                    int tileGroup = (x / 64) + (y / 64) * 4;
                    byte r = (byte)((tileGroup * 17) & 0xFF);
                    byte g = (byte)(((x % 4) * 64) & 0xFF);
                    byte b = (byte)(((y % 4) * 64) & 0xFF);
                    source.SetPixel(x, y, new SKColor(r, g, b, 255));
                }
            }

            var bgp = Bgp.FromSKBitmap(source);
            byte[] compressed = bgp.ToBytes();

            using var binFile = new BinaryFile(compressed);
            (await Bgp.IsOfType(binFile)).Should().BeTrue();

            var reopened = await Bgp.OpenFile(binFile);
            using var rendered = reopened.ToSKBitmap();
            rendered.Width.Should().Be(256);
            rendered.Height.Should().Be(192);

            for (int y = 0; y < 192; y += 7)
            {
                for (int x = 0; x < 256; x += 7)
                {
                    rendered.GetPixel(x, y).Should().Be(source.GetPixel(x, y));
                }
            }

            byte[] pngBytes = reopened.ToPngBytes();
            var reloaded = new Bgp(Array.Empty<byte>());
            reloaded.LoadFromPng(pngBytes);
            using var reloadedBmp = reloaded.ToSKBitmap();
            reloadedBmp.GetPixel(13, 29).Should().Be(source.GetPixel(13, 29));
            reloadedBmp.GetPixel(200, 150).Should().Be(source.GetPixel(200, 150));
        }
    }
}
