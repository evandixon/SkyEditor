using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Common.Structures;

namespace SkyEditor.RomEditor.Domain.Explorers.Structures
{
    public class Mappa
    {
        public enum FloorStructure : byte
        {
            /// <summary>Medium-Large (Biggest 6 x 4)</summary>
            MediumLarge = 0,
            /// <summary>Small (Biggest 2 x 3)</summary>
            Small = 1,
            /// <summary>One-Room Monster House</summary>
            OneRoomMonsterHouse = 2,
            /// <summary>Outer Square (Long hallway around edges of map with 8 rooms inside)</summary>
            OuterSquare = 3,
            /// <summary>CrossRoads (3 rooms at top and bottom and 2 rooms at left and right side with a string of hallways in the middle of the map connecting the rooms)</summary>
            CrossRoads = 4,
            /// <summary>Two-Room (One of them has a Monster House)</summary>
            TwoRoom = 5,
            /// <summary>Line (1 horizontal straight line of 5 rooms)</summary>
            Line = 6,
            /// <summary>Cross (5 Rooms in form of Cross; 3 x 3 with Top Left, Top Right, Bottom Left, and Bottom Right Room missing)</summary>
            Cross = 7,
            /// <summary>Small-Medium (Biggest 4 x 2)</summary>
            SmallMedium4x2 = 8,
            /// <summary>"Beetle" (1 Giant Room in middle of map with 3 vertical rooms to the left of it and to the right of it)</summary>
            Beetle = 9,
            /// <summary>Outer Rooms (All Rooms at edge of map; Biggest 6 x 4 with no rooms in the middle)</summary>
            OuterRooms = 0xA,
            /// <summary>Small-Medium (Biggest 3 x 3)</summary>
            SmallMedium3x3 = 0xB,
            /// <summary>Medium-Large (Biggest 6 x 4)</summary>
            MediumLarge2 = 0xC,
            /// <summary>Medium-Large (Biggest 6 x 4)</summary>
            MediumLarge3 = 0xD,
            /// <summary>Medium-Large (Biggest 6 x 4)</summary>
            MediumLarge4 = 0xE,
            /// <summary>Medium-Large (Biggest 6 x 4)</summary>
            MediumLarge5 = 0xF
        }

        public struct FloorIndex
        {
            public FloorIndex(byte[] rawData)
            {
                AttributeIndex = BitConverter.ToUInt16(rawData, 0);
                PokemonSpawnIndex = BitConverter.ToUInt16(rawData, 2);
                TrapSpawnIndex = BitConverter.ToUInt16(rawData, 4);
                ItemSpawnIndex = BitConverter.ToUInt16(rawData, 6);
                KeckleonShopIndex = BitConverter.ToUInt16(rawData, 8);
                MonsterHouseItemIndex = BitConverter.ToUInt16(rawData, 10);
                BuriedItemIndex = BitConverter.ToUInt16(rawData, 12);
                Unknown1 = BitConverter.ToUInt16(rawData, 14);
                Unknown2 = BitConverter.ToUInt16(rawData, 16);
            }

            public byte[] GetBytes()
            {
                var result = new List<byte>(18);
                result.AddRange(BitConverter.GetBytes(AttributeIndex));
                result.AddRange(BitConverter.GetBytes(PokemonSpawnIndex));
                result.AddRange(BitConverter.GetBytes(TrapSpawnIndex));
                result.AddRange(BitConverter.GetBytes(ItemSpawnIndex));
                result.AddRange(BitConverter.GetBytes(KeckleonShopIndex));
                result.AddRange(BitConverter.GetBytes(MonsterHouseItemIndex));
                result.AddRange(BitConverter.GetBytes(BuriedItemIndex));
                result.AddRange(BitConverter.GetBytes(Unknown1));
                result.AddRange(BitConverter.GetBytes(Unknown2));
                return result.ToArray();
            }

            public ushort AttributeIndex { get; set; }
            public ushort PokemonSpawnIndex { get; set; }
            public ushort TrapSpawnIndex { get; set; }
            public ushort ItemSpawnIndex { get; set; }
            public ushort KeckleonShopIndex { get; set; }
            public ushort MonsterHouseItemIndex { get; set; }
            public ushort BuriedItemIndex { get; set; }
            public ushort Unknown1 { get; set; }
            public ushort Unknown2 { get; set; }

            public bool IsDefault() =>
                AttributeIndex == 0 && PokemonSpawnIndex == 0 && TrapSpawnIndex == 0 &&
                ItemSpawnIndex == 0 && KeckleonShopIndex == 0 && MonsterHouseItemIndex == 0 &&
                BuriedItemIndex == 0 && Unknown1 == 0 && Unknown2 == 0;
        }

        public struct FloorAttribute
        {
            public FloorAttribute(byte[] rawData)
            {
                Layout = (FloorStructure)rawData[0];
                Unknown1 = rawData[1];
                TerrainAppearance = rawData[2];
                MusicIndex = rawData[3];
                Weather = rawData[4];
                Unknown5 = rawData[5];
                InitialPokemonDensity = rawData[6];
                KeckleonShopPercentage = rawData[7];
                MonsterHousePercentage = rawData[8];
                Flag9 = rawData[9];
                UnknownA = rawData[0xA];
                FlagB = rawData[0xB];
                RoomsWithWaterIndex = rawData[0xC];
                FlagD = rawData[0xD];
                FlagE = rawData[0xE];
                ItemDensity = rawData[0xF];
                TrapDensity = rawData[0x10];
                FloorCounter = rawData[0x11];
                EventIndex = rawData[0x12];
                Unknown13 = rawData[0x13];
                BuriedItemDensity = rawData[0x14];
                WaterDensity = rawData[0x15];
                DarknessLevel = rawData[0x16];
                CoinMax = rawData[0x17];
                Unknown18 = rawData[0x18];
                Unknown19 = rawData[0x19];
                Unknown1A = rawData[0x1A];
                Flag1B = rawData[0x1B];
                EnemyIQ = BitConverter.ToUInt16(rawData, 0x1C);
                Unknown1E = rawData[0x1E];
                Unknown1F = rawData[0x1F];
            }

            public byte[] GetBytes()
            {
                var result = new List<byte>(32)
                {
                    (byte)Layout, Unknown1, TerrainAppearance, MusicIndex, Weather, Unknown5,
                    InitialPokemonDensity, KeckleonShopPercentage, MonsterHousePercentage, Flag9,
                    UnknownA, FlagB, RoomsWithWaterIndex, FlagD, FlagE, ItemDensity, TrapDensity,
                    FloorCounter, EventIndex, Unknown13, BuriedItemDensity, WaterDensity,
                    DarknessLevel, CoinMax, Unknown18, Unknown19, Unknown1A, Flag1B
                };
                result.AddRange(BitConverter.GetBytes(EnemyIQ));
                result.Add(Unknown1E);
                result.Add(Unknown1F);
                return result.ToArray();
            }

            public FloorStructure Layout { get; set; }
            public byte Unknown1 { get; set; }
            public byte TerrainAppearance { get; set; }
            public byte MusicIndex { get; set; }
            public byte Weather { get; set; }
            public byte Unknown5 { get; set; }
            public byte InitialPokemonDensity { get; set; }
            public byte KeckleonShopPercentage { get; set; }
            public byte MonsterHousePercentage { get; set; }
            public byte Flag9 { get; set; }
            public byte UnknownA { get; set; }
            public byte FlagB { get; set; }
            public byte RoomsWithWaterIndex { get; set; }
            public byte FlagD { get; set; }
            public byte FlagE { get; set; }
            public byte ItemDensity { get; set; }
            public byte TrapDensity { get; set; }
            public byte FloorCounter { get; set; }
            public byte EventIndex { get; set; }
            public byte Unknown13 { get; set; }
            public byte BuriedItemDensity { get; set; }
            public byte WaterDensity { get; set; }
            public byte DarknessLevel { get; set; }
            public byte CoinMax { get; set; }
            public byte Unknown18 { get; set; }
            public byte Unknown19 { get; set; }
            public byte Unknown1A { get; set; }
            public byte Flag1B { get; set; }
            public ushort EnemyIQ { get; set; }
            public byte Unknown1E { get; set; }
            public byte Unknown1F { get; set; }
        }

        public struct PokemonSpawn
        {
            public PokemonSpawn(byte[] rawData)
            {
                Unknown = rawData[0];
                UnknownFlag = (rawData[1] & 0x1) == 1;
                Level = (byte)(rawData[1] >> 1);
                Probability1 = BitConverter.ToUInt16(rawData, 2);
                Probability2 = BitConverter.ToUInt16(rawData, 4);
                PokemonID = BitConverter.ToUInt16(rawData, 6);
            }

            public byte[] GetBytes()
            {
                var result = new List<byte>(8)
                {
                    Unknown,
                    (byte)((Level << 1) | (UnknownFlag ? 1 : 0))
                };
                result.AddRange(BitConverter.GetBytes(Probability1));
                result.AddRange(BitConverter.GetBytes(Probability2));
                result.AddRange(BitConverter.GetBytes(PokemonID));
                return result.ToArray();
            }

            public byte Unknown { get; set; }
            public bool UnknownFlag { get; set; }
            public byte Level { get; set; }
            public ushort Probability1 { get; set; }
            public ushort Probability2 { get; set; }
            public ushort PokemonID { get; set; }

            public bool IsDefault() =>
                Unknown == 0 && !UnknownFlag && Level == 0 && Probability1 == 0 && Probability2 == 0 && PokemonID == 0;
        }

        public class DungeonBalance
        {
            public List<FloorBalance> Floors { get; set; } = new List<FloorBalance>();
        }

        public class FloorBalance
        {
            public List<PokemonSpawn> PokemonSpawns { get; set; } = new List<PokemonSpawn>();
            public FloorAttribute Attributes { get; set; }
            public FloorIndex RawIndex { get; set; }
        }

        public List<DungeonBalance> Dungeons { get; set; } = new List<DungeonBalance>();
        private List<List<FloorIndex>> RawFloorIndexes { get; set; } = new List<List<FloorIndex>>();
        private List<FloorAttribute> RawAttributeData { get; set; } = new List<FloorAttribute>();
        private List<List<PokemonSpawn>> RawPokemonSpawns { get; set; } = new List<List<PokemonSpawn>>();
        private List<byte[]> SuperRawItemSpawnData { get; set; } = new List<byte[]>();
        private List<byte[]> SuperRawBlock5 { get; set; } = new List<byte[]>();

        private void ProcessBlocks()
        {
            Dungeons = new List<DungeonBalance>();
            foreach (var dungeon in RawFloorIndexes)
            {
                var dungeonEntry = new DungeonBalance();
                foreach (var floor in dungeon)
                {
                    var floorEntry = new FloorBalance
                    {
                        RawIndex = floor,
                        Attributes = RawAttributeData[floor.AttributeIndex]
                    };
                    floorEntry.PokemonSpawns.AddRange(RawPokemonSpawns[floor.PokemonSpawnIndex]);
                    dungeonEntry.Floors.Add(floorEntry);
                }
                Dungeons.Add(dungeonEntry);
            }
        }

        private void UnProcessBlocks()
        {
            RawPokemonSpawns.Clear();
            RawAttributeData.Clear();
            RawFloorIndexes.Clear();

            foreach (var dungeon in Dungeons)
            {
                var dungeonIndex = new List<FloorIndex>();
                foreach (var floor in dungeon.Floors)
                {
                    var index = floor.RawIndex;
                    RawPokemonSpawns.Add(floor.PokemonSpawns);
                    index.PokemonSpawnIndex = (ushort)(RawPokemonSpawns.Count - 1);

                    RawAttributeData.Add(floor.Attributes);
                    index.AttributeIndex = (ushort)(RawAttributeData.Count - 1);

                    dungeonIndex.Add(index);
                }
                RawFloorIndexes.Add(dungeonIndex);
            }
        }

        public static async Task<Mappa> OpenFile(string filename, IFileSystem provider)
        {
            var data = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return await OpenFile(data).ConfigureAwait(false);
        }

        public static async Task<Mappa> OpenFile(byte[] data)
        {
            using var sir0 = new Sir0(data);
            var result = new Mappa();

            int floorIndexPointerBlockStart = await sir0.SubHeader.ReadInt32Async(0).ConfigureAwait(false);
            int attributeBlockPointer = await sir0.SubHeader.ReadInt32Async(4).ConfigureAwait(false);
            int itemSpawnPointerBlockPointer = await sir0.SubHeader.ReadInt32Async(8).ConfigureAwait(false);
            int spawnPointerBlockStart = await sir0.SubHeader.ReadInt32Async(0xC).ConfigureAwait(false);
            int ptr5 = await sir0.SubHeader.ReadInt32Async(0x10).ConfigureAwait(false);

            int pkmSpawnPtr1 = await sir0.Data.ReadInt32Async(spawnPointerBlockStart).ConfigureAwait(false);
            int itemSpawnPtr1 = await sir0.Data.ReadInt32Async(itemSpawnPointerBlockPointer).ConfigureAwait(false);

            result.LoadFloorIndex(sir0.Data, floorIndexPointerBlockStart);
            result.LoadAttributeData(sir0.Data, attributeBlockPointer, pkmSpawnPtr1);
            result.LoadItemSpawns(sir0, itemSpawnPointerBlockPointer);
            result.LoadPokemonSpawns(sir0.Data, spawnPointerBlockStart);
            result.LoadBlock5(sir0.Data, ptr5, itemSpawnPtr1);

            result.ProcessBlocks();
            return result;
        }

        private void LoadFloorIndex(IReadOnlyBinaryDataAccessor data, int pointerBlockPointer)
        {
            RawFloorIndexes = new List<List<FloorIndex>>();
            int currentPointerOffset = pointerBlockPointer;
            int entryPointer = data.ReadInt32(currentPointerOffset);
            var floorEntries = new List<FloorIndex>();

            while (true)
            {
                bool isFirstEntry = true;
                while (true)
                {
                    var currentIndex = new FloorIndex(data.ReadArray(entryPointer, 18));
                    if (currentIndex.IsDefault() && !isFirstEntry)
                    {
                        break;
                    }
                    if (!isFirstEntry)
                    {
                        floorEntries.Add(currentIndex);
                    }

                    isFirstEntry = false;
                    entryPointer += 18;
                    if (entryPointer >= pointerBlockPointer)
                    {
                        break;
                    }
                }

                RawFloorIndexes.Add(floorEntries);
                floorEntries = new List<FloorIndex>();

                if (entryPointer >= pointerBlockPointer)
                {
                    break;
                }

                currentPointerOffset += 4;
                entryPointer = data.ReadInt32(currentPointerOffset);
            }
        }

        private void LoadAttributeData(IReadOnlyBinaryDataAccessor data, int attributeBlockPointer, int nextPointer)
        {
            RawAttributeData = new List<FloorAttribute>();
            for (int count = attributeBlockPointer; count < nextPointer; count += 32)
            {
                RawAttributeData.Add(new FloorAttribute(data.ReadArray(count, 32)));
            }
        }

        private void LoadItemSpawns(Sir0 sir0, int pointerBlockPointer)
        {
            var pointers = new List<int>();
            int pointerPtr = pointerBlockPointer;
            while (true)
            {
                int pointer = sir0.Data.ReadInt32(pointerPtr);
                pointerPtr += 4;

                if (unchecked((uint)pointer) == 0xAAAAAAAA || pointer == 0)
                {
                    break;
                }
                else if (pointerPtr == sir0.SubHeaderOffset)
                {
                    pointers.Add(pointer);
                    break;
                }
                else
                {
                    pointers.Add(pointer);
                }
            }

            SuperRawItemSpawnData = ReadPointerChunks(sir0.Data, pointers, pointerBlockPointer);
        }

        private void LoadPokemonSpawns(IReadOnlyBinaryDataAccessor data, int pointerBlockPointer)
        {
            RawPokemonSpawns = new List<List<PokemonSpawn>>();
            int currentPointerOffset = pointerBlockPointer;
            int entryPointer = data.ReadInt32(currentPointerOffset);
            var spawnEntries = new List<PokemonSpawn>();

            while (true)
            {
                while (true)
                {
                    var currentSpawn = new PokemonSpawn(data.ReadArray(entryPointer, 8));
                    entryPointer += 8;
                    if (currentSpawn.IsDefault())
                    {
                        break;
                    }
                    spawnEntries.Add(currentSpawn);
                }

                RawPokemonSpawns.Add(spawnEntries);
                spawnEntries = new List<PokemonSpawn>();

                if (entryPointer >= pointerBlockPointer)
                {
                    break;
                }

                currentPointerOffset += 4;
                entryPointer = data.ReadInt32(currentPointerOffset);
            }
        }

        private void LoadBlock5(IReadOnlyBinaryDataAccessor data, int pointerBlockPointer, int pointerBlockEnd)
        {
            var pointers = new List<int>();
            for (int count = pointerBlockPointer; count < pointerBlockEnd; count += 4)
            {
                pointers.Add(data.ReadInt32(count));
            }
            SuperRawBlock5 = ReadPointerChunks(data, pointers, pointerBlockPointer);
        }

        private static List<byte[]> ReadPointerChunks(IReadOnlyBinaryDataAccessor data, List<int> pointers, int pointerBlockPointer)
        {
            var chunks = new List<byte[]>(pointers.Count);
            for (int count = 0; count < pointers.Count; count++)
            {
                int currentPointer = pointers[count];
                int nextPointer = count < pointers.Count - 1 ? pointers[count + 1] : pointerBlockPointer;
                chunks.Add(data.ReadArray(currentPointer, nextPointer - currentPointer));
            }
            return chunks;
        }

        public byte[] ToByteArray()
        {
            UnProcessBlocks();

            var builder = new Sir0Builder(4) { PaddingByte = 0xAA };

            // Floor Data section
            var floorIndexPointers = new List<int>();
            foreach (var dungeon in RawFloorIndexes)
            {
                floorIndexPointers.Add(builder.Length);
                builder.Write(builder.Length, new byte[0x12]);
                foreach (var floor in dungeon)
                {
                    builder.Write(builder.Length, floor.GetBytes());
                }
            }
            int floorIndexPointerBlockStart = builder.Length;
            foreach (int ptr in floorIndexPointers)
            {
                builder.WritePointer(builder.Length, ptr);
            }

            // Floor Attributes - no pointer block
            int attributeBlockPointer = builder.Length;
            foreach (var item in RawAttributeData)
            {
                builder.Write(builder.Length, item.GetBytes());
            }

            // Pokemon Spawns
            var pkmSpawnPointers = new List<int>();
            foreach (var dungeon in RawPokemonSpawns)
            {
                pkmSpawnPointers.Add(builder.Length);
                foreach (var spawn in dungeon)
                {
                    builder.Write(builder.Length, spawn.GetBytes());
                }
                builder.Write(builder.Length, new byte[8]);
            }
            int spawnPointerBlockStart = builder.Length;
            foreach (int ptr in pkmSpawnPointers)
            {
                builder.WritePointer(builder.Length, ptr);
            }

            // Data Block C (Block 5)
            int ptr5 = WriteChunkTable(builder, SuperRawBlock5);

            // Item spawns
            int itemSpawnPointerBlockPointer = WriteChunkTable(builder, SuperRawItemSpawnData);

            int paddingLength = 0x10 - (builder.Length % 0x10);
            if (paddingLength != 0x10)
            {
                builder.WritePadding(builder.Length, paddingLength, 0xAA);
            }

            builder.SubHeaderOffset = builder.Length;
            builder.WritePointer(builder.Length, floorIndexPointerBlockStart);
            builder.WritePointer(builder.Length, attributeBlockPointer);
            builder.WritePointer(builder.Length, itemSpawnPointerBlockPointer);
            builder.WritePointer(builder.Length, spawnPointerBlockStart);
            builder.WritePointer(builder.Length, ptr5);

            return builder.ToByteArray();
        }

        private static int WriteChunkTable(Sir0Builder builder, List<byte[]> chunks)
        {
            var pointers = new List<int>(chunks.Count);
            foreach (var item in chunks)
            {
                pointers.Add(builder.Length);
                builder.Write(builder.Length, item);
            }
            int pointerTableOffset = builder.Length;
            foreach (int ptr in pointers)
            {
                builder.WritePointer(builder.Length, ptr);
            }
            return pointerTableOffset;
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
