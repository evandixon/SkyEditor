using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.CustomEncoding;
using System.Text;
using System.Text.RegularExpressions;

namespace SkyEditor.RomEditor.Domain.Explorers.Structures
{
    public class LanguageString
    {
        public enum Region
        {
            Unknown,
            US,
            Europe
        }

        public LanguageString()
        {
            Items = new List<string>();
        }

        public static int ConvertEUToUS(int offset)
        {
            if (offset == 3938 || offset == 3939)
            {
                throw new IndexOutOfRangeException("Indexes 3938 and 3939 do not have a US equivalent.");
            }
            else if (offset < 3938)
            {
                return offset;
            }
            else if (3938 < offset && offset < 17600)
            {
                return offset - 2;
            }
            else if (17600 <= offset && offset < 17812)
            {
                throw new NotImplementedException("Conversion in the Staff Credits is currently not supported.");
            }
            else
            {
                return offset - 31;
            }
        }

        public static int ConvertUSToEU(int offset)
        {
            if (offset < 3938)
            {
                return offset;
            }
            else if (3938 <= offset && offset < 17598)
            {
                return offset + 2;
            }
            else if (17598 <= offset && offset < 17781)
            {
                throw new NotImplementedException("Conversion in the Staff Credits is currently not supported.");
            }
            else
            {
                return offset + 31;
            }
        }

        public Region FileRegion
        {
            get
            {
                if (Items.Count == 18451) return Region.US;
                if (Items.Count == 18482) return Region.Europe;
                return Region.Unknown;
            }
        }

        public List<string> Items { get; set; }

        public string this[int index]
        {
            get => Items[index];
            set => Items[index] = value;
        }

        public static async Task<LanguageString> OpenFile(string filename, IFileSystem provider)
        {
            var bytes = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return OpenFile(bytes);
        }

        public static LanguageString OpenFile(byte[] bytes)
        {
            var result = new LanguageString();
            uint offset1 = BitConverter.ToUInt32(bytes, 0);
            var encoding = new Windows1252Encoding();

            for (int count = 0; count <= (int)offset1 - 5; count += 4)
            {
                uint startOffset = BitConverter.ToUInt32(bytes, count);
                uint endOffset = startOffset;
                var sb = new StringBuilder();
                while (endOffset < bytes.Length && bytes[endOffset] != 0)
                {
                    sb.Append(encoding.GetString(bytes, (int)endOffset, 1));
                    endOffset++;
                }
                result.Items.Add(sb.ToString());
            }

            return result;
        }

        public byte[] ToByteArray()
        {
            var encoding = new Windows1252Encoding();
            var offsets = new uint[Items.Count + 1];
            var stringDataBytes = new List<byte>();

            for (int count = 0; count < Items.Count; count++)
            {
                uint offset = (uint)(offsets.Length * 4 + stringDataBytes.Count);
                offsets[count] = offset;
                var strBytes = encoding.GetBytes(Items[count].Replace("\r\n", "\r"));
                stringDataBytes.AddRange(strBytes);
                stringDataBytes.Add(0);
            }

            offsets[offsets.Length - 1] = (uint)(offsets.Length * 4 + stringDataBytes.Count);

            var totalData = new List<byte>(offsets.Length * 4 + stringDataBytes.Count);
            foreach (uint offset in offsets)
            {
                totalData.AddRange(BitConverter.GetBytes(offset));
            }
            totalData.AddRange(stringDataBytes);
            return totalData.ToArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }

        public string GetPokemonName(int pokemonId)
        {
            return FileRegion == Region.US ? Items[8734 + pokemonId] : Items[8736 + pokemonId];
        }

        public string GetItemName(int itemId)
        {
            return FileRegion == Region.US ? Items[6773 + itemId] : Items[6775 + itemId];
        }

        public string GetLocationName(int locationId)
        {
            return FileRegion == Region.US ? Items[16564 + locationId] : Items[16566 + locationId];
        }

        public string GetMoveName(int moveId)
        {
            return FileRegion == Region.US ? Items[8173 + moveId] : Items[8175 + moveId];
        }

        public string GetTypeName(int typeId)
        {
            return FileRegion == Region.US ? Items[13770 + typeId] : Items[13772 + typeId];
        }

        public void UpdatePersonalityTestResult(int resultIndex, int pokemonId)
        {
            var r = new Regex(@"(\[CS\:K\])(.*)(\[CR\])");
            if (pokemonId > 600)
            {
                pokemonId -= 600;
            }
            Items[resultIndex] = r.Replace(Items[resultIndex], "[CS:K]" + GetPokemonName(pokemonId) + "[CR]");
        }
    }
}
