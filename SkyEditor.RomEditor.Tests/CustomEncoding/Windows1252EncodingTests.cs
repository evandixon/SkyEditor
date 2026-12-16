using System;
using System.Linq;
using System.Text;
using AwesomeAssertions;
using SkyEditor.RomEditor.CustomEncoding;
using Xunit;

namespace SkyEditor.RomEditor.Tests.CustomEncoding
{
    public class Windows1252EncodingTests
    {
        private readonly Windows1252Encoding myEncoding;
        private readonly Encoding referenceEncoding;

        public Windows1252EncodingTests()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            myEncoding = new Windows1252Encoding();
            referenceEncoding = Encoding.GetEncoding(1252);
        }

        private static byte[] GetByteRange(int range)
        {
            var data = new byte[range];
            for (int i = 0; i < range; i++)
            {
                data[i] = (byte)i;
            }
            return data;
        }

        private char[] GetCharacters(int range)
        {
            var bytes = GetByteRange(range);
            return referenceEncoding.GetChars(bytes);
        }

        [Fact]
        public void Decoding_Bytes_Should_Return_Same_Characters()
        {
            var customChars = myEncoding.GetChars(GetByteRange(Windows1252Encoding.CharacterCount));
            var winChars = referenceEncoding.GetChars(GetByteRange(Windows1252Encoding.CharacterCount));
            customChars.Should().Equal(winChars);
        }

        [Fact]
        public void Decoding_Bytes_Should_Return_Same_Strings()
        {
            var customString = myEncoding.GetString(GetByteRange(Windows1252Encoding.CharacterCount));
            var winString = referenceEncoding.GetString(GetByteRange(Windows1252Encoding.CharacterCount));
            customString.Should().Be(winString);
        }

        [Fact]
        public void Encoding_Characters_Should_Return_Same_Bytes()
        {
            var customBytes = myEncoding.GetBytes(GetCharacters(Windows1252Encoding.CharacterCount));
            var winBytes = referenceEncoding.GetBytes(GetCharacters(Windows1252Encoding.CharacterCount));
            customBytes.Should().Equal(winBytes);
        }

        [Fact]
        public void Encoding_Strings_Should_Return_Same_Bytes()
        {
            var s = new string(GetCharacters(Windows1252Encoding.CharacterCount));
            var customBytes = myEncoding.GetBytes(s);
            var winBytes = referenceEncoding.GetBytes(s);
            customBytes.Should().Equal(winBytes);
        }

        [Fact]
        public void Roundtrip_Should_Work()
        {
            var original = new string(GetCharacters(Windows1252Encoding.CharacterCount));
            var bytes = myEncoding.GetBytes(original);
            var chars = myEncoding.GetChars(bytes);
            bytes = myEncoding.GetBytes(chars);
            var s = myEncoding.GetString(bytes);
            s.Should().Be(original);

            bytes = referenceEncoding.GetBytes(s);
            chars = referenceEncoding.GetChars(bytes);
            bytes = referenceEncoding.GetBytes(chars);
            s = referenceEncoding.GetString(bytes);
            s.Should().Be(original);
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
            myEncoding.FallbackByte.Should().NotBe(b);
            myEncoding.FallbackCharacter = c;
            myEncoding.FallbackByte.Should().Be(b);
        }

        [Fact]
        public void Submitting_Unsupported_Char_Should_Use_Fallback_Character_If_Configured()
        {
            char c = (char)34355;
            myEncoding.FallbackCharacter = 'x';
            myEncoding.GetString(myEncoding.GetBytes(c.ToString())).Should().Be("x");
            myEncoding.FallbackCharacter = 'y';
            myEncoding.GetString(myEncoding.GetBytes(c.ToString())).Should().Be("y");
        }

        [Fact]
        public void Submitting_Unsupported_Char_Should_Throw_Exception_If_No_Fallback_Char_Was_Configured()
        {
            char c = (char)34355;
            myEncoding.FallbackCharacter = null;
            Action act = () => myEncoding.GetBytes(c.ToString());
            act.Should().Throw<EncoderFallbackException>();
        }
    }
}
