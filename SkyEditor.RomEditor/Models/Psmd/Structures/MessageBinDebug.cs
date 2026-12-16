using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Common.Structures;

namespace SkyEditor.RomEditor.Models.Psmd.Structures
{
    public class MessageBinDebug : MessageBin
    {
        protected override bool SkipMessageBinSave => true;

        public static async Task<MessageBinDebug> OpenFile(string filename, IFileSystem provider)
        {
            using var file = new BinaryFile(filename, provider);
            return await OpenFile(file).ConfigureAwait(false);
        }

        public static async Task<MessageBinDebug> OpenFile(IReadOnlyBinaryDataAccessor file)
        {
            var result = new MessageBinDebug();
            using var sir0 = new Sir0(file);
            await result.ProcessDataAsync(sir0, onlyIDs: false).ConfigureAwait(false);
            return result;
        }

        public static new async Task<bool> IsOfType(IReadOnlyBinaryDataAccessor file)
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

        protected override async Task ProcessDataAsync(Sir0 sir0, bool onlyIDs)
        {
            int stringCount = await sir0.SubHeader.ReadInt32Async(0).ConfigureAwait(false);
            int stringInfoPointer = await sir0.SubHeader.ReadInt32Async(4).ConfigureAwait(false);

            for (int i = 0; i < stringCount; i++)
            {
                int entryOffset = stringInfoPointer + i * 8;
                int stringPointer = await sir0.Data.ReadInt32Async(entryOffset + 0x0).ConfigureAwait(false);
                uint stringHash = await sir0.Data.ReadUInt32Async(entryOffset + 0x4).ConfigureAwait(false);

                string text = onlyIDs
                    ? string.Empty
                    : (await ReadFormattedUnicodeStringAsync(sir0.Data, stringPointer).ConfigureAwait(false)).Trim();

                Strings.Add(new MessageBinStringEntry
                {
                    Hash = stringHash,
                    Entry = text,
                    Pointer = stringPointer
                });
            }

            SetOriginalIndexes(Strings);
        }

        public override byte[] ToByteArray()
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
            }

            builder.SubHeaderOffset = builder.Length;
            builder.WriteInt32(builder.Length, Strings.Count);
            builder.WritePointer(builder.Length, infoOffset);

            return builder.ToByteArray();
        }
    }
}
