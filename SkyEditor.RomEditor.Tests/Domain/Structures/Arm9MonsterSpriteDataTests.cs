using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Domain.Structures
{
    public class Arm9MonsterSpriteDataTests
    {
        [Fact]
        public void Arm9MonsterSpriteData_Should_Roundtrip()
        {
            var arm9 = Arm9MonsterSpriteData.FromBytes(new byte[] { 12, 3, 24, 1 });
            arm9.Entries.Should().HaveCount(2);
            arm9.ToByteArray().Should().Equal(12, 3, 24, 1);
        }
    }
}
