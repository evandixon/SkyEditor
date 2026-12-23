using System;
using System.Collections.Generic;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    /// <summary>
    /// Represents the hardcoded MONSTER_SPRITE_DATA table in ARM9 (2 bytes per base form).
    /// </summary>
    public class Arm9MonsterSpriteData
    {
        public const int EntrySize = 2;

        public class Entry
        {
            public byte SpriteTileSlots { get; set; }
            public byte Unk1 { get; set; }
        }

        public List<Entry> Entries { get; set; } = new List<Entry>();

        public static Arm9MonsterSpriteData FromBytes(ReadOnlySpan<byte> tableBytes)
        {
            if (tableBytes.Length % EntrySize != 0)
            {
                throw new ArgumentException($"Table byte length ({tableBytes.Length}) must be a multiple of {EntrySize}.", nameof(tableBytes));
            }

            int count = tableBytes.Length / EntrySize;
            var result = new Arm9MonsterSpriteData
            {
                Entries = new List<Entry>(count)
            };

            for (int i = 0; i < count; i++)
            {
                result.Entries.Add(new Entry
                {
                    SpriteTileSlots = tableBytes[i * EntrySize],
                    Unk1 = tableBytes[i * EntrySize + 1]
                });
            }

            return result;
        }

        public byte[] ToByteArray()
        {
            var output = new byte[Entries.Count * EntrySize];
            for (int i = 0; i < Entries.Count; i++)
            {
                output[i * EntrySize] = Entries[i].SpriteTileSlots;
                output[i * EntrySize + 1] = Entries[i].Unk1;
            }
            return output;
        }
    }
}
