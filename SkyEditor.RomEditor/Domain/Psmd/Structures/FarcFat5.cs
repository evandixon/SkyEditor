using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Common.Structures;
using SkyEditor.RomEditor.Infrastructure;
using System.Text;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    public class FarcFat5
    {
        public class Entry
        {
            public int Index { get; set; }
            public int DataOffset { get; set; }
            public int DataLength { get; set; }

            private string? _filename;

            /// <summary>
            /// Gets or sets the filename, updating the filename hash on set.
            /// </summary>
            public string? Filename
            {
                get => _filename;
                set
                {
                    _filename = value;
                    if (value != null)
                    {
                        FilenameHash = Crc32Hasher.Crc32Hash(value);
                    }
                }
            }

            public uint FilenameHash { get; set; }

            /// <summary>
            /// Whether or not the <see cref="Filename"/> is a proper filename. Otherwise, it's a representation of <see cref="FilenameHash"/>.
            /// </summary>
            public bool IsFilenameSet { get; set; }

            public override string? ToString() => Filename ?? base.ToString();
        }

        public List<Entry> Entries { get; set; } = new List<Entry>();
        public int Sir0Fat5Type { get; set; }
        public bool UsesFilenames => Sir0Fat5Type == 0;
        protected virtual int EntryLength => 12;

        public static async Task<FarcFat5> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return await OpenFile(rawData).ConfigureAwait(false);
        }

        public static async Task<FarcFat5> OpenFile(byte[] rawData)
        {
            var result = new FarcFat5();
            using var sir0 = new Sir0(rawData);
            await result.ProcessSir0Async(sir0).ConfigureAwait(false);
            return result;
        }

        protected Task ProcessSir0Async(Sir0 sir0)
        {
            int dataOffset = sir0.SubHeader.ReadInt32(0);
            int fileCount = sir0.SubHeader.ReadInt32(4);
            Sir0Fat5Type = sir0.SubHeader.ReadInt32(8);

            Entries = new List<Entry>(fileCount);
            for (int count = 0; count < fileCount; count++)
            {
                uint filenameOffset = sir0.Data.ReadUInt32(dataOffset + count * EntryLength + 0);
                int entryDataOffset = sir0.Data.ReadInt32(dataOffset + count * EntryLength + 4);
                int entryDataLength = sir0.Data.ReadInt32(dataOffset + count * EntryLength + 8);

                var info = new Entry
                {
                    Index = count,
                    DataOffset = entryDataOffset,
                    DataLength = entryDataLength
                };

                if (Sir0Fat5Type == 0)
                {
                    info.Filename = sir0.Data.ReadNullTerminatedUnicodeString(filenameOffset);
                    info.IsFilenameSet = true;
                }
                else if (Sir0Fat5Type == 1)
                {
                    info.Filename = filenameOffset.ToString("X8");
                    info.FilenameHash = filenameOffset;
                    info.IsFilenameSet = false;
                }
                else
                {
                    throw new NotSupportedException("FAT type not supported: " + Sir0Fat5Type);
                }

                Entries.Add(info);
            }

            return Task.CompletedTask;
        }

        public byte[] GetRawData()
        {
            var builder = new Sir0Builder(4);
            switch (Sir0Fat5Type)
            {
                case 0:
                    {
                        var sortedEntries = Entries.OrderBy(x => x.Filename, StringComparer.Ordinal).ToList();
                        var stringOffsets = new List<int>(sortedEntries.Count);

                        foreach (var item in sortedEntries)
                        {
                            stringOffsets.Add(builder.Length);
                            byte[] nameBytes = Encoding.Unicode.GetBytes(item.Filename ?? string.Empty);
                            builder.Write(builder.Length, nameBytes);
                            builder.Write(builder.Length, new byte[2]); // Null terminator

                            int align4 = (4 - (builder.Length % 4)) % 4;
                            if (align4 > 0)
                            {
                                builder.WritePadding(builder.Length, align4);
                            }
                        }

                        int align16 = (0x10 - (builder.Length % 0x10)) % 0x10;
                        if (align16 > 0)
                        {
                            builder.WritePadding(builder.Length, align16);
                        }

                        int dataOffset = builder.Length;
                        for (int i = 0; i < sortedEntries.Count; i++)
                        {
                            var item = sortedEntries[i];
                            builder.WritePointer(builder.Length, stringOffsets[i]);
                            builder.WriteInt32(builder.Length, item.DataOffset);
                            builder.WriteInt32(builder.Length, item.DataLength);
                            builder.WriteInt32(builder.Length, 0);
                        }

                        builder.SubHeaderOffset = builder.Length;
                        builder.WritePointer(builder.Length, dataOffset);
                        builder.WriteInt32(builder.Length, Entries.Count);
                        builder.WriteInt32(builder.Length, Sir0Fat5Type);
                        return builder.ToByteArray();
                    }
                case 1:
                    {
                        int dataOffset = builder.Length;
                        foreach (var item in Entries.OrderBy(x => x.FilenameHash))
                        {
                            builder.WriteInt32(builder.Length, unchecked((int)item.FilenameHash));
                            builder.WriteInt32(builder.Length, item.DataOffset);
                            builder.WriteInt32(builder.Length, item.DataLength);
                        }

                        builder.SubHeaderOffset = builder.Length;
                        builder.WritePointer(builder.Length, dataOffset);
                        builder.WriteInt32(builder.Length, Entries.Count);
                        builder.WriteInt32(builder.Length, Sir0Fat5Type);
                        return builder.ToByteArray();
                    }
                default:
                    throw new NotSupportedException("FAT type not supported: " + Sir0Fat5Type);
            }
        }

        public async Task Save(string filename, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(filename, GetRawData()).ConfigureAwait(false);
        }
    }

    public class FarcFat4 : FarcFat5
    {
        protected override int EntryLength => 16;
    }
}
