using System.Buffers.Binary;
using AwesomeAssertions;
using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers.Compression;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Compression
{
    public class At4pnTests
    {
        [Fact]
        public async Task At4pn_Should_Roundtrip_Bytes_And_BinaryFile()
        {
            var original = Enumerable.Range(0, 512).Select(i => (byte)((i * 73 + 19) & 0xFF)).ToArray();
            byte[] encoded = At4pn.Compress(original);

            encoded.Length.Should().Be(At4pnHeader.HeaderSize + original.Length);
            encoded.AsSpan(0, 5).ToArray().Should().Equal("AT4PN"u8.ToArray());
            BinaryPrimitives.ReadUInt16LittleEndian(encoded.AsSpan(5, 2)).Should().Be((ushort)original.Length);

            At4pn.IsOfType(encoded).Should().BeTrue();
            At4px.IsOfType(encoded).Should().BeFalse();
            Pkdpx.IsOfType(encoded).Should().BeFalse();

            At4pn.Decompress(encoded).Should().Equal(original);
            PxContainer.DetectAlgorithm(encoded).Should().BeSameAs(At4pn.Algorithm);
            PxContainer.Decompress(encoded).Should().Equal(original);

            using var file = new BinaryFile(encoded);
            (await At4pn.IsOfType(file)).Should().BeTrue();
            (await PxContainer.IsCompressedAsync(file)).Should().BeTrue();
            (await PxContainer.DecompressAsync(file)).Should().Equal(original);
        }

        [Fact]
        public void PxContainer_CompressSmallest_Should_Pick_At4pn_For_Incompressible_Data()
        {
            var rng = new Random(12345);
            var incompressible = new byte[256];
            rng.NextBytes(incompressible);

            byte[] smallest = PxContainer.CompressSmallest(incompressible);
            At4pn.IsOfType(smallest).Should().BeTrue();
            PxContainer.Decompress(smallest).Should().Equal(incompressible);
        }

        [Fact]
        public void PxContainer_CompressSmallest_Should_Respect_AllowedAlgorithms()
        {
            var payload = new byte[128];
            byte[] compressed = PxContainer.CompressSmallest(payload, allowedAlgorithms: [At4pn.Algorithm]);

            At4pn.IsOfType(compressed).Should().BeTrue();
            PxContainer.Decompress(compressed).Should().Equal(payload);
        }
    }
}
