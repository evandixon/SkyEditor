using AwesomeAssertions;
using SkyEditor.SaveEditor.Extensions;
using SkyEditor.SaveEditor.Infrastructure;
using Xunit;

namespace SkyEditor.SaveEditor.Tests.MysteryDungeon
{
    public class BitBlockExtensionsTests
    {
        [Fact]
        public void GetStringPMD_Should_Stop_At_Null_Terminator()
        {
            var bits = new BitBlock(new byte[]
            {
                0x50, 0x6F, 0x6F, 0x63, 0x68, 0x79, 0x65, 0x6E, 0x61, // "Poochyena"
                0x00,
                0x52, 0x69, 0x6F, 0x6C, 0x75 // "Riolu" after null
            });

            bits.GetStringPMD(0, 0, 15).Should().Be("Poochyena");
        }

        [Fact]
        public void SetStringPMD_And_GetStringPMD_Should_Roundtrip_Special_Characters()
        {
            var bits = new BitBlock(new byte[16]);
            bits.SetStringPMD(0, 0, 16, "Nido♂♀「♪★」");

            bits.GetStringPMD(0, 0, 16).Should().Be("Nido♂♀「♪★」");
        }
    }
}
