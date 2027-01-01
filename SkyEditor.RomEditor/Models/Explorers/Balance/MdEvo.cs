using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Balance
{
    /// <summary>
    /// Represents BALANCE/md_evo.bin (used by the ChangeEvoSystem patch).
    /// </summary>
    public class MdEvo
    {
        public const int EntrySize = 32;
        public const int StatsSize = 10;
        public const int MaxEvos = 8;
        public const int MaxEggs = 6;

        public class MdEvoEntry
        {
            public List<ushort> Evos { get; set; } = new List<ushort>();
            public List<ushort> Eggs { get; set; } = new List<ushort>();

            public static MdEvoEntry FromBytes(ReadOnlySpan<byte> data)
            {
                ushort nbEvos = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x00, 2));
                var evos = new List<ushort>(Math.Min((int)nbEvos, MaxEvos));
                for (int i = 0; i < Math.Min((int)nbEvos, MaxEvos); i++)
                {
                    evos.Add(BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x02 + i * 2, 2)));
                }

                ushort nbEggs = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x12, 2));
                var eggs = new List<ushort>(Math.Min((int)nbEggs, MaxEggs));
                for (int i = 0; i < Math.Min((int)nbEggs, MaxEggs); i++)
                {
                    eggs.Add(BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x14 + i * 2, 2)));
                }

                return new MdEvoEntry
                {
                    Evos = evos,
                    Eggs = eggs
                };
            }

            public void WriteTo(Span<byte> destination)
            {
                destination.Slice(0, EntrySize).Clear();

                ushort nbEvos = (ushort)Math.Min(Evos.Count, MaxEvos);
                BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x00, 2), nbEvos);
                for (int i = 0; i < nbEvos; i++)
                {
                    BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x02 + i * 2, 2), Evos[i]);
                }

                ushort nbEggs = (ushort)Math.Min(Eggs.Count, MaxEggs);
                BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x12, 2), nbEggs);
                for (int i = 0; i < nbEggs; i++)
                {
                    BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x14 + i * 2, 2), Eggs[i]);
                }
            }
        }

        public class MdEvoStats
        {
            public short HpBonus { get; set; }
            public short AttackBonus { get; set; }
            public short SpecialAttackBonus { get; set; }
            public short DefenseBonus { get; set; }
            public short SpecialDefenseBonus { get; set; }

            public static MdEvoStats FromBytes(ReadOnlySpan<byte> data)
            {
                return new MdEvoStats
                {
                    HpBonus = BinaryPrimitives.ReadInt16LittleEndian(data.Slice(0x00, 2)),
                    AttackBonus = BinaryPrimitives.ReadInt16LittleEndian(data.Slice(0x02, 2)),
                    SpecialAttackBonus = BinaryPrimitives.ReadInt16LittleEndian(data.Slice(0x04, 2)),
                    DefenseBonus = BinaryPrimitives.ReadInt16LittleEndian(data.Slice(0x06, 2)),
                    SpecialDefenseBonus = BinaryPrimitives.ReadInt16LittleEndian(data.Slice(0x08, 2))
                };
            }

            public void WriteTo(Span<byte> destination)
            {
                BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x00, 2), HpBonus);
                BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x02, 2), AttackBonus);
                BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x04, 2), SpecialAttackBonus);
                BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x06, 2), DefenseBonus);
                BinaryPrimitives.WriteInt16LittleEndian(destination.Slice(0x08, 2), SpecialDefenseBonus);
            }
        }

        public List<MdEvoEntry> Entries { get; set; } = new List<MdEvoEntry>();
        public List<MdEvoStats> Stats { get; set; } = new List<MdEvoStats>();

        public static MdEvo FromBytes(byte[] rawData)
        {
            if (rawData == null)
            {
                throw new ArgumentNullException(nameof(rawData));
            }
            if (rawData.Length < 4)
            {
                throw new InvalidDataException("md_evo.bin is too short.");
            }

            uint limit = BinaryPrimitives.ReadUInt32LittleEndian(rawData.AsSpan(0, 4));
            if (limit > rawData.Length || limit < 4)
            {
                throw new InvalidDataException($"Invalid md_evo.bin limit offset: {limit}.");
            }

            var result = new MdEvo();
            for (int offset = 4; offset + EntrySize <= limit; offset += EntrySize)
            {
                result.Entries.Add(MdEvoEntry.FromBytes(rawData.AsSpan(offset, EntrySize)));
            }

            for (int offset = (int)limit; offset + StatsSize <= rawData.Length; offset += StatsSize)
            {
                result.Stats.Add(MdEvoStats.FromBytes(rawData.AsSpan(offset, StatsSize)));
            }

            return result;
        }

        public static async Task<MdEvo> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData);
        }

        public byte[] ToByteArray()
        {
            uint limit = (uint)(4 + Entries.Count * EntrySize);
            int totalSize = (int)limit + Stats.Count * StatsSize;
            var output = new byte[totalSize];
            var span = output.AsSpan();

            BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(0, 4), limit);

            for (int i = 0; i < Entries.Count; i++)
            {
                Entries[i].WriteTo(span.Slice(4 + i * EntrySize, EntrySize));
            }

            for (int i = 0; i < Stats.Count; i++)
            {
                Stats[i].WriteTo(span.Slice((int)limit + i * StatsSize, StatsSize));
            }

            return output;
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
