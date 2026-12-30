using SkyEditor.RomEditor.Models.Explorers;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers
{
    public class WanPackTests
    {
        [Fact]
        public void GetWan_CachesParsedInstance_AndRoundTrips()
        {
            var wan = new Wan();
            wan.Palette.Add(new Wan.PaletteColor { R = 10, G = 20, B = 30, X = 0x80 });

            var pack = new WanPack();
            pack.SetWan(1, wan);

            byte[] bytes = pack.ToByteArray();
            var reloaded = WanPack.FromBytes(bytes);

            Assert.Equal(2, reloaded.Count);
            Assert.Null(reloaded.GetWan(0));

            var first = reloaded.GetWan(1);
            var second = reloaded.GetWan(1);
            Assert.NotNull(first);
            Assert.Same(first, second);
            Assert.Single(first!.Palette);
            Assert.Equal((byte)10, first.Palette[0].R);
        }

        [Fact]
        public void PreservesUntouchedEntries_WhenSavingModifiedEntry()
        {
            var wan0 = new Wan();
            wan0.Palette.Add(new Wan.PaletteColor { R = 1, G = 2, B = 3, X = 0x80 });
            var wan1 = new Wan();
            wan1.Palette.Add(new Wan.PaletteColor { R = 4, G = 5, B = 6, X = 0x80 });

            var pack = new WanPack();
            pack.SetWan(0, wan0);
            pack.SetWan(1, wan1);
            byte[] initialBytes = pack.ToByteArray();

            var reloaded = WanPack.FromBytes(initialBytes);
            var updatedWan1 = new Wan();
            updatedWan1.Palette.Add(new Wan.PaletteColor { R = 99, G = 88, B = 77, X = 0x80 });
            reloaded.SetWan(1, updatedWan1);

            var finalPack = WanPack.FromBytes(reloaded.ToByteArray());
            Assert.Equal((byte)1, finalPack.GetWan(0)!.Palette[0].R);
            Assert.Equal((byte)99, finalPack.GetWan(1)!.Palette[0].R);
        }
    }
}
