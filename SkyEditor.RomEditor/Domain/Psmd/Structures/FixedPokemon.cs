using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Common.Structures;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    public class FixedPokemon
    {
        public List<PokemonEntry> Entries { get; set; } = new List<PokemonEntry>();

        /// <summary>
        /// Gets the entries that define starter Pokemon (and sometimes their 2nd non-final form).
        /// </summary>
        protected List<PokemonEntry> StarterEntries => Entries.Skip(17).Take(38).ToList();

        public static async Task<FixedPokemon> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<FixedPokemon> OpenFile(IReadOnlyBinaryDataAccessor f)
        {
            using var sir0 = new Sir0(f);
            var result = new FixedPokemon();

            uint numEntries = await sir0.SubHeader.ReadUInt32Async(0).ConfigureAwait(false);
            uint entry0Offset = await sir0.SubHeader.ReadUInt32Async(8).ConfigureAwait(false);
            uint entry1Offset = await sir0.SubHeader.ReadUInt32Async(12).ConfigureAwait(false);
            uint entrySize = entry1Offset - entry0Offset;

            if (entrySize == 0x30)
            {
                for (int count = 0; count < (int)numEntries - 1; count++)
                {
                    uint dataPointer = await sir0.SubHeader.ReadUInt32Async(8 + count * 4).ConfigureAwait(false);
                    result.Entries.Add(new PokemonEntryPsmd(await sir0.Data.ReadArrayAsync(dataPointer, 0x30).ConfigureAwait(false)));
                }
            }
            else if (entrySize == 0x20)
            {
                for (int count = 0; count < (int)numEntries - 1; count++)
                {
                    uint dataPointer = await sir0.SubHeader.ReadUInt32Async(8 + count * 4).ConfigureAwait(false);
                    result.Entries.Add(new PokemonEntryGti(await sir0.Data.ReadArrayAsync(dataPointer, 0x20).ConfigureAwait(false)));
                }
            }
            else
            {
                throw new NotSupportedException("The fixed_pokemon entry size is not supported.");
            }

            return result;
        }

        public static async Task<bool> IsOfType(IReadOnlyBinaryDataAccessor file, string? filename = null)
        {
            if (file.Length < 16 || await file.ReadInt32Async(0).ConfigureAwait(false) != 0x30524953) // "SIR0"
            {
                return false;
            }
            return string.Equals(Path.GetFileName(filename), "fixed_pokemon.bin", StringComparison.OrdinalIgnoreCase);
        }

        public byte[] ToByteArray()
        {
            var builder = new Sir0Builder(4);
            var offsets = new List<int>(Entries.Count);
            foreach (var item in Entries)
            {
                offsets.Add(builder.Length);
                builder.Write(builder.Length, item.GetBytes());
            }

            builder.SubHeaderOffset = builder.Length;
            builder.WriteInt32(builder.Length, Entries.Count);
            builder.WriteInt32(builder.Length, 0);
            foreach (int offset in offsets)
            {
                builder.WritePointer(builder.Length, offset);
            }

            return builder.ToByteArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }

        public abstract class PokemonEntry
        {
            public short PokemonID { get; set; }
            public abstract byte[] GetBytes();
        }

        public class PokemonEntryGti : PokemonEntry
        {
            private readonly byte[] data;

            public PokemonEntryGti(byte[] rawData)
            {
                data = rawData;
                PokemonID = BitConverter.ToInt16(rawData, 0);
            }

            public override byte[] GetBytes()
            {
                var pid = BitConverter.GetBytes(PokemonID);
                data[0] = pid[0];
                data[1] = pid[1];
                return data;
            }

            public override string ToString() => PokemonID.ToString();
        }

        public class PokemonEntryPsmd : PokemonEntry
        {
            private readonly byte[] data;

            public PokemonEntryPsmd(byte[] rawData)
            {
                data = rawData;
                PokemonID = BitConverter.ToInt16(rawData, 0);
                HPBoost = BitConverter.ToInt16(rawData, 2);
                Move1 = BitConverter.ToUInt16(rawData, 8);
                Move2 = BitConverter.ToUInt16(rawData, 0xA);
                Move3 = BitConverter.ToUInt16(rawData, 0xC);
                Move4 = BitConverter.ToUInt16(rawData, 0xE);
                Level = rawData[0x16];
                AttackBoost = rawData[0x17];
                DefenseBoost = rawData[0x18];
                SpAttackBoost = rawData[0x19];
                SpDefenseBoost = rawData[0x1A];
                SpeedBoost = rawData[0x1B];
            }

            public ushort Move1 { get; set; }
            public ushort Move2 { get; set; }
            public ushort Move3 { get; set; }
            public ushort Move4 { get; set; }
            public short HPBoost { get; set; }
            public byte AttackBoost { get; set; }
            public byte SpAttackBoost { get; set; }
            public byte DefenseBoost { get; set; }
            public byte SpDefenseBoost { get; set; }
            public byte SpeedBoost { get; set; }
            public byte Level { get; set; }

            public override byte[] GetBytes()
            {
                Array.Copy(BitConverter.GetBytes(PokemonID), 0, data, 0, 2);
                Array.Copy(BitConverter.GetBytes(HPBoost), 0, data, 2, 2);
                Array.Copy(BitConverter.GetBytes(Move1), 0, data, 8, 2);
                Array.Copy(BitConverter.GetBytes(Move2), 0, data, 0xA, 2);
                Array.Copy(BitConverter.GetBytes(Move3), 0, data, 0xC, 2);
                Array.Copy(BitConverter.GetBytes(Move4), 0, data, 0xE, 2);
                data[0x16] = Level;
                data[0x17] = AttackBoost;
                data[0x18] = DefenseBoost;
                data[0x19] = SpAttackBoost;
                data[0x1A] = SpDefenseBoost;
                data[0x1B] = SpeedBoost;
                return data;
            }

            public override string ToString() => PokemonID.ToString();
        }
    }
}
