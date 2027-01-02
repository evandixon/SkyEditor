using AwesomeAssertions;
using SkiaSharp;
using SkyEditor.RomEditor.Models.Explorers.Compression;
using SkyEditor.RomEditor.Models.Explorers.Graphics;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Graphics
{
    public class ExplorersGraphicsTests
    {
        [Fact]
        public void TileCodec_4bpp_Should_Roundtrip_Indices()
        {
            const int tilesX = 3;
            const int tilesY = 2;
            const int width = tilesX * TileCodec.TileSize;
            const int height = tilesY * TileCodec.TileSize;

            var src = new byte[width * height];
            for (int i = 0; i < src.Length; i++)
            {
                src[i] = (byte)(i % 16);
            }

            var tiled = new byte[tilesX * tilesY * TileCodec.BytesPerTile4bpp];
            TileCodec.EncodeTiled4bpp(src, width, height, tilesX, tilesY, tiled);

            var decoded = new byte[width * height];
            TileCodec.DecodeTiled4bpp(tiled, tilesX, tilesY, decoded);

            decoded.Should().Equal(src);
        }

        [Fact]
        public void TileCodec_BlitTiledToBgra_Should_Respect_Flips_And_Transparency()
        {
            var indices = new byte[64];
            indices[0] = 1; // top-left pixel
            indices[1] = 0; // transparent when transparentIndex0 is true

            var tile = new byte[TileCodec.BytesPerTile4bpp];
            TileCodec.EncodeTiled4bpp(indices, 8, 8, 1, 1, tile);

            SKColor[] palette =
            [
                new SKColor(10, 20, 30, 255),
                new SKColor(200, 100, 50, 255)
            ];

            using var bmp = SkiaBitmapExtensions.CreateBgraBitmap(8, 8);
            bmp.Erase(new SKColor(1, 2, 3, 255));

            TileCodec.BlitTiledToBgra(
                tile,
                tilesX: 1,
                tilesY: 1,
                is8bpp: false,
                palette,
                bmp.GetPixelSpan(),
                bmp.RowBytes,
                8,
                8,
                flipX: true,
                flipY: true,
                transparentIndex0: true);

            bmp.GetPixel(7, 7).Should().Be(palette[1]);
            bmp.GetPixel(6, 7).Should().Be(new SKColor(1, 2, 3, 255));
        }

        [Fact]
        public void IndexedPaletteBuilder_Should_Reserve_Transparent_And_Fallback_To_Nearest()
        {
            var builder = new IndexedPaletteBuilder(maxColors: 3, reserveTransparentIndex0: true);

            builder.GetOrAddColor(new SKColor(255, 0, 0, 0)).Should().Be(0);
            builder.GetOrAddColor(new SKColor(255, 0, 0, 255)).Should().Be(1);
            builder.GetOrAddColor(new SKColor(0, 0, 255, 255)).Should().Be(2);
            builder.GetOrAddColor(new SKColor(255, 0, 0, 255)).Should().Be(1);

            // Palette is full (Transparent, Red, Blue); near-blue maps to Blue (index 2)
            builder.GetOrAddColor(new SKColor(10, 10, 240, 255)).Should().Be(2);
            builder.Colors.Should().HaveCount(3);
        }

        [Fact]
        public void PxContainer_Should_Decompress_At4px_Pkdpx_And_CompressSmallest()
        {
            var payload = new byte[256];
            for (int i = 0; i < payload.Length; i++)
            {
                payload[i] = (byte)(i / 4);
            }

            byte[] at4px = At4px.Compress(payload);
            byte[] at4pn = At4pn.Compress(payload);
            byte[] pkdpx = Pkdpx.Compress(payload);
            byte[] smallest = PxContainer.CompressSmallest(payload);

            PxContainer.Decompress(at4px).Should().Equal(payload);
            PxContainer.Decompress(at4pn).Should().Equal(payload);
            PxContainer.Decompress(pkdpx).Should().Equal(payload);
            PxContainer.Decompress(smallest).Should().Equal(payload);
            smallest.Length.Should().Be(Math.Min(Math.Min(at4px.Length, at4pn.Length), pkdpx.Length));
            PxContainer.DecompressIfCompressed(payload).Should().BeSameAs(payload);
        }
    }
}
