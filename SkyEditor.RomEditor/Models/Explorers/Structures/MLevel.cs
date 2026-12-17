using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.RomEditor.Models.Common.Structures;
using SkyEditor.RomEditor.Models.Explorers.Structures.Compression;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class MLevel
    {
        public const int LevelsPerPokemon = 100;
        public const int EntrySize = 12;
        public const int DecompressedEntrySize = LevelsPerPokemon * EntrySize;
        public const uint DefaultForcedFirstFileOffset = 0x1200;

        public class LevelEntry
        {
            public int ExperienceRequired { get; set; }
            public ushort HpGrowth { get; set; }
            public byte AttackGrowth { get; set; }
            public byte SpecialAttackGrowth { get; set; }
            public byte DefenseGrowth { get; set; }
            public byte SpecialDefenseGrowth { get; set; }
            public ushort Null { get; set; }

            public static LevelEntry FromBytes(ReadOnlySpan<byte> data)
            {
                return new LevelEntry
                {
                    ExperienceRequired = BinaryPrimitives.ReadInt32LittleEndian(data.Slice(0x00, 4)),
                    HpGrowth = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x04, 2)),
                    AttackGrowth = data[0x06],
                    SpecialAttackGrowth = data[0x07],
                    DefenseGrowth = data[0x08],
                    SpecialDefenseGrowth = data[0x09],
                    Null = BinaryPrimitives.ReadUInt16LittleEndian(data.Slice(0x0A, 2))
                };
            }

            public void WriteTo(Span<byte> destination)
            {
                BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(0x00, 4), ExperienceRequired);
                BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x04, 2), HpGrowth);
                destination[0x06] = AttackGrowth;
                destination[0x07] = SpecialAttackGrowth;
                destination[0x08] = DefenseGrowth;
                destination[0x09] = SpecialDefenseGrowth;
                BinaryPrimitives.WriteUInt16LittleEndian(destination.Slice(0x0A, 2), Null);
            }
        }

        public class PokemonStatGrowth
        {
            public List<LevelEntry> Levels { get; set; } = new List<LevelEntry>();
        }

        public List<PokemonStatGrowth> Entries { get; set; } = new List<PokemonStatGrowth>();
        public uint ForcedFirstFileOffset { get; set; } = DefaultForcedFirstFileOffset;

        public static MLevel FromBytes(byte[] rawData)
        {
            var pack = BinPack.FromBytes(rawData);
            var result = new MLevel
            {
                ForcedFirstFileOffset = pack.ForcedFirstFileOffset > 0 ? pack.ForcedFirstFileOffset : DefaultForcedFirstFileOffset
            };

            foreach (var subFile in pack.SubFiles)
            {
                using var sir0 = new Sir0(subFile);
                int compressedOffset = (int)sir0.SubHeaderOffset;
                int compressedLength = (int)(sir0.FooterOffset - sir0.SubHeaderOffset);
                var compressedSpan = subFile.AsSpan(compressedOffset, compressedLength);

                byte[] decompressed;
                if (At4px.IsOfType(compressedSpan))
                {
                    decompressed = At4px.Decompress(compressedSpan);
                }
                else if (Pkdpx.IsOfType(compressedSpan))
                {
                    decompressed = Pkdpx.Decompress(compressedSpan);
                }
                else
                {
                    throw new InvalidDataException("Unknown compression format inside m_level.bin SIR0 entry.");
                }

                var growth = new PokemonStatGrowth();
                int count = decompressed.Length / EntrySize;
                for (int i = 0; i < count; i++)
                {
                    growth.Levels.Add(LevelEntry.FromBytes(decompressed.AsSpan(i * EntrySize, EntrySize)));
                }
                result.Entries.Add(growth);
            }

            return result;
        }

        public static async Task<MLevel> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData);
        }

        public byte[] ToByteArray()
        {
            var pack = new BinPack
            {
                ForcedFirstFileOffset = ForcedFirstFileOffset
            };

            foreach (var entry in Entries)
            {
                var decompressed = new byte[entry.Levels.Count * EntrySize];
                for (int i = 0; i < entry.Levels.Count; i++)
                {
                    entry.Levels[i].WriteTo(decompressed.AsSpan(i * EntrySize, EntrySize));
                }

                var compressed = Pkdpx.Compress(decompressed);
                var sir0 = new Sir0Builder(4) { PaddingByte = 0xAA };
                sir0.SubHeaderOffset = sir0.Length;
                sir0.Write(sir0.Length, compressed);
                pack.SubFiles.Add(sir0.ToByteArray());
            }

            return pack.ToByteArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
