using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Common.Structures;

namespace SkyEditor.RomEditor.Domain.Explorers.Structures
{
    public class ItemP
    {
        public List<Item> Items { get; set; } = new List<Item>();

        public class Item
        {
            public byte[] RawData { get; set; }
            public int Index { get; set; }

            public ushort BuyPrice
            {
                get => BitConverter.ToUInt16(RawData, 0);
                set
                {
                    var b = BitConverter.GetBytes(value);
                    RawData[0] = b[0];
                    RawData[1] = b[1];
                }
            }

            public ushort SellPrice
            {
                get => BitConverter.ToUInt16(RawData, 2);
                set
                {
                    var b = BitConverter.GetBytes(value);
                    RawData[2] = b[0];
                    RawData[3] = b[1];
                }
            }

            public ItemCategory Category
            {
                get => (ItemCategory)RawData[4];
                set => RawData[4] = (byte)value;
            }

            /// <summary>
            /// Reference to the item sprite to be used in-game.
            /// </summary>
            public byte Sprite
            {
                get => RawData[5];
                set => RawData[5] = value;
            }

            /// <summary>
            /// ID the game refers to the item by.
            /// </summary>
            public ushort ID
            {
                get => BitConverter.ToUInt16(RawData, 6);
                set
                {
                    var b = BitConverter.GetBytes(value);
                    RawData[6] = b[0];
                    RawData[7] = b[1];
                }
            }

            /// <summary>
            /// If the item is an unused TM/HM or an Orb, this is the ID of the contained Move.
            /// </summary>
            public ushort ItemParameter1
            {
                get => BitConverter.ToUInt16(RawData, 8);
                set
                {
                    var b = BitConverter.GetBytes(value);
                    RawData[8] = b[0];
                    RawData[9] = b[1];
                }
            }

            public byte B10 { get => RawData[10]; set => RawData[10] = value; }
            public byte B11 { get => RawData[11]; set => RawData[11] = value; }
            public byte B12 { get => RawData[12]; set => RawData[12] = value; }
            public byte B13 { get => RawData[13]; set => RawData[13] = value; }
            public byte B14 { get => RawData[14]; set => RawData[14] = value; }

            /// <summary>
            /// Unknown, usually is set to 0.
            /// Probably padding to make the item's length 16 bytes.
            /// </summary>
            public byte B15 { get => RawData[15]; set => RawData[15] = value; }

            public Item(byte[] data)
            {
                RawData = data;
            }

            public Item() : this(new byte[16])
            {
            }

            public enum ItemCategory : byte
            {
                Projectile = 0,
                Arc = 1,
                Seed_Drink = 2,
                Food_Gummi = 3,
                HoldItem = 4,
                HM_TM = 5,
                Poke_Money = 6,
                NA = 7,
                Evolution_Misc = 8,
                Orb = 9,
                LinkBox = 0xA,
                UsedTM = 0xB,
                Box1 = 0xC,
                Box2 = 0xD,
                Box3 = 0xE,
                SpecificItems = 0xF
            }
        }

        public static async Task<ItemP> OpenFile(string filename, IFileSystem provider)
        {
            var data = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return OpenFile(data);
        }

        public static ItemP OpenFile(byte[] data)
        {
            using var sir0 = new Sir0(data);
            var subHeader = sir0.SubHeader.ReadArray();
            var result = new ItemP();
            for (int count = 0; count + 16 <= subHeader.Length; count += 16)
            {
                var item = new Item(subHeader.Skip(count).Take(16).ToArray())
                {
                    Index = count / 16
                };
                result.Items.Add(item);
            }
            return result;
        }

        public byte[] ToByteArray()
        {
            var builder = new Sir0Builder(4) { PaddingByte = 0xAA };
            int start = builder.Length;
            foreach (var item in Items)
            {
                builder.Write(builder.Length, item.RawData.Take(16).ToArray());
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
