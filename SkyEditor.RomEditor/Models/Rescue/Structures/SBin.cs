using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.FileSystem;
using System.Text;

namespace SkyEditor.RomEditor.Models.Rescue.Structures
{
    public class SBin
    {
        public SBin()
        {
            Files = new Dictionary<string, byte[]>();
        }

        public Dictionary<string, byte[]> Files { get; set; }

        public static async Task<SBin> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            var sbin = new SBin();
            var currentRange = rawData.Take(16).ToArray();

            while (currentRange.Length == 16 && !currentRange.All(x => x == 0))
            {
                string name = Encoding.ASCII.GetString(currentRange, 0, 8).TrimEnd('\0');
                int index = BitConverter.ToInt32(currentRange, 8);
                int length = BitConverter.ToInt32(currentRange, 12);

                sbin.Files.Add(name, rawData.Skip(index).Take(length).ToArray());

                currentRange = rawData.Skip(sbin.Files.Count * 16).Take(16).ToArray();
            }

            return sbin;
        }

        public byte[] GetBytes()
        {
            var headerSection = new List<byte>();
            var dataSection = new List<byte>();

            int dataStart = (Files.Count + 1) * 16;
            while (dataStart % 64 != 0)
            {
                dataStart += 16;
            }

            foreach (var item in Files.OrderBy(x => BitConverter.ToUInt64(Encoding.ASCII.GetBytes(x.Key.PadRight(8, '\0')).Reverse().ToArray(), 0)))
            {
                var nameBytes = new List<byte>(Encoding.ASCII.GetBytes(item.Key));
                while (nameBytes.Count < 8)
                {
                    nameBytes.Add(0);
                }

                headerSection.AddRange(nameBytes.Take(8));
                headerSection.AddRange(BitConverter.GetBytes(dataStart));
                headerSection.AddRange(BitConverter.GetBytes(item.Value.Length));

                dataSection.AddRange(item.Value);

                while (dataSection.Count % 16 != 0)
                {
                    dataSection.Add(0xFF);
                    dataStart += 1;
                }

                dataStart += item.Value.Length;
            }

            for (int count = 0; count < 16; count++)
            {
                headerSection.Add(0);
            }

            if (headerSection.Count % 16 != 0)
            {
                throw new Exception("Failed to get bytes. Header section not divisible by 16");
            }

            while (headerSection.Count % 64 != 0)
            {
                for (int count = 0; count < 16; count++)
                {
                    headerSection.Add(0xFF);
                }
            }

            return headerSection.Concat(dataSection).ToArray();
        }

        public async Task Save(string filename, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(filename, GetBytes()).ConfigureAwait(false);
        }
    }
}
