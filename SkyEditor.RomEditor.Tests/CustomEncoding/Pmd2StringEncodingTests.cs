using System;
using System.Linq;
using System.Text;
using AwesomeAssertions;
using SkyEditor.RomEditor.CustomEncoding;
using Xunit;

namespace SkyEditor.RomEditor.Tests.CustomEncoding
{
    public class Pmd2StringEncodingTests
    {
        private readonly Pmd2StringEncoding myEncoding;

        public Pmd2StringEncodingTests()
        {
            myEncoding = new Pmd2StringEncoding();
        }

        [Fact]
        public void Roundtrip_Cp1252_And_Pmd2_Special_Characters_Should_Work()
        {
            var original = "Nidoran♂ Nidoran♀ 「♪★」 Café €100";
            var bytes = myEncoding.GetBytes(original);
            bytes.Should().Contain(0xBD);
            bytes.Should().Contain(0xBE);
            var roundtripped = myEncoding.GetString(bytes, 0, bytes.Length);
            roundtripped.Should().Be(original);
        }

        [Fact]
        public void Setting_Fallback_Character_That_Is_Not_Supported_Itself_Should_Fail()
        {
            char c = (char)34355;
            Action act = () => myEncoding.FallbackCharacter = c;
            act.Should().Throw<EncoderFallbackException>();
        }

        [Fact]
        public void Setting_The_Fallback_Character_Should_Update_Fallback_Byte_For_Decoding()
        {
            char c = 'x';
            byte b = myEncoding.GetBytes("x").Single();
            myEncoding.FallbackCharacter = c;
            myEncoding.FallbackByte.Should().Be(b);
        }

        [Fact]
        public void Encoding_Unsupported_Character_Without_Fallback_Should_Throw()
        {
            myEncoding.FallbackCharacter = null;
            Action act = () => myEncoding.GetBytes("あ");
            act.Should().Throw<EncoderFallbackException>();
        }

        [Fact]
        public void Instance_Should_Be_Initialized_Once()
        {
            var first = Pmd2StringEncoding.Instance;
            var second = Pmd2StringEncoding.Instance;

            first.Should().NotBeNull();
            first.Should().BeSameAs(second);
            first.FallbackCharacter.Should().Be('?');
        }
    }
}
