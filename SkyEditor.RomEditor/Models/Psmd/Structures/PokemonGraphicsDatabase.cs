using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Common.Structures;
using SkyEditor.RomEditor.Models.Rtdx.Constants;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Psmd.Structures
{
    public class PokemonGraphicsDatabase
    {
        const int entrySize = 0x54;

        public PokemonGraphicsDatabase(byte[] data)
        {
            var sir0 = new Sir0(data);
            var indexOffset = BitConverter.ToInt32(data, (int)sir0.SubHeaderOffset + 4);
            var entryCount = BitConverter.ToInt32(data, (int)sir0.SubHeaderOffset + 8);
            var entries = new List<PokemonGraphicsDatabaseEntry>();
            for (int i = 0; i < entryCount; i++)
            {
                entries.Add(new PokemonGraphicsDatabaseEntry(sir0.Data.Slice(indexOffset + (i * entrySize), entrySize), sir0.Data));
            }
            this.Entries = entries;
        }

        public PokemonGraphicsDatabase()
        {
            Entries = new List<PokemonGraphicsDatabaseEntry>();
        }

        public List<PokemonGraphicsDatabaseEntry> Entries { get; }

        public static async Task<PokemonGraphicsDatabase> OpenFile(string filename, IFileSystem provider)
        {
            var data = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return new PokemonGraphicsDatabase(data);
        }

        public static async Task<bool> IsOfType(IReadOnlyBinaryDataAccessor file)
        {
            if (file.Length <= 8)
            {
                return false;
            }
            int subHeader = await file.ReadInt32Async(4).ConfigureAwait(false);
            if (file.Length <= subHeader + 4)
            {
                return false;
            }
            return await file.ReadInt32Async(subHeader).ConfigureAwait(false) == 0x42444750; // "PGDB"
        }

        public byte[] ToByteArray()
        {
            var builder = new Sir0Builder(4);
            var entryOffsets = new List<(int p1, int p2, int p3, byte[] data)>(Entries.Count);

            int WriteUnicodeString(string? value)
            {
                int ptr = builder.Length;
                byte[] bytes = Encoding.Unicode.GetBytes(value ?? string.Empty);
                builder.Write(builder.Length, bytes);
                builder.Write(builder.Length, new byte[2]);
                int pad = (4 - (builder.Length % 4)) % 4;
                if (pad > 0)
                {
                    builder.WritePadding(builder.Length, pad);
                }
                return ptr;
            }

            foreach (var item in Entries)
            {
                entryOffsets.Add((
                    WriteUnicodeString(item.BgrsFilename),
                    WriteUnicodeString(item.SecondaryBgrsFilename),
                    WriteUnicodeString(item.PortraitName),
                    item.GetUnknownData()));
            }

            int dataOffset = builder.Length;
            foreach (var entry in entryOffsets)
            {
                builder.WritePointer(builder.Length, entry.p1);
                builder.WritePointer(builder.Length, entry.p2);
                builder.WritePointer(builder.Length, entry.p3);
                builder.Write(builder.Length, entry.data);
            }

            builder.SubHeaderOffset = builder.Length;
            builder.Write(builder.Length, new byte[] { 0x50, 0x47, 0x44, 0x42 }); // "PGDB"
            builder.WritePointer(builder.Length, dataOffset);
            builder.WriteInt32(builder.Length, Entries.Count);

            return builder.ToByteArray();
        }

        public async Task Save(string filename, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(filename, ToByteArray()).ConfigureAwait(false);
        }

        [DebuggerDisplay("PokemonGraphicsDatabaseEntry: {PrimaryBgrsFilename}|{SecondaryBgrsFilename}|{ActorName}")]
        public class PokemonGraphicsDatabaseEntry
        {
            public PokemonGraphicsDatabaseEntry(IReadOnlyBinaryDataAccessor entryAccessor, IReadOnlyBinaryDataAccessor rawDataAccessor)
            {
                BgrsFilenamePointer = entryAccessor.ReadInt32(0);
                SecondaryBgrsFilenamePointer = entryAccessor.ReadInt32(4);
                PortraitNamePointer = entryAccessor.ReadInt32(8);

                BgrsFilename = rawDataAccessor.ReadNullTerminatedUnicodeString(BgrsFilenamePointer);
                SecondaryBgrsFilename = rawDataAccessor.ReadNullTerminatedUnicodeString(SecondaryBgrsFilenamePointer);
                PortraitName = rawDataAccessor.ReadNullTerminatedUnicodeString(PortraitNamePointer);

                UnknownData = entryAccessor.ReadArray(0xC, entrySize - 0xC);
            }

            public int BgrsFilenamePointer { get; set; }
            public int SecondaryBgrsFilenamePointer { get; set; }
            public int PortraitNamePointer { get; set; }

            public string BgrsFilename { get; set; }
            public string SecondaryBgrsFilename { get; set; }
            public string PortraitName { get; set; }

            private byte[] UnknownData { get; set; }

            internal byte[] GetUnknownData() => UnknownData;
        }
    }
}
