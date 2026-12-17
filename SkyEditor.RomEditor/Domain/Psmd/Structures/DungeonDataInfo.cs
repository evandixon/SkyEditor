using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    public class DungeonDataInfo
    {
        private const int EntryLength = 0x18;

        public class DungeonDataInfoEntry
        {
            private readonly byte[] rawData;

            public ushort DungeonID => BitConverter.ToUInt16(rawData, 0);
            private ushort Unknown => BitConverter.ToUInt16(rawData, 4);

            public byte[] ToBytes() => rawData;

            public DungeonDataInfoEntry(byte[] rawData)
            {
                this.rawData = rawData;
            }
        }

        public List<DungeonDataInfoEntry> Entries { get; set; } = new List<DungeonDataInfoEntry>();

        public static async Task<DungeonDataInfo> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<DungeonDataInfo> OpenFile(IBinaryDataAccessor f)
        {
            var result = new DungeonDataInfo();
            long numEntries = f.Length / EntryLength;
            for (long count = 0; count < numEntries; count++)
            {
                result.Entries.Add(new DungeonDataInfoEntry(await f.ReadArrayAsync(count * EntryLength, EntryLength).ConfigureAwait(false)));
            }
            return result;
        }
    }
}
