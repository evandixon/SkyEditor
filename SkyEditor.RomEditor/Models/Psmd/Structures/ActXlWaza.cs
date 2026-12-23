using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Models.Psmd.Structures
{
    /// <remarks>Credit to Andibad for research.</remarks>
    public class ActXlWaza
    {
        public class ActXlWazaEntry
        {
            public ushort MoveActionIndex { get; set; }
            public ushort MoveActionIndexTarget { get; set; }

            public ActXlWazaEntry(byte[] rawData)
            {
                MoveActionIndex = BitConverter.ToUInt16(rawData, 0);
                MoveActionIndexTarget = BitConverter.ToUInt16(rawData, 2);
            }
        }

        public List<ActXlWazaEntry> Entries { get; set; } = new List<ActXlWazaEntry>();

        public static async Task<ActXlWaza> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<ActXlWaza> OpenFile(IBinaryDataAccessor f)
        {
            const int entryLength = 8;
            var result = new ActXlWaza();
            long count = f.Length / entryLength;
            for (long i = 0; i < count; i++)
            {
                result.Entries.Add(new ActXlWazaEntry(await f.ReadArrayAsync(i * entryLength, entryLength).ConfigureAwait(false)));
            }
            return result;
        }
    }
}
