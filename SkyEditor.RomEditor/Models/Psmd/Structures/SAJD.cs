using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Common.Structures;
using System.Text;

namespace SkyEditor.RomEditor.Models.Psmd.Structures
{
    public class SAJD
    {
        public class Entry
        {
            /// <summary>
            /// The symbol of a resource, used in scripts. This is usually all-caps.
            /// </summary>
            public string? Symbol { get; set; }

            /// <summary>
            /// The name of the file associated with the symbol.
            /// This should not end with ".img", because it will be appended elsewhere.
            /// This is usually all lowercase.
            /// </summary>
            public string? FileName { get; set; }

            public string? String3 { get; set; }
            public string? String4 { get; set; }

            public override string ToString() => $"{Symbol} | {FileName} | {String3} | {String4}";
        }

        public List<Entry> Entries { get; set; } = new List<Entry>();

        public static async Task<SAJD> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<SAJD> OpenFile(IBinaryDataAccessor f)
        {
            var result = new SAJD();
            int subHeaderPointer = await f.ReadInt32Async(4).ConfigureAwait(false);
            int dataOffset = await f.ReadInt32Async(subHeaderPointer + 4).ConfigureAwait(false);
            int numEntries = await f.ReadInt32Async(subHeaderPointer + 8).ConfigureAwait(false);

            for (int count = 0; count < numEntries; count++)
            {
                int entryOffset = dataOffset + count * 16;
                result.Entries.Add(new Entry
                {
                    Symbol = await ReadNullableUnicodeStringAsync(f, await f.ReadInt32Async(entryOffset + 0).ConfigureAwait(false)).ConfigureAwait(false),
                    FileName = await ReadNullableUnicodeStringAsync(f, await f.ReadInt32Async(entryOffset + 4).ConfigureAwait(false)).ConfigureAwait(false),
                    String3 = await ReadNullableUnicodeStringAsync(f, await f.ReadInt32Async(entryOffset + 8).ConfigureAwait(false)).ConfigureAwait(false),
                    String4 = await ReadNullableUnicodeStringAsync(f, await f.ReadInt32Async(entryOffset + 12).ConfigureAwait(false)).ConfigureAwait(false)
                });
            }

            return result;
        }

        private static async Task<string?> ReadNullableUnicodeStringAsync(IBinaryDataAccessor f, int offset)
        {
            return offset > 0
                ? await f.ReadNullTerminatedUnicodeStringAsync(offset).ConfigureAwait(false)
                : null;
        }

        public static async Task<bool> IsOfType(IBinaryDataAccessor file)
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

            return await file.ReadInt32Async(subHeader).ConfigureAwait(false) == 0x444A4153;
        }

        public byte[] ToByteArray()
        {
            var builder = new Sir0Builder(4);
            var entryPointers = new List<(int ptr0, int ptr1, int ptr2, int ptr3)>(Entries.Count);

            int WriteStringOrZero(string? value)
            {
                if (value == null)
                {
                    return 0;
                }
                int ptr = builder.Length;
                builder.Write(builder.Length, Encoding.Unicode.GetBytes(value));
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
                entryPointers.Add((
                    WriteStringOrZero(item.Symbol),
                    WriteStringOrZero(item.FileName),
                    WriteStringOrZero(item.String3),
                    WriteStringOrZero(item.String4)));
            }

            int dataOffset = builder.Length;
            foreach (var p in entryPointers)
            {
                WriteOptionalPointer(builder, p.ptr0);
                WriteOptionalPointer(builder, p.ptr1);
                WriteOptionalPointer(builder, p.ptr2);
                WriteOptionalPointer(builder, p.ptr3);
            }

            builder.SubHeaderOffset = builder.Length;
            builder.Write(builder.Length, new byte[] { 0x53, 0x41, 0x4A, 0x44 }); // "SAJD"
            builder.WritePointer(builder.Length, dataOffset);
            builder.WriteInt32(builder.Length, Entries.Count);

            return builder.ToByteArray();
        }

        private static void WriteOptionalPointer(Sir0Builder builder, int offset)
        {
            if (offset > 0)
            {
                builder.WritePointer(builder.Length, offset);
            }
            else
            {
                builder.WriteInt32(builder.Length, 0);
            }
        }

        public async Task Save(string filename, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(filename, ToByteArray()).ConfigureAwait(false);
        }
    }
}
