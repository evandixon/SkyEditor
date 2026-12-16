using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class TableDatItemList
    {
        public class TableDatItem
        {
            public TableDatItem(ushort itemId, float obtainPercentage)
            {
                ItemID = itemId;
                ObtainPercentage = obtainPercentage;
            }

            public float ObtainPercentage { get; set; }
            public ushort ItemID { get; set; }

            public override string ToString()
            {
                return $"Item {ItemID}, {ObtainPercentage * 100}%";
            }
        }

        public List<TableDatItem> Items { get; set; } = new List<TableDatItem>();

        public static async Task<TableDatItemList> OpenFile(string filename, IFileSystem provider)
        {
            using var file = new BinaryFile(filename, provider);
            return await OpenFile(file).ConfigureAwait(false);
        }

        public static async Task<TableDatItemList> OpenFile(IBinaryDataAccessor file)
        {
            var result = new TableDatItemList();
            if (file.Length >= 2)
            {
                var itemCount = await file.ReadUInt16Async(0).ConfigureAwait(false);
                for (int count = 2; count <= (itemCount - 1) * 4; count += 4)
                {
                    var itemId = await file.ReadUInt16Async(count + 2).ConfigureAwait(false);
                    float percentage;
                    if (count == 2)
                    {
                        percentage = (await file.ReadUInt16Async(count).ConfigureAwait(false)) / 1024f;
                    }
                    else
                    {
                        var current = await file.ReadUInt16Async(count).ConfigureAwait(false);
                        var prev = await file.ReadUInt16Async(count - 4).ConfigureAwait(false);
                        percentage = (current - prev) / 1024f;
                    }
                    result.Items.Add(new TableDatItem(itemId, percentage));
                }
            }
            return result;
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            using var file = new BinaryFile(new byte[2 + Items.Count * 4]);
            await file.WriteUInt16Async(0, (ushort)Items.Count).ConfigureAwait(false);
            float cumulative = 0;
            for (int count = 0; count < Items.Count; count++)
            {
                cumulative += Items[count].ObtainPercentage;
                await file.WriteUInt16Async(count * 4 + 2, (ushort)(cumulative * 1024)).ConfigureAwait(false);
                await file.WriteUInt16Async(count * 4 + 4, Items[count].ItemID).ConfigureAwait(false);
            }
            await provider.WriteAllBytesAsync(destination, await file.ReadArrayAsync(0, (int)file.Length).ConfigureAwait(false)).ConfigureAwait(false);
        }
    }
}
