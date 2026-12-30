using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Font;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Font
{
    public class KaoTests
    {
        [Fact]
        public void Kao_Should_Roundtrip_At4px_And_Pkdpx_Portraits()
        {
            var kao = new Kao();
            var slots = new KaoImage?[Kao.SubEntriesPerPokemon];

            var img0 = new KaoImage();
            img0.SetPaletteColor(1, new SkiaSharp.SKColor(255, 128, 64));
            var indices = new byte[KaoImage.PortraitWidth * KaoImage.PortraitHeight];
            indices[0] = 1;
            indices[123] = 2;
            img0.EncodeIndices(indices);
            slots[0] = img0;

            var img5 = new KaoImage();
            img5.EncodeIndices(indices);
            slots[5] = img5;

            kao.Entries.Add(slots);

            byte[] bytes = kao.ToByteArray();
            (bytes.Length % 16).Should().Be(0);

            var parsed = Kao.FromBytes(bytes);
            parsed.Entries.Should().HaveCount(1);
            parsed.Entries[0][0].Should().NotBeNull();
            parsed.Entries[0][1].Should().BeNull();
            parsed.Entries[0][5].Should().NotBeNull();
            parsed.Entries[0][0]!.DecodeIndices()[123].Should().Be(2);
            parsed.Entries[0][0]!.GetPaletteColor(1).Red.Should().Be(255);
        }
    }
}
