using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Message;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Message
{
    public class TblTalkTests
    {
        [Fact]
        public void TblTalk_Should_Roundtrip()
        {
            var tlk = new TblTalk();
            var group = new TblTalk.PersonalityGroup();
            group[TblTalk.TalkType.Healthy].AddRange(new ushort[] { 100, 101 });
            group[TblTalk.TalkType.Pinch].Add(202);
            tlk.Groups.Add(group);
            tlk.MonsterPersonalities.AddRange(new byte[] { 0, 1, 2 });
            tlk.SpecialPersonalities[0] = 5;
            tlk.SpecialPersonalities[35] = 9;

            var parsed = TblTalk.FromBytes(tlk.ToByteArray());
            parsed.Groups.Should().HaveCount(1);
            parsed.Groups[0][TblTalk.TalkType.Healthy].Should().Equal(100, 101);
            parsed.Groups[0][TblTalk.TalkType.Pinch].Should().Equal(202);
            parsed.MonsterPersonalities.Should().Equal(0, 1, 2);
            parsed.SpecialPersonalities[0].Should().Be(5);
            parsed.SpecialPersonalities[35].Should().Be(9);
        }
    }
}
