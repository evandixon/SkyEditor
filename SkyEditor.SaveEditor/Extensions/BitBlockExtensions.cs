using SkyEditor.RomEditor.CustomEncoding;
using SkyEditor.SaveEditor.Infrastructure;

namespace SkyEditor.SaveEditor.Extensions
{
    public static class BitBlockExtensions
    {
        public static string GetStringPMD(this BitBlock binary, int byteIndex, int bitIndex, int byteLength)
        {
            var raw = binary.GetString(byteIndex * 8 + bitIndex, byteLength, new Pmd2StringEncoding());
            int nullIndex = raw.IndexOf('\0');
            return nullIndex >= 0 ? raw.Substring(0, nullIndex) : raw;
        }

        public static void SetStringPMD(this BitBlock binary, int byteIndex, int bitIndex, int byteLength, string value)
        {
            binary.SetString(byteIndex * 8 + bitIndex, byteLength, new Pmd2StringEncoding(), value);
        }
    }
}
