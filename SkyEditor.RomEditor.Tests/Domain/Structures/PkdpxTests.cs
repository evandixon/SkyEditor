using System.Linq;
using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers.Structures.Compression;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Domain.Structures
{
    public class PkdpxTests
    {
        [Fact]
        public void Pkdpx_Should_Roundtrip()
        {
            var original = Enumerable.Range(0, 1200).Select(i => (byte)(i % 37)).ToArray();
            byte[] compressed = Pkdpx.Compress(original);

            Pkdpx.IsOfType(compressed).Should().BeTrue();
            byte[] decompressed = Pkdpx.Decompress(compressed);
            decompressed.Should().Equal(original);
        }
    }
}
