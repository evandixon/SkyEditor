using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.RomEditor.Models.Common.Structures;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Threading.Tasks;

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
            public const int EntrySize = 26;

            public MoveData()
            {
            }

            public MoveData(byte[] data) : this(data.AsSpan())
            {
            }

            public MoveData(ReadOnlySpan<byte> data)
            {
                BasePower = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x00, 2));
                Type = data[0x02];
                Category = (MoveCategory)data[0x03];
                Bitfield1 = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x04, 2));
                Bitfield2 = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x06, 2));
                BasePP = data[0x08];

                Unk6 = data[0x09];
                Unk7 = data[0x0A];
                MoveAccuracy = data[0x0B];
                Unk9 = data[0x0C];
                Unk10 = data[0x0D];
                Unk11 = data[0x0E];
                Unk12 = data[0x0F];
                Unk13 = data[0x10];
                Unk14 = data[0x11];
                Unk15 = data[0x12];
                Unk16 = data[0x13];
                Unk17 = data[0x14];
                Unk18 = data[0x15];
                ResourceID = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x16, 2));
                Unk19 = data[0x18];
                Padding = data[0x19];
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
            public byte Padding { get; set; }

            public byte Target
            {
                get => (byte)(Bitfield1 & 0xF);
                set => Bitfield1 = (ushort)((Bitfield1 & ~0xF) | (value & 0xF));
            }

            public byte Range
            {
                get => (byte)((Bitfield1 >> 4) & 0xF);
                set => Bitfield1 = (ushort)((Bitfield1 & ~0xF0) | ((value & 0xF) << 4));
            }

            public byte Condition
            {
                get => (byte)((Bitfield1 >> 8) & 0xF);
                set => Bitfield1 = (ushort)((Bitfield1 & ~0xF00) | ((value & 0xF) << 8));
            }

            public void WriteTo(Span<byte> destination)
            {
                BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x00, 2), BasePower);
                destination[0x02] = Type;
                destination[0x03] = (byte)Category;
                BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x04, 2), Bitfield1);
                BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x06, 2), Bitfield2);
                destination[0x08] = BasePP;
                destination[0x09] = Unk6;
                destination[0x0A] = Unk7;
                destination[0x0B] = MoveAccuracy;
                destination[0x0C] = Unk9;
                destination[0x0D] = Unk10;
                destination[0x0E] = Unk11;
                destination[0x0F] = Unk12;
                destination[0x10] = Unk13;
                destination[0x11] = Unk14;
                destination[0x12] = Unk15;
                destination[0x13] = Unk16;
                destination[0x14] = Unk17;
                destination[0x15] = Unk18;
                BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x16, 2), ResourceID);
                destination[0x18] = Unk19;
                destination[0x19] = Padding;
            }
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
            while (moveDataBlockPtr + MoveData.EntrySize <= moveDataBlockEnd)
            {
                result.Moves.Add(new MoveData(await sir0.Data.ReadArrayAsync(moveDataBlockPtr, MoveData.EntrySize).ConfigureAwait(false)));
                moveDataBlockPtr += MoveData.EntrySize;
            }

            while (learnPtrTablePtr + 12 <= sir0.FooterOffset)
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
                        var (moveId, nextPtr) = await ReadVlqAsync(sir0.Data, currentByte, currentLearnPtr).ConfigureAwait(false);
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

        public byte[] ToByteArray()
        {
            var sir0 = new Sir0Builder(4) { PaddingByte = 0xAA };

            // 1. Move data table
            int moveDataPtr = sir0.Length;
            var moveBuffer = new byte[MoveData.EntrySize];
            foreach (var move in Moves)
            {
                move.WriteTo(moveBuffer);
                sir0.Write(sir0.Length, moveBuffer);
            }

            // Align to 4 bytes before learnset data
            sir0.AlignTo(4, 0xAA);

            // 2. Learnset lists
            var learnsetPtrs = new List<(int LevelUpPtr, int TmPtr, int EggPtr)>(PokemonLearnsets.Count);
            foreach (var learnset in PokemonLearnsets)
            {
                int lvlPtr = 0;
                if (learnset.LevelUpMoves.Count > 0)
                {
                    lvlPtr = sir0.Length;
                    foreach (var (level, moveId) in learnset.LevelUpMoves)
                    {
                        WriteVlq(sir0, moveId);
                        sir0.WriteByte(level);
                    }
                    sir0.WriteByte(0);
                }

                int tmPtr = 0;
                if (learnset.TMMoves.Count > 0)
                {
                    tmPtr = sir0.Length;
                    foreach (ushort moveId in learnset.TMMoves)
                    {
                        WriteVlq(sir0, moveId);
                    }
                    sir0.WriteByte(0);
                }

                int eggPtr = 0;
                if (learnset.EggMoves.Count > 0)
                {
                    eggPtr = sir0.Length;
                    foreach (ushort moveId in learnset.EggMoves)
                    {
                        WriteVlq(sir0, moveId);
                    }
                    sir0.WriteByte(0);
                }

                learnsetPtrs.Add((lvlPtr, tmPtr, eggPtr));
            }

            sir0.AlignTo(4, 0xAA);

            // 3. Learnset pointer table
            int learnsetTablePtr = sir0.Length;
            foreach (var (lvlPtr, tmPtr, eggPtr) in learnsetPtrs)
            {
                sir0.WriteOptionalPointer(lvlPtr);
                sir0.WriteOptionalPointer(tmPtr);
                sir0.WriteOptionalPointer(eggPtr);
            }

            // 4. SIR0 SubHeader
            sir0.SubHeaderOffset = sir0.Length;
            sir0.WritePointer(sir0.Length, moveDataPtr);
            sir0.WritePointer(sir0.Length, learnsetTablePtr);

            return sir0.ToByteArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }

        private static void WriteVlq(Sir0Builder sir0, ushort value)
        {
            if (value == 0)
            {
                sir0.WriteByte(0);
                return;
            }

            Span<byte> buf = stackalloc byte[3];
            int count = 0;
            uint remaining = value;
            buf[count++] = (byte)(remaining & 0x7F);
            remaining >>= 7;
            while (remaining > 0)
            {
                buf[count++] = (byte)((remaining & 0x7F) | 0x80);
                remaining >>= 7;
            }

            for (int i = count - 1; i >= 0; i--)
            {
                sir0.WriteByte(buf[i]);
            }
        }

        private static async Task<(ushort value, int nextPtr)> ReadVlqAsync(IReadOnlyBinaryDataAccessor data, byte firstByte, int ptr)
        {
            uint val = 0;
            byte b = firstByte;
            while ((b & 0x80) != 0)
            {
                val = (val << 7) | (uint)(b & 0x7F);
                b = await data.ReadByteAsync(ptr++).ConfigureAwait(false);
            }
            val = (val << 7) | (uint)(b & 0x7F);
            return ((ushort)val, ptr);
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
                var (moveId, nextPtr) = await ReadVlqAsync(data, currentByte, currentLearnPtr).ConfigureAwait(false);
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
