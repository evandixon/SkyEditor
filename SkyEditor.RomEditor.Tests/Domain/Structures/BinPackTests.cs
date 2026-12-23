using System.Linq;
using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Domain.Structures
{
    public class BinPackTests
    {
        [Fact]
        public void BinPack_Should_Roundtrip_With_Alignment_And_ForcedOffset()
        {
            var sub0 = new byte[] { 1, 2, 3, 4, 5 };
            var sub1 = Enumerable.Range(10, 32).Select(i => (byte)i).ToArray();
            var pack = new BinPack(new[] { sub0, sub1 })
            {
                ForcedFirstFileOffset = 0x100
            };

            byte[] packed = pack.ToByteArray();
            (packed.Length % 16).Should().Be(0);

            var unpacked = BinPack.FromBytes(packed);
            unpacked.ForcedFirstFileOffset.Should().Be(0x100u);
            unpacked.SubFiles.Should().HaveCount(2);
            unpacked.SubFiles[0].Should().Equal(sub0);
            unpacked.SubFiles[1].Should().Equal(sub1);
        }
    }
}
