using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Common.Structures;
using SkyEditor.RomEditor.Infrastructure;
using System.Text;

namespace SkyEditor.RomEditor.Domain.Gti.Structures
{
    public class ActorDataInfoGti
    {
        public class Entry
        {
            public int PokemonID { get; set; }
            public string ActorName { get; set; } = string.Empty;
        }

        public List<Entry> Entries { get; set; } = new List<Entry>();

        /// <summary>
        /// Gets the entry with the given name.
        /// </summary>
        /// <param name="name">Name of the entry to find.</param>
        public Entry? GetEntryByName(string name) => Entries.FirstOrDefault(e => e.ActorName == name);

        public static async Task<ActorDataInfoGti> OpenFile(string filename, IFileSystem provider)
        {
            var data = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return await OpenFile(data).ConfigureAwait(false);
        }

        public static Task<ActorDataInfoGti> OpenFile(byte[] data)
        {
            using var sir0 = new Sir0(data);
            var result = new ActorDataInfoGti();

            int numEntries = sir0.SubHeader.ReadInt32(0);
            int dataOffset = sir0.SubHeader.ReadInt32(4);

            for (int i = 0; i < numEntries; i++)
            {
                int entryPointerOffset = dataOffset + i * 4;
                int entryPointer = sir0.Data.ReadInt32(entryPointerOffset);
                int namePointer = sir0.Data.ReadInt32(entryPointer);

                var entry = new Entry
                {
                    ActorName = sir0.Data.ReadNullTerminatedString(namePointer, Encoding.ASCII),
                    PokemonID = sir0.Data.ReadInt32(entryPointer + 4)
                };
                result.Entries.Add(entry);
            }

            return Task.FromResult(result);
        }

        public byte[] ToByteArray()
        {
            var builder = new Sir0Builder(4);
            builder.SubHeaderOffset = builder.Length;
            builder.WriteInt32(builder.Length, Entries.Count);
            int dataOffset = builder.Length + 4;
            builder.WritePointer(builder.Length, dataOffset);

            int pointerTableStart = builder.Length;
            int entryTableStart = pointerTableStart + Entries.Count * 4;
            int stringTableStart = entryTableStart + Entries.Count * 8;

            builder.SetLength(stringTableStart);

            int currentStringOffset = stringTableStart;
            for (int i = 0; i < Entries.Count; i++)
            {
                var item = Entries[i];
                int entryPointer = entryTableStart + i * 8;
                builder.WritePointer(pointerTableStart + i * 4, entryPointer);
                builder.WritePointer(entryPointer, currentStringOffset);
                builder.WriteInt32(entryPointer + 4, item.PokemonID);

                var nameBytes = Encoding.ASCII.GetBytes(item.ActorName);
                builder.Write(currentStringOffset, nameBytes);
                builder.Write(currentStringOffset + nameBytes.Length, (byte)0);
                currentStringOffset += nameBytes.Length + 1;
            }

            return builder.ToByteArray();
        }

        public async Task Save(string filename, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(filename, ToByteArray()).ConfigureAwait(false);
        }
    }
}
