using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    public class WazaDataInfo
    {
        public class WazaDataInfoEntry
        {
            /// <summary>
            /// The move index in act_data_info.bin
            /// </summary>
            public ushort ActDataInfoIndex { get; set; }

            public WazaDataInfoEntry(byte[] rawData)
            {
                ActDataInfoIndex = BitConverter.ToUInt16(rawData, 0xC);
            }
        }

        public List<WazaDataInfoEntry> Entries { get; set; } = new List<WazaDataInfoEntry>();

        public static async Task<WazaDataInfo> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<WazaDataInfo> OpenFile(IBinaryDataAccessor f)
        {
            const int entryLength = 18;
            var result = new WazaDataInfo();
            long count = f.Length / entryLength;
            for (long i = 0; i < count; i++)
            {
                result.Entries.Add(new WazaDataInfoEntry(await f.ReadArrayAsync(i * entryLength, entryLength).ConfigureAwait(false)));
            }
            return result;
        }
    }
}
