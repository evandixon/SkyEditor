using System.Globalization;
using System.Text;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    public class MessageBinStringEntry
    {
        public int OriginalIndex { get; set; }
        public int Pointer { get; set; }
        public string Entry { get; set; } = string.Empty;
        public uint Hash { get; set; }

        public int HashSigned
        {
            get => unchecked((int)Hash);
            set => Hash = unchecked((uint)value);
        }

        public uint Unknown { get; set; }

        public override string ToString() => $"{HashSigned}: {Entry}";

        public byte[] GetStringBytes()
        {
            var output = new List<byte>();
            for (int count = 0; count < Entry.Length; count++)
            {
                char item = Entry[count];
                if (item == '\r')
                {
                    continue;
                }

                if (item == '\\' && Entry.Length > count + 4)
                {
                    string escapeString1 = string.Concat(Entry[count + 1], Entry[count + 2]);
                    string escapeString2 = string.Concat(Entry[count + 3], Entry[count + 4]);
                    if (byte.TryParse(escapeString1, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte highByte) &&
                        byte.TryParse(escapeString2, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte lowByte))
                    {
                        output.Add(lowByte);
                        output.Add(highByte);
                        count += 4;
                        continue;
                    }
                }

                output.AddRange(Encoding.Unicode.GetBytes(new[] { item }));
            }
            output.Add(0);
            output.Add(0);
            return output.ToArray();
        }
    }
}
