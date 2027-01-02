using System.Collections.Generic;

namespace SkyEditor.RomEditor.Models.Explorers
{
    public static class MonsterConstants
    {
        public const int DefaultNumEntities = 600;
        public const int MaxPossibleSortEntries = 554;
        public const int AbilityNameCount = 124;
        public const int ExclusiveItemCount = 1400;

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
    }
}
