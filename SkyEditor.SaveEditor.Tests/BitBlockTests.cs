using SkyEditor.SaveEditor.Infrastructure;
using Xunit;

namespace SkyEditor.SaveEditor.Tests
{
    public class BitBlockTests
    {
        public const string TestCategory = "BitBlock Tests";

        [Fact]
        [Trait("Category", TestCategory)]
        public void GetInt_ByteAligned()
        {
            var testBlock = new BitBlock(new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 5, 0, 0, 0 });
            Assert.Equal(-1, testBlock.GetInt(0, 0, 32));
            Assert.Equal(5, testBlock.GetInt(4, 0, 32));
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void GetUInt_ByteAligned()
        {
            var testBlock = new BitBlock(new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 5, 0, 0, 0 });
            Assert.Equal(uint.MaxValue, testBlock.GetUInt(0, 0, 32));
            Assert.Equal((uint)5, testBlock.GetUInt(4, 0, 32));
        }
    }
}
