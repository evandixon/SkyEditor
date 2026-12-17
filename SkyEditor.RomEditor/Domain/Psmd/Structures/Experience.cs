using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    public class Experience
    {
        public class ExperienceEntry
        {
            public uint Exp { get; set; }
            public byte AddedHP { get; set; }
            public byte AddedAttack { get; set; }
            public byte AddedSpAttack { get; set; }
            public byte AddedDefense { get; set; }
            public byte AddedSpDefense { get; set; }
            public byte AddedSpeed { get; set; }

            public ExperienceEntry(byte[] rawData)
            {
                Exp = BitConverter.ToUInt32(rawData, 0);
                AddedHP = rawData[4];
                AddedAttack = rawData[5];
                AddedSpAttack = rawData[6];
                AddedDefense = rawData[7];
                AddedSpDefense = rawData[8];
                AddedSpeed = rawData[9];
            }
        }

        public Dictionary<int, List<ExperienceEntry>> Entries { get; set; } = new Dictionary<int, List<ExperienceEntry>>();

        public static async Task<Experience> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<Experience> OpenFile(IBinaryDataAccessor f)
        {
            const int entryLength = 0xC;
            const int tableLength = 0x4C0;
            var result = new Experience();
            long tableTotal = f.Length / tableLength;
            for (int tableCount = 0; tableCount < tableTotal; tableCount++)
            {
                var localEntries = new List<ExperienceEntry>(100);
                for (int entryCount = 0; entryCount < 100; entryCount++)
                {
                    localEntries.Add(new ExperienceEntry(await f.ReadArrayAsync(tableCount * tableLength + entryCount * entryLength, entryLength).ConfigureAwait(false)));
                }
                result.Entries.Add(tableCount, localEntries);
            }
            return result;
        }
    }
}
