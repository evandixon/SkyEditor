using System;
using System.Collections.Generic;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    /// <summary>
    /// Represents the hardcoded MONSTER_GROUND_IDLE_ANIM table in OVERLAY_11 (1 byte per Pokémon, used with ChangePokemonGroundAnim).
    /// </summary>
    public class Overlay11MonsterGroundIdleAnim
    {
        public enum GroundIdleAnimType : byte
        {
            StandLoop = 0,
            StandFrz = 1,
            Special = 2,
            WalkFrz = 3
        }

        public List<GroundIdleAnimType> Entries { get; set; } = new List<GroundIdleAnimType>();

        public static Overlay11MonsterGroundIdleAnim FromBytes(ReadOnlySpan<byte> tableBytes)
        {
            var result = new Overlay11MonsterGroundIdleAnim
            {
                Entries = new List<GroundIdleAnimType>(tableBytes.Length)
            };

            for (int i = 0; i < tableBytes.Length; i++)
            {
                result.Entries.Add((GroundIdleAnimType)tableBytes[i]);
            }

            return result;
        }

        public byte[] ToByteArray()
        {
            var output = new byte[Entries.Count];
            for (int i = 0; i < Entries.Count; i++)
            {
                output[i] = (byte)Entries[i];
            }
            return output;
        }
    }
}
