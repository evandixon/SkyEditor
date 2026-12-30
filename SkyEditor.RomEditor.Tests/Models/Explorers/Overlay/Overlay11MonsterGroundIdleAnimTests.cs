using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Overlay;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Overlay
{
    public class Overlay11MonsterGroundIdleAnimTests
    {
        [Fact]
        public void Overlay11MonsterGroundIdleAnim_Should_Roundtrip()
        {
            var ov11 = Overlay11MonsterGroundIdleAnim.FromBytes(new byte[] { 0, 1, 2, 3 });
            ov11.Entries.Should().Equal(
                Overlay11MonsterGroundIdleAnim.GroundIdleAnimType.StandLoop,
                Overlay11MonsterGroundIdleAnim.GroundIdleAnimType.StandFrz,
                Overlay11MonsterGroundIdleAnim.GroundIdleAnimType.Special,
                Overlay11MonsterGroundIdleAnim.GroundIdleAnimType.WalkFrz);
            ov11.ToByteArray().Should().Equal(0, 1, 2, 3);
        }
    }
}
