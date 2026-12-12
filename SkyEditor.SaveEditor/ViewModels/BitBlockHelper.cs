using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels
{
    internal static class BitBlockHelper
    {
        public static string FormatBitBlock(BitBlock? bits, int length)
        {
            if (bits == null)
            {
                return new string('0', length);
            }

            return string.Concat(Enumerable.Range(0, length).Select(i => i < bits.Count && bits[i] ? '1' : '0'));
        }

        public static BitBlock ParseBitBlock(string? text, int length)
        {
            var block = new BitBlock(length);
            if (!string.IsNullOrEmpty(text))
            {
                var count = Math.Min(text.Length, length);
                for (int i = 0; i < count; i++)
                {
                    block[i] = text[i] == '1';
                }
            }

            return block;
        }
    }
}