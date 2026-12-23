using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Common.Structures;

namespace SkyEditor.RomEditor.Models.Psmd.Structures
{
    public class FlowData
    {
        public List<string> Strings { get; set; } = new List<string>();
        public List<ulong> Data1 { get; set; } = new List<ulong>();
        public List<ulong> Data2 { get; set; } = new List<ulong>();

        public static async Task<FlowData> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<FlowData> OpenFile(IReadOnlyBinaryDataAccessor f)
        {
            using var sir0 = new Sir0(f);
            var result = new FlowData();

            uint numEntries1 = await sir0.Data.ReadUInt32Async(0x18).ConfigureAwait(false);
            uint entryPtr1 = await sir0.Data.ReadUInt32Async(0x1C).ConfigureAwait(false);
            uint numEntries2 = await sir0.Data.ReadUInt32Async(0x20).ConfigureAwait(false);
            uint entryPtr2 = await sir0.Data.ReadUInt32Async(0x24).ConfigureAwait(false);

            await ReadDataTableAsync(sir0.Data, numEntries1, entryPtr1, result.Data1).ConfigureAwait(false);
            await ReadDataTableAsync(sir0.Data, numEntries2, entryPtr2, result.Data2).ConfigureAwait(false);

            return result;
        }

        private static async Task ReadDataTableAsync(IReadOnlyBinaryDataAccessor source, uint numEntries, uint entryPtr, List<ulong> target)
        {
            for (uint count = 0; count < numEntries; count++)
            {
                uint len = await source.ReadUInt32Async(entryPtr + count * 8).ConfigureAwait(false);
                uint ptr = await source.ReadUInt32Async(entryPtr + count * 8 + 4).ConfigureAwait(false);
                byte[] buffer = new byte[8];
                byte[] raw = await source.ReadArrayAsync(ptr, (int)len).ConfigureAwait(false);
                Array.Copy(raw, buffer, Math.Min(raw.Length, 8));
                target.Add(BitConverter.ToUInt64(buffer, 0));
            }
        }
    }
}
