using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    /// <summary>
    /// Represents MESSAGE/tbl_talk.tlk.
    /// </summary>
    public class TblTalk
    {
        public const int TalkTypeCount = 6;
        public const int SpecialPersonalitiesCount = 36;

        public enum TalkType
        {
            Healthy = 0,
            HalfLife = 1,
            Pinch = 2,
            LevelUp = 3,
            Wait = 4,
            GroundWait = 5
        }

        public class PersonalityGroup
        {
            public List<ushort>[] DialogueIdsByType { get; } = CreateEmptyTypes();

            public List<ushort> this[TalkType talkType]
            {
                get => DialogueIdsByType[(int)talkType];
                set => DialogueIdsByType[(int)talkType] = value;
            }

            private static List<ushort>[] CreateEmptyTypes()
            {
                var arr = new List<ushort>[TalkTypeCount];
                for (int i = 0; i < TalkTypeCount; i++)
                {
                    arr[i] = new List<ushort>();
                }
                return arr;
            }
        }

        public List<PersonalityGroup> Groups { get; set; } = new List<PersonalityGroup>();
        public List<byte> MonsterPersonalities { get; set; } = new List<byte>();
        public byte[] SpecialPersonalities { get; set; } = new byte[SpecialPersonalitiesCount];

        public static TblTalk FromBytes(byte[] rawData)
        {
            if (rawData == null)
            {
                throw new ArgumentNullException(nameof(rawData));
            }
            if (rawData.Length < 2 + SpecialPersonalitiesCount)
            {
                throw new InvalidDataException("tbl_talk.tlk is too short.");
            }

            ushort firstPtr = BinaryPrimitives.ReadUInt16LittleEndian(rawData.AsSpan(0, 2));
            int nbGroups = ((firstPtr / 2) - 1) / TalkTypeCount;

            var result = new TblTalk();
            ushort prevPtr = firstPtr;
            int ptrTableOffset = 2;

            for (int g = 0; g < nbGroups; g++)
            {
                var group = new PersonalityGroup();
                for (int t = 0; t < TalkTypeCount; t++)
                {
                    ushort nextPtr = BinaryPrimitives.ReadUInt16LittleEndian(rawData.AsSpan(ptrTableOffset, 2));
                    ptrTableOffset += 2;

                    for (int pos = prevPtr; pos + 2 <= nextPtr; pos += 2)
                    {
                        group.DialogueIdsByType[t].Add(BinaryPrimitives.ReadUInt16LittleEndian(rawData.AsSpan(pos, 2)));
                    }
                    prevPtr = nextPtr;
                }
                result.Groups.Add(group);
            }

            int lastPtr = prevPtr;
            int specialStart = rawData.Length - SpecialPersonalitiesCount;
            if (lastPtr > specialStart)
            {
                throw new InvalidDataException($"tbl_talk.tlk string ID table (end 0x{lastPtr:X}) overlaps special personalities (start 0x{specialStart:X}).");
            }

            for (int i = lastPtr; i < specialStart; i++)
            {
                result.MonsterPersonalities.Add(rawData[i]);
            }

            Buffer.BlockCopy(rawData, specialStart, result.SpecialPersonalities, 0, SpecialPersonalitiesCount);
            return result;
        }

        public static async Task<TblTalk> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData);
        }

        public byte[] ToByteArray()
        {
            ushort firstPtr = (ushort)(2 + Groups.Count * TalkTypeCount * 2);

            int totalStringIds = 0;
            foreach (var group in Groups)
            {
                for (int t = 0; t < TalkTypeCount; t++)
                {
                    totalStringIds += group.DialogueIdsByType[t].Count;
                }
            }

            int stringTableBytes = totalStringIds * 2;
            int totalSize = firstPtr + stringTableBytes + MonsterPersonalities.Count + SpecialPersonalitiesCount;
            var output = new byte[totalSize];
            var span = output.AsSpan();

            BinaryPrimitives.WriteUInt16LittleEndian(span.Slice(0, 2), firstPtr);

            int ptrOffset = 2;
            int dataOffset = firstPtr;
            foreach (var group in Groups)
            {
                for (int t = 0; t < TalkTypeCount; t++)
                {
                    foreach (ushort id in group.DialogueIdsByType[t])
                    {
                        BinaryPrimitives.WriteUInt16LittleEndian(span.Slice(dataOffset, 2), id);
                        dataOffset += 2;
                    }
                    BinaryPrimitives.WriteUInt16LittleEndian(span.Slice(ptrOffset, 2), (ushort)dataOffset);
                    ptrOffset += 2;
                }
            }

            for (int i = 0; i < MonsterPersonalities.Count; i++)
            {
                output[dataOffset++] = MonsterPersonalities[i];
            }

            int copyLen = Math.Min(SpecialPersonalities.Length, SpecialPersonalitiesCount);
            Buffer.BlockCopy(SpecialPersonalities, 0, output, dataOffset, copyLen);

            return output;
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
