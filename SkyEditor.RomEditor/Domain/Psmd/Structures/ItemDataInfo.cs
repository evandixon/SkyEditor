using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    /// <remarks>Credit to Andibad for research.</remarks>
    public class ItemDataInfo
    {
        public class ItemDataInfoEntry
        {
            public ushort BuyPrice { get; set; }
            public ushort SellPrice { get; set; }

            public ItemDataInfoEntry(byte[] rawData)
            {
                BuyPrice = BitConverter.ToUInt16(rawData, 2);
                SellPrice = BitConverter.ToUInt16(rawData, 4);
            }
        }

        public List<ItemDataInfoEntry> Entries { get; set; } = new List<ItemDataInfoEntry>();

        public static async Task<ItemDataInfo> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<ItemDataInfo> OpenFile(IBinaryDataAccessor f)
        {
            const int entryLength = 0x24;
            var result = new ItemDataInfo();
            long count = f.Length / entryLength;
            for (long i = 0; i < count; i++)
            {
                result.Entries.Add(new ItemDataInfoEntry(await f.ReadArrayAsync(i * entryLength, entryLength).ConfigureAwait(false)));
            }
            return result;
        }
    }
}
