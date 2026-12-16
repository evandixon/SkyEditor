using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using System.Text;

namespace SkyEditor.RomEditor.Models.Psmd.Structures
{
    /// <summary>
    /// Models the pokemon_actor_data_info.bin file in PSMD ROMs.
    /// </summary>
    public class ActorDataInfo
    {
        public class ActorDataInfoEntry
        {
            private readonly byte[] data;

            public ActorDataInfoEntry()
            {
                data = new byte[0x58];
            }

            public ActorDataInfoEntry(byte[] rawData)
            {
                data = rawData;
                Name = Encoding.ASCII.GetString(rawData, 0, 0x10).Trim('\0');
                PokemonID = BitConverter.ToInt16(rawData, 0x28);
            }

            public string Name { get; set; } = string.Empty;
            public short PokemonID { get; set; }

            public byte[] GetBytes()
            {
                Array.Copy(BitConverter.GetBytes(PokemonID), 0, data, 0x28, 2);
                return data;
            }

            public override string ToString() => $"{PokemonID}: {Name}";
        }

        public List<ActorDataInfoEntry> Entries { get; set; } = new List<ActorDataInfoEntry>();
        private byte[] Footer { get; set; } = Array.Empty<byte>();

        /// <summary>
        /// Gets the entry with the given name.
        /// </summary>
        public ActorDataInfoEntry? GetEntryByName(string name) => Entries.FirstOrDefault(e => e.Name == name);

        public static async Task<ActorDataInfo> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<ActorDataInfo> OpenFile(IBinaryDataAccessor f)
        {
            var result = new ActorDataInfo();
            long numEntries = f.Length / 0x58;
            for (long count = 0; count < numEntries; count++)
            {
                result.Entries.Add(new ActorDataInfoEntry(await f.ReadArrayAsync(0x58 * count, 0x58).ConfigureAwait(false)));
            }
            if (f.Length >= 0x40)
            {
                result.Footer = await f.ReadArrayAsync(f.Length - 0x40, 0x40).ConfigureAwait(false);
            }
            return result;
        }

        public byte[] ToByteArray()
        {
            var dataBuffer = new List<byte>(0x58 * Entries.Count + Footer.Length);
            foreach (var item in Entries)
            {
                dataBuffer.AddRange(item.GetBytes());
            }
            dataBuffer.AddRange(Footer);
            return dataBuffer.ToArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
