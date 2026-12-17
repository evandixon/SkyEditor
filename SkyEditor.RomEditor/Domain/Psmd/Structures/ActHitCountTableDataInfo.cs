using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    /// <remarks>Credit to Andibad for research.</remarks>
    public class ActHitCountTableDataInfo
    {
        public class ActHitCountTableDataInfoEntry
        {
            /// <summary>
            /// Whether or not the move will be repeated until the first miss.
            /// </summary>
            public bool RepeatUntilMiss { get; set; }
            public byte HitCountMinimum { get; set; }
            public byte HitCountMaximum { get; set; }
            public ushort HitChance2 { get; set; }
            public ushort HitChance3 { get; set; }
            public ushort HitChance4 { get; set; }
            public ushort HitChance5 { get; set; }

            public ActHitCountTableDataInfoEntry(byte[] rawData)
            {
                RepeatUntilMiss = rawData[0] == 1;
                HitCountMinimum = rawData[1];
                HitCountMaximum = rawData[2];
                HitChance2 = BitConverter.ToUInt16(rawData, 4);
                HitChance3 = BitConverter.ToUInt16(rawData, 6);
                HitChance4 = BitConverter.ToUInt16(rawData, 8);
                HitChance5 = BitConverter.ToUInt16(rawData, 10);
            }
        }

        public List<ActHitCountTableDataInfoEntry> Entries { get; set; } = new List<ActHitCountTableDataInfoEntry>();

        public static async Task<ActHitCountTableDataInfo> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<ActHitCountTableDataInfo> OpenFile(IBinaryDataAccessor f)
        {
            const int entryLength = 16;
            var result = new ActHitCountTableDataInfo();
            long count = f.Length / entryLength;
            for (long i = 0; i < count; i++)
            {
                result.Entries.Add(new ActHitCountTableDataInfoEntry(await f.ReadArrayAsync(i * entryLength, entryLength).ConfigureAwait(false)));
            }
            return result;
        }
    }
}
