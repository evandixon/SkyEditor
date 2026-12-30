using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SkyEditor.RomEditor.Models.Explorers.Balance;

namespace SkyEditor.RomEditor.Models.Explorers
{
    public static class MonsterConstants
    {
        public const int DefaultNumEntities = 600;
        public const int MaxPossibleSortEntries = 554;
        public const int AbilityNameCount = 124;
        public const int ExclusiveItemCount = 1400;

        public static IReadOnlyList<string> UniqueActors { get; } =
        [
            "Partner 1",
            "Partner 2",
            "Partner 3",
            "Grovyle",
            "Chatot",
            "Bidoof",
            "Celebi",
            "Cresselia",
            "Unknown Actor 08",
            "Unknown Actor 09",
            "Unknown Actor 10",
            "Unknown Actor 11",
            "Unknown Actor 12",
            "Shaymin",
            "Snover",
            "Armaldo",
            "Banette",
            "Skorupi",
            "Medicham",
            "Gardevoir",
            "Unknown Actor 20",
            "Celebi",
            "Dusknoir",
            "Dusknoir",
            "Dusknoir",
            "Dusknoir",
            "Dusknoir",
            "Dusknoir",
            "Dusknoir",
            "Unknown Actor 29",
            "Unknown Actor 30",
            "Unknown Actor 31",
            "Unknown Actor 32",
            "Unknown Actor 33",
            "Loudred",
            "Unknown Actor 35"
        ];

        public static IReadOnlyList<string> AdditionalRequirementNames { get; } =
        [
            "None",
            "Link Cable",
            "Attack > Defense",
            "Attack < Defense",
            "Attack = Defense",
            "Sun Ribbon",
            "Lunar Ribbon",
            "Beauty Scarf",
            "Internal Value 0x1 = 1",
            "Internal Value 0x1 = 0",
            "Male (1st form)",
            "Female (2nd form)",
            "Knows AncientPower",
            "Knows Rollout",
            "Knows Double Hit",
            "Knows Mimic"
        ];

        public static IReadOnlyList<string> IqGroupNames { get; } =
        [
            "A",
            "B",
            "C",
            "D",
            "E",
            "F",
            "G",
            "H",
            "Unused 8",
            "Unused 9",
            "I",
            "J",
            "Unused C",
            "Unused D",
            "Unused E",
            "Invalid"
        ];

        public static IReadOnlyList<string> FaceNames { get; } =
        [
            "NORMAL",
            "HAPPY",
            "PAIN",
            "ANGRY",
            "WORRIED",
            "SAD",
            "CRYING",
            "SHOUTING",
            "TEARY-EYED",
            "DETERMINED",
            "JOYOUS",
            "INSPIRED",
            "SURPRISED",
            "DIZZY",
            "SPECIAL0",
            "SPECIAL1",
            "SIGH",
            "STUNNED",
            "SPECIAL2",
            "SPECIAL3"
        ];

        public static IReadOnlyList<string> MovementTypeNames { get; } =
        [
            "Standard",
            "Unknown 1",
            "Hovering",
            "Phase Through Walls",
            "Lava",
            "Water"
        ];

        public static IReadOnlyList<string> ShadowSizeNames { get; } =
        [
            "Small",
            "Medium",
            "Large"
        ];

        public static IReadOnlyList<string> GroundIdleAnimNames { get; } =
        [
            "STAND_LOOP",
            "STAND_FRZ",
            "SPECIAL",
            "WALK_FRZ"
        ];

        public static string GetPortraitSlotName(int subIndex)
        {
            int faceIndex = subIndex / 2;
            string baseName = faceIndex >= 0 && faceIndex < FaceNames.Count
                ? FaceNames[faceIndex]
                : $"Slot {faceIndex}";
            return (subIndex & 1) != 0 ? $"{baseName} (flip)" : baseName;
        }

        public static (ValList M2N, ValList N2M) RegenerateSortLists(
            IReadOnlyList<string> pokemonNames,
            int numEntities = DefaultNumEntities,
            int maxPossible = MaxPossibleSortEntries)
        {
            int count = Math.Min(numEntities, pokemonNames.Count);
            var indexed = new List<(int Index, byte[] SortKey)>(count);
            for (int i = 0; i < count; i++)
            {
                string normalized = (pokemonNames[i] ?? string.Empty).ToLowerInvariant().Normalize(NormalizationForm.FormKD);
                var asciiBytes = new List<byte>(normalized.Length);
                foreach (char c in normalized)
                {
                    if (c <= 0x7F)
                    {
                        asciiBytes.Add((byte)c);
                    }
                }
                indexed.Add((i, asciiBytes.ToArray()));
            }

            // OrderBy is a stable sort in .NET, preserving ascending index order on ties.
            var sorted = indexed.OrderBy(x => x.SortKey, ByteArrayComparer.Instance).ToList();

            var n2m = new ValList
            {
                Values = sorted.Select(x => (ushort)x.Index).ToList()
            };

            var reverseLookup = new Dictionary<int, ushort>(sorted.Count);
            for (int pos = 0; pos < sorted.Count; pos++)
            {
                if (!reverseLookup.ContainsKey(sorted[pos].Index))
                {
                    reverseLookup[sorted[pos].Index] = (ushort)pos;
                }
            }

            int m2nCount = Math.Min(maxPossible, count);
            var m2n = new ValList
            {
                Values = new List<ushort>(m2nCount)
            };
            for (int i = 0; i < m2nCount; i++)
            {
                m2n.Values.Add(reverseLookup.TryGetValue(i, out ushort pos) ? pos : (ushort)0);
            }

            return (m2n, n2m);
        }

        private sealed class ByteArrayComparer : IComparer<byte[]>
        {
            public static readonly ByteArrayComparer Instance = new();

            public int Compare(byte[]? x, byte[]? y)
            {
                if (ReferenceEquals(x, y)) return 0;
                if (x == null) return -1;
                if (y == null) return 1;
                int len = Math.Min(x.Length, y.Length);
                for (int i = 0; i < len; i++)
                {
                    int cmp = x[i].CompareTo(y[i]);
                    if (cmp != 0) return cmp;
                }
                return x.Length.CompareTo(y.Length);
            }
        }
    }
}
