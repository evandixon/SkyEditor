using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Common.Structures;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class WazaP
    {
        public enum MoveCategory : byte
        {
            Physical = 0,
            Special = 1,
            Status = 2
        }

        public class MoveData
        {
            public MoveData(byte[] data)
            {
                BasePower = BitConverter.ToUInt16(data, 0);
                Type = data[2];
                Category = (MoveCategory)data[3];
                Bitfield1 = BitConverter.ToUInt16(data, 4);
                Bitfield2 = BitConverter.ToUInt16(data, 6);
                BasePP = data[8];

                Unk6 = data[9];
                Unk7 = data[0xA];
                MoveAccuracy = data[0xB];
                Unk9 = data[0xC];
                Unk10 = data[0xD];
                Unk11 = data[0xE];
                Unk12 = data[0xF];
                Unk13 = data[0x10];
                Unk14 = data[0x11];
                Unk15 = data[0x12];
                Unk16 = data[0x13];
                Unk17 = data[0x14];
                Unk18 = data[0x15];
                ResourceID = BitConverter.ToUInt16(data, 0x16);
                Unk19 = data[0x18];
            }

            public ushort BasePower { get; set; }
            public byte Type { get; set; }
            public MoveCategory Category { get; set; }
            public ushort Bitfield1 { get; set; }
            public ushort Bitfield2 { get; set; }
            public byte BasePP { get; set; }
            public byte Unk6 { get; set; }
            public byte Unk7 { get; set; }
            public byte MoveAccuracy { get; set; }
            public byte Unk9 { get; set; }
            public byte Unk10 { get; set; }
            public byte Unk11 { get; set; }
            public byte Unk12 { get; set; }
            public byte Unk13 { get; set; }
            public byte Unk14 { get; set; }
            public byte Unk15 { get; set; }
            public byte Unk16 { get; set; }
            public byte Unk17 { get; set; }
            public byte Unk18 { get; set; }
            public ushort ResourceID { get; set; }
            public byte Unk19 { get; set; }
        }

        public class PokemonMoves
        {
            /// <summary>
            /// The level-up moveset. Item1=Level, Item2=Move
            /// </summary>
            public List<Tuple<byte, ushort>> LevelUpMoves { get; set; } = new List<Tuple<byte, ushort>>();
            public List<ushort> TMMoves { get; set; } = new List<ushort>();
            public List<ushort> EggMoves { get; set; } = new List<ushort>();

            public PokemonMoves Clone()
            {
                var m = new PokemonMoves();
                foreach (var item in LevelUpMoves)
                {
                    m.LevelUpMoves.Add(new Tuple<byte, ushort>(item.Item1, item.Item2));
                }
                m.TMMoves.AddRange(TMMoves);
                m.EggMoves.AddRange(EggMoves);
                return m;
            }
        }

        public List<MoveData> Moves { get; set; } = new List<MoveData>();
        public List<PokemonMoves> PokemonLearnsets { get; set; } = new List<PokemonMoves>();

        public static async Task<WazaP> OpenFile(string filename, IFileSystem provider)
        {
            var data = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return await OpenFile(data).ConfigureAwait(false);
        }

        public static async Task<WazaP> OpenFile(byte[] data)
        {
            using var sir0 = new Sir0(data);
            var result = new WazaP();

            int moveDataBlockPtr = await sir0.SubHeader.ReadInt32Async(0).ConfigureAwait(false);
            int learnPtrTablePtr = await sir0.SubHeader.ReadInt32Async(4).ConfigureAwait(false);

            int moveDataBlockEnd = learnPtrTablePtr;
            while (moveDataBlockPtr + 26 < moveDataBlockEnd)
            {
                result.Moves.Add(new MoveData(await sir0.Data.ReadArrayAsync(moveDataBlockPtr, 26).ConfigureAwait(false)));
                moveDataBlockPtr += 26;
            }

            while (true)
            {
                int currentLearnPtr = await sir0.Data.ReadInt32Async(learnPtrTablePtr).ConfigureAwait(false);
                learnPtrTablePtr += 4;

                if (unchecked((uint)currentLearnPtr) == 0xAAAAAAAA)
                {
                    break;
                }

                var moves = new PokemonMoves();

                // Level-up data
                if (currentLearnPtr > 0)
                {
                    byte currentByte = await sir0.Data.ReadByteAsync(currentLearnPtr++).ConfigureAwait(false);
                    while (currentByte > 0)
                    {
                        var (moveId, nextPtr) = await ReadMoveIdAsync(sir0.Data, currentByte, currentLearnPtr).ConfigureAwait(false);
                        currentLearnPtr = nextPtr;
                        byte level = await sir0.Data.ReadByteAsync(currentLearnPtr++).ConfigureAwait(false);
                        moves.LevelUpMoves.Add(new Tuple<byte, ushort>(level, moveId));
                        currentByte = await sir0.Data.ReadByteAsync(currentLearnPtr++).ConfigureAwait(false);
                    }
                }

                // TM Data
                currentLearnPtr = await sir0.Data.ReadInt32Async(learnPtrTablePtr).ConfigureAwait(false);
                learnPtrTablePtr += 4;
                await ReadMoveListAsync(sir0.Data, currentLearnPtr, moves.TMMoves).ConfigureAwait(false);

                // Egg Data
                currentLearnPtr = await sir0.Data.ReadInt32Async(learnPtrTablePtr).ConfigureAwait(false);
                learnPtrTablePtr += 4;
                await ReadMoveListAsync(sir0.Data, currentLearnPtr, moves.EggMoves).ConfigureAwait(false);

                result.PokemonLearnsets.Add(moves);
            }

            return result;
        }

        private static async Task<(ushort moveId, int nextPtr)> ReadMoveIdAsync(IReadOnlyBinaryDataAccessor data, byte firstByte, int ptr)
        {
            if (firstByte > 128)
            {
                int part1 = (firstByte - 128) << 7;
                byte part2 = await data.ReadByteAsync(ptr++).ConfigureAwait(false);
                return ((ushort)(part1 | part2), ptr);
            }
            return (firstByte, ptr);
        }

        private static async Task ReadMoveListAsync(IReadOnlyBinaryDataAccessor data, int currentLearnPtr, List<ushort> target)
        {
            if (currentLearnPtr <= 0)
            {
                return;
            }

            byte currentByte = await data.ReadByteAsync(currentLearnPtr++).ConfigureAwait(false);
            while (currentByte > 0)
            {
                var (moveId, nextPtr) = await ReadMoveIdAsync(data, currentByte, currentLearnPtr).ConfigureAwait(false);
                currentLearnPtr = nextPtr;
                if (!target.Contains(moveId))
                {
                    target.Add(moveId);
                }
                currentByte = await data.ReadByteAsync(currentLearnPtr++).ConfigureAwait(false);
            }
        }
    }
}
