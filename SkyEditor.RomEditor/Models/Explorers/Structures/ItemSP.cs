using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Common.Structures;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class ItemSP
    {
        public struct Item
        {
            /// <summary>
            /// Rarity of the item (ex. *, **, ***). Also controls whether the item affects a Pokemon or a Type.
            /// </summary>
            public ItemRarity Rarity { get; set; }

            /// <summary>
            /// If the rarity is 1-4, the ID of the Type the item affects.
            /// If the rarity is 5-10, the ID of the Pokemon the item affects.
            /// </summary>
            public ushort TargetID { get; set; }

            public enum ItemRarity : ushort
            {
                None = 0,
                OneStar1_Type = 1,
                OneStar2_Type = 2,
                TwoStar_Type = 3,
                ThreeStar_Type = 4,

                OneStar1_Pokemon = 5,
                OneStar2_Pokemon = 6,
                TwoStar_Pokemon = 7,
                ThreeStar_Pokemon = 8,
                ThreeStar_HatchItem = 9,
                ThreeStar_Evolution_Pokemon = 10
            }

            public Item(ItemRarity rarity, ushort targetId)
            {
                Rarity = rarity;
                TargetID = targetId;
            }
        }

        public List<Item> Items { get; set; } = new List<Item>();

        public static async Task<ItemSP> OpenFile(string filename, IFileSystem provider)
        {
            var data = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return OpenFile(data);
        }

        public static ItemSP OpenFile(byte[] data)
        {
            using var sir0 = new Sir0(data);
            var subHeader = sir0.SubHeader.ReadArray();
            var result = new ItemSP();
            for (int count = 0; count + 4 <= subHeader.Length; count += 4)
            {
                result.Items.Add(new Item(
                    (Item.ItemRarity)BitConverter.ToUInt16(subHeader, count + 0),
                    BitConverter.ToUInt16(subHeader, count + 2)));
            }
            return result;
        }

        public byte[] ToByteArray()
        {
            var builder = new Sir0Builder(4) { PaddingByte = 0xAA };
            int start = builder.Length;
            foreach (var item in Items)
            {
                builder.Write(builder.Length, BitConverter.GetBytes((ushort)item.Rarity));
                builder.Write(builder.Length, BitConverter.GetBytes(item.TargetID));
            }
            builder.SubHeaderOffset = start;
            return builder.ToByteArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
