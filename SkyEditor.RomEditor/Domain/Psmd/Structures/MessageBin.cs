using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Common.Structures;
using System.Collections.ObjectModel;
using System.Text;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    /// <summary>
    /// Models a .bin file in the message directory of PMD: GTI and PSMD.
    /// </summary>
    /// <remarks>Credit to psy_commando for researching the format.</remarks>
    public class MessageBin
    {
        public ObservableCollection<MessageBinStringEntry> Strings { get; set; } = new ObservableCollection<MessageBinStringEntry>();

        protected virtual bool SkipMessageBinSave => false;

        public static async Task<MessageBin> OpenFile(string filename, IFileSystem provider, bool onlyIDs = false)
        {
            using var file = new BinaryFile(filename, provider);
            return await OpenFile(file, onlyIDs).ConfigureAwait(false);
        }

        public static async Task<MessageBin> OpenFile(IReadOnlyBinaryDataAccessor file, bool onlyIDs = false)
        {
            var result = new MessageBin();
            using var sir0 = new Sir0(file);
            await result.ProcessDataAsync(sir0, onlyIDs).ConfigureAwait(false);
            return result;
        }

        public static async Task<bool> IsOfType(IReadOnlyBinaryDataAccessor file)
        {
            if (file.Length < 16 || await file.ReadInt32Async(0).ConfigureAwait(false) != 0x30524953) // "SIR0"
            {
                return false;
            }

            try
            {
                await OpenFile(file).ConfigureAwait(false);
                return true;
            }
            catch
            {
                return false;
            }
        }

        protected static void SetOriginalIndexes(IEnumerable<MessageBinStringEntry> strings)
        {
            int index = 0;
            foreach (var item in strings.OrderBy(x => x.Pointer))
            {
                item.OriginalIndex = index++;
            }
        }

        protected virtual async Task ProcessDataAsync(Sir0 sir0, bool onlyIDs)
        {
            int stringCount = await sir0.SubHeader.ReadInt32Async(0).ConfigureAwait(false);
            int stringInfoPointer = await sir0.SubHeader.ReadInt32Async(4).ConfigureAwait(false);

            for (int i = 0; i < stringCount; i++)
            {
                int entryOffset = stringInfoPointer + i * 12;
                int stringPointer = await sir0.Data.ReadInt32Async(entryOffset + 0x0).ConfigureAwait(false);
                uint stringHash = await sir0.Data.ReadUInt32Async(entryOffset + 0x4).ConfigureAwait(false);
                uint unk = await sir0.Data.ReadUInt32Async(entryOffset + 0x8).ConfigureAwait(false);

                string text = onlyIDs
                    ? string.Empty
                    : (await ReadFormattedUnicodeStringAsync(sir0.Data, stringPointer).ConfigureAwait(false)).Trim();

                Strings.Add(new MessageBinStringEntry
                {
                    Hash = stringHash,
                    Entry = text,
                    Unknown = unk,
                    Pointer = stringPointer
                });
            }

            SetOriginalIndexes(Strings);
        }

        protected static async Task<string> ReadFormattedUnicodeStringAsync(IReadOnlyBinaryDataAccessor data, int stringPointer)
        {
            var sb = new StringBuilder();
            int j = 0;
            while (true)
            {
                byte[] cRaw = await data.ReadArrayAsync(stringPointer + j * 2, 2).ConfigureAwait(false);
                if (cRaw[1] >= 128)
                {
                    sb.Append('\\');
                    sb.Append(cRaw[1].ToString("X2"));
                    sb.Append(cRaw[0].ToString("X2"));
                    j++;
                }
                else if (cRaw[0] == 0 && cRaw[1] == 0)
                {
                    break;
                }
                else
                {
                    sb.Append(Encoding.Unicode.GetString(cRaw, 0, cRaw.Length));
                    j++;
                }
            }
            return sb.ToString();
        }

        public virtual byte[] ToByteArray()
        {
            var builder = new Sir0Builder(4);
            var ordered = Strings.OrderBy(s => s.Hash).ToList();
            var stringOffsets = new List<int>(ordered.Count);

            foreach (var item in ordered)
            {
                stringOffsets.Add(builder.Length);
                builder.Write(builder.Length, item.GetStringBytes());
            }

            int infoOffset = builder.Length;
            for (int i = 0; i < ordered.Count; i++)
            {
                var item = ordered[i];
                builder.WritePointer(builder.Length, stringOffsets[i]);
                builder.WriteInt32(builder.Length, unchecked((int)item.Hash));
                builder.WriteInt32(builder.Length, unchecked((int)item.Unknown));
            }

            builder.SubHeaderOffset = builder.Length;
            builder.WriteInt32(builder.Length, Strings.Count);
            builder.WritePointer(builder.Length, infoOffset);

            return builder.ToByteArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
