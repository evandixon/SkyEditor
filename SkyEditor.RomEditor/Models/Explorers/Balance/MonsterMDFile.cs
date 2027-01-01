using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Balance
{
    public class MonsterMDFile
    {
        public static ReadOnlySpan<byte> MagicBytes => "MD\0\0"u8;

        public static MonsterMDFile FromBytes(byte[] rawData)
        {
            var result = new MonsterMDFile();
            result.ProcessData(rawData);
            return result;
        }

        public static async Task<MonsterMDFile> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData);
        }

        public List<MonsterMDEntry> Entries { get; set; } = new List<MonsterMDEntry>();

        protected void ProcessData(byte[] rawData)
        {
            if (rawData == null)
            {
                throw new ArgumentNullException(nameof(rawData));
            }
            if (rawData.Length < 8 || !rawData.AsSpan(0, 4).SequenceEqual(MagicBytes))
            {
                throw new InvalidDataException("Invalid MonsterMD magic header.");
            }

            uint numberOfEntries = BinaryPrimitives.ReadUInt32LittleEndian(rawData.AsSpan(4, 4));
            Entries = new List<MonsterMDEntry>((int)numberOfEntries);
            for (int count = 0; count < numberOfEntries; count++)
            {
                Entries.Add(MonsterMDEntry.FromBytes(rawData.AsSpan(8 + count * MonsterMDEntry.EntrySize, MonsterMDEntry.EntrySize)));
            }
        }

        public byte[] ToByteArray()
        {
            var output = new byte[8 + Entries.Count * MonsterMDEntry.EntrySize];
            var span = output.AsSpan();
            MagicBytes.CopyTo(span.Slice(0, 4));
            BinaryPrimitives.WriteUInt32LittleEndian(span.Slice(4, 4), (uint)Entries.Count);

            for (int i = 0; i < Entries.Count; i++)
            {
                Entries[i].WriteTo(span.Slice(8 + i * MonsterMDEntry.EntrySize, MonsterMDEntry.EntrySize));
            }

            return output;
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
