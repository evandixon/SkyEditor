using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Models.Psmd.Structures
{
    public class DatabaseBin
    {
        public List<string> Strings { get; set; } = new List<string>();

        public static async Task<DatabaseBin> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<DatabaseBin> OpenFile(IBinaryDataAccessor f)
        {
            var result = new DatabaseBin();
            int subHeaderPointer = await f.ReadInt32Async(4).ConfigureAwait(false);
            int stringPointerOffset = await f.ReadInt32Async(subHeaderPointer + 4).ConfigureAwait(false);
            int numEntries = (await f.ReadInt32Async(subHeaderPointer + 8).ConfigureAwait(false)) * 4;

            for (int count = 0; count < numEntries; count++)
            {
                int entryPointer = await f.ReadInt32Async(stringPointerOffset + count * 4).ConfigureAwait(false);
                if (entryPointer > 0)
                {
                    result.Strings.Add(await f.ReadNullTerminatedUnicodeStringAsync(entryPointer).ConfigureAwait(false));
                }
                else
                {
                    result.Strings.Add(string.Empty);
                }
            }

            return result;
        }
    }
}
