using System.Text;

namespace SkyEditor.RomEditor.CustomEncoding
{
    /// <summary>
    /// PMD2 string encoding (self-contained Windows-1252 table with 0xBD = ♂, 0xBE = ♀, and 0x81 lead-byte 2-byte Shift-JIS support).
    /// </summary>
    public class Pmd2StringEncoding : Encoding
    {
        public static Pmd2StringEncoding Instance { get; }

        static Pmd2StringEncoding()
        {
            Instance = new Pmd2StringEncoding();
        }

        private static readonly Lazy<Encoding?> _shiftJis = new Lazy<Encoding?>(() =>
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            try
            {
                return Encoding.GetEncoding(932);
            }
            catch
            {
                return null;
            }
        });

        private char? _fallbackCharacter;

        public char? FallbackCharacter
        {
            get => _fallbackCharacter;
            set
            {
                _fallbackCharacter = value;

                if (value.HasValue && !charToByte.ContainsKey(value.Value))
                {
                    string msg = $"Cannot use the character [{value.Value}] (int value {(int)value.Value}) as fallback value - the fallback character itself is not supported by the encoding.";
                    throw new EncoderFallbackException(msg);
                }

                FallbackByte = value.HasValue ? charToByte[value.Value] : null;
            }
        }

        public byte? FallbackByte { get; set; }

        public Pmd2StringEncoding()
        {
            FallbackCharacter = '?';
        }

        public override string WebName => "pmd2str";

        public override int GetByteCount(char[] chars, int index, int count)
        {
            return EncodeSpan(chars.AsSpan(index, count)).Length;
        }

        public override int GetByteCount(string s)
        {
            if (s == null)
            {
                throw new ArgumentNullException(nameof(s));
            }
            return EncodeSpan(s.AsSpan()).Length;
        }

        public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
        {
            var encoded = EncodeSpan(chars.AsSpan(charIndex, charCount));
            encoded.CopyTo(bytes.AsSpan(byteIndex));
            return encoded.Length;
        }

        public override byte[] GetBytes(string s)
        {
            if (s == null)
            {
                throw new ArgumentNullException(nameof(s));
            }
            return EncodeSpan(s.AsSpan());
        }

        private byte[] EncodeSpan(ReadOnlySpan<char> chars)
        {
            var result = new List<byte>(chars.Length);
            var sjis = _shiftJis.Value;
            Span<char> singleChar = stackalloc char[1];

            for (int i = 0; i < chars.Length; i++)
            {
                char character = chars[i];
                if (charToByte.TryGetValue(character, out byte byteValue))
                {
                    result.Add(byteValue);
                    continue;
                }

                // Try 2-byte Shift-JIS (0x81 lead byte)
                if (sjis != null)
                {
                    singleChar[0] = character;
                    byte[] sjisBytes = sjis.GetBytes(singleChar.ToArray());
                    if (sjisBytes.Length == 2 && sjisBytes[0] == 0x81)
                    {
                        result.Add(sjisBytes[0]);
                        result.Add(sjisBytes[1]);
                        continue;
                    }
                }

                if (!FallbackByte.HasValue)
                {
                    string msg = $"The encoding [{WebName}] cannot encode the character [{character}] (int value {(int)character}). Set the FallbackCharacter property in order to suppress this exception and encode a default character instead.";
                    throw new EncoderFallbackException(msg);
                }

                result.Add(FallbackByte.Value);
            }

            return result.ToArray();
        }

        public override int GetCharCount(byte[] bytes, int index, int count)
        {
            return DecodeSpan(bytes.AsSpan(index, count)).Length;
        }

        public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
        {
            string decoded = DecodeSpan(bytes.AsSpan(byteIndex, byteCount));
            decoded.AsSpan().CopyTo(chars.AsSpan(charIndex));
            return decoded.Length;
        }

        public override string GetString(byte[] bytes, int index, int count)
        {
            return DecodeSpan(bytes.AsSpan(index, count));
        }

        private string DecodeSpan(ReadOnlySpan<byte> bytes)
        {
            var sb = new StringBuilder(bytes.Length);
            var sjis = _shiftJis.Value;
            byte[] twoBytes = new byte[2];

            for (int i = 0; i < bytes.Length; i++)
            {
                byte b = bytes[i];
                if (b == 0x81 && i + 1 < bytes.Length && sjis != null)
                {
                    twoBytes[0] = b;
                    twoBytes[1] = bytes[i + 1];
                    sb.Append(sjis.GetString(twoBytes));
                    i++;
                }
                else if (b < byteToChar.Length)
                {
                    sb.Append(byteToChar[b]);
                }
                else if (_fallbackCharacter.HasValue)
                {
                    sb.Append(_fallbackCharacter.Value);
                }
                else
                {
                    string msg = $"The encoding [{WebName}] cannot decode byte value [{b}]. Set the FallbackCharacter property in order to suppress this exception and decode the value as a default character instead.";
                    throw new EncoderFallbackException(msg);
                }
            }

            return sb.ToString();
        }

        public override int GetMaxByteCount(int charCount) => charCount * 2;
        public override int GetMaxCharCount(int byteCount) => byteCount;

        public static int CharacterCount => byteToChar.Length;

        private static readonly char[] byteToChar = new char[]
        {
            (char)0, (char)1, (char)2, (char)3, (char)4, (char)5, (char)6, (char)7, (char)8, (char)9, (char)10, (char)11, (char)12, (char)13, (char)14, (char)15,
            (char)16, (char)17, (char)18, (char)19, (char)20, (char)21, (char)22, (char)23, (char)24, (char)25, (char)26, (char)27, (char)28, (char)29, (char)30, (char)31,
            (char)32, (char)33, (char)34, (char)35, (char)36, (char)37, (char)38, (char)39, (char)40, (char)41, (char)42, (char)43, (char)44, (char)45, (char)46, (char)47,
            (char)48, (char)49, (char)50, (char)51, (char)52, (char)53, (char)54, (char)55, (char)56, (char)57, (char)58, (char)59, (char)60, (char)61, (char)62, (char)63,
            (char)64, (char)65, (char)66, (char)67, (char)68, (char)69, (char)70, (char)71, (char)72, (char)73, (char)74, (char)75, (char)76, (char)77, (char)78, (char)79,
            (char)80, (char)81, (char)82, (char)83, (char)84, (char)85, (char)86, (char)87, (char)88, (char)89, (char)90, (char)91, (char)92, (char)93, (char)94, (char)95,
            (char)96, (char)97, (char)98, (char)99, (char)100, (char)101, (char)102, (char)103, (char)104, (char)105, (char)106, (char)107, (char)108, (char)109, (char)110, (char)111,
            (char)112, (char)113, (char)114, (char)115, (char)116, (char)117, (char)118, (char)119, (char)120, (char)121, (char)122, (char)123, (char)124, (char)125, (char)126, (char)127,
            (char)8364, (char)129, (char)8218, (char)402, (char)8222, (char)8230, (char)8224, (char)8225, (char)710, (char)8240, (char)352, (char)8249, (char)338, (char)141, (char)381, (char)143,
            (char)144, (char)8216, (char)8217, (char)8220, (char)8221, (char)8226, (char)8211, (char)8212, (char)732, (char)8482, (char)353, (char)8250, (char)339, (char)157, (char)382, (char)376,
            (char)160, (char)161, (char)162, (char)163, (char)164, (char)165, (char)166, (char)167, (char)168, (char)169, (char)170, (char)171, (char)172, (char)173, (char)174, (char)175,
            (char)176, (char)177, (char)178, (char)179, (char)180, (char)181, (char)182, (char)183, (char)184, (char)185, (char)186, (char)187, (char)188, '♂', '♀', (char)191,
            (char)192, (char)193, (char)194, (char)195, (char)196, (char)197, (char)198, (char)199, (char)200, (char)201, (char)202, (char)203, (char)204, (char)205, (char)206, (char)207,
            (char)208, (char)209, (char)210, (char)211, (char)212, (char)213, (char)214, (char)215, (char)216, (char)217, (char)218, (char)219, (char)220, (char)221, (char)222, (char)223,
            (char)224, (char)225, (char)226, (char)227, (char)228, (char)229, (char)230, (char)231, (char)232, (char)233, (char)234, (char)235, (char)236, (char)237, (char)238, (char)239,
            (char)240, (char)241, (char)242, (char)243, (char)244, (char)245, (char)246, (char)247, (char)248, (char)249, (char)250, (char)251, (char)252, (char)253, (char)254, (char)255
        };

        private static readonly Dictionary<char, byte> charToByte = BuildCharToByteMap();

        private static Dictionary<char, byte> BuildCharToByteMap()
        {
            var map = new Dictionary<char, byte>(byteToChar.Length);
            for (int i = 0; i < byteToChar.Length; i++)
            {
                map[byteToChar[i]] = (byte)i;
            }
            return map;
        }
    }
}
