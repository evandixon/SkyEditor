using System.Collections.Generic;
using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Balance
{
    public class ValListTests
    {
        [Fact]
        public void ValList_Should_Roundtrip()
        {
            var list = new ValList { Values = new List<ushort> { 0, 1, 25, 600, 1155 } };
            var parsed = ValList.FromBytes(list.ToByteArray());
            parsed.Values.Should().Equal(0, 1, 25, 600, 1155);
        }
    }
}
