using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    public class JukeboxBin
    {
        public class JukeboxEntry
        {
            public string Filename { get; set; } = string.Empty;
            public string Unk2 { get; set; } = string.Empty;
            public string Unk3 { get; set; } = string.Empty;
            public string UnlockCriteria { get; set; } = string.Empty;
            public int Unk5 { get; set; }
            public int Unk6 { get; set; }
            public int Unk7 { get; set; }
            public int Unk8 { get; set; }
            public int Unk9 { get; set; }
        }

        public List<JukeboxEntry> Entries { get; set; } = new List<JukeboxEntry>();

        public static async Task<JukeboxBin> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<JukeboxBin> OpenFile(IBinaryDataAccessor f)
        {
            var result = new JukeboxBin();
            int subHeaderPointer = await f.ReadInt32Async(4).ConfigureAwait(false);
            int jukeboxPointerOffset = await f.ReadInt32Async(subHeaderPointer + 0).ConfigureAwait(false);
            int numEntries = await f.ReadInt32Async(subHeaderPointer + 4).ConfigureAwait(false);

            for (int count = 0; count < numEntries; count++)
            {
                int entryBase = jukeboxPointerOffset + count * 36;
                int filenamePointer = await f.ReadInt32Async(entryBase + 0).ConfigureAwait(false);
                int u2 = await f.ReadInt32Async(entryBase + 4).ConfigureAwait(false);
                int u3 = await f.ReadInt32Async(entryBase + 8).ConfigureAwait(false);
                int unlockPointer = await f.ReadInt32Async(entryBase + 12).ConfigureAwait(false);

                result.Entries.Add(new JukeboxEntry
                {
                    Filename = await f.ReadNullTerminatedUnicodeStringAsync(filenamePointer).ConfigureAwait(false),
                    Unk2 = await f.ReadNullTerminatedUnicodeStringAsync(u2).ConfigureAwait(false),
                    Unk3 = await f.ReadNullTerminatedUnicodeStringAsync(u3).ConfigureAwait(false),
                    UnlockCriteria = await f.ReadNullTerminatedUnicodeStringAsync(unlockPointer).ConfigureAwait(false),
                    Unk5 = await f.ReadInt32Async(entryBase + 16).ConfigureAwait(false),
                    Unk6 = await f.ReadInt32Async(entryBase + 20).ConfigureAwait(false),
                    Unk7 = await f.ReadInt32Async(entryBase + 24).ConfigureAwait(false),
                    Unk8 = await f.ReadInt32Async(entryBase + 28).ConfigureAwait(false),
                    Unk9 = await f.ReadInt32Async(entryBase + 32).ConfigureAwait(false)
                });
            }

            return result;
        }
    }
}
