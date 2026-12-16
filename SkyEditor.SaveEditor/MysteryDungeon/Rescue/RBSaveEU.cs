using SkyEditor.SaveEditor.Infrastructure;
using SkyEditor.IO.Binary;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.MysteryDungeon.Rescue
{
    public class RBSaveEU : RBSave
    {
        public class RBEUOffsets : RBSave.RBOffsets
        {
            // General
            public override int TeamNameStart => 0x4ECC * 8;
            public override int HeldMoneyOffset => 0x4E70 * 8;
            public override int StoredMoneyOffset => 0x4E73 * 8;
            public override int RescuePointsOffset => 0x4ED7 * 8;

            // Stored Items
            public override int StoredItemOffset => 0x4D2F * 8 - 2;

            // Held Items
            public override int HeldItemOffset => 0x4CF4 * 8;

            // Stored Pokemon
            public override int StoredPokemonOffset => (0x5B7 * 8 + 3) - (323 * 9);
        }

        protected override RBOffsets CreateOffsets() => new RBEUOffsets();

        public RBSaveEU(BinaryFile file) : this(file.ReadArray())
        {
        }

        public RBSaveEU(IEnumerable<byte> rawData) : base(rawData)
        {
        }

        /// <summary>
        /// Determines whether or not the given file is a save file for Pokémon Mystery Dungeon: Red and Blue Rescue Team (EU).
        /// </summary>
        /// <param name="file">The file to be checked</param>
        /// <returns>A boolean indicating whether or not the given file is supported by this class</returns>
        public static new async Task<bool> IsOfType(BinaryFile file)
        {
            var offsets = new RBEUOffsets();
            if (file.Length > offsets.ChecksumEnd)
            {
                return await file.ReadUInt32Async(0) == (Checksums.Calculate32BitChecksum(file, 4, offsets.ChecksumEnd) - 1);
            }
            else
            {
                return false;
            }
        }

        public override uint CalculatePrimaryChecksum()
        {
            return base.CalculatePrimaryChecksum() - 1;
        }

        public override uint CalculateSecondaryChecksum()
        {
            return base.CalculateSecondaryChecksum() - 1;
        }

        protected override void RecalculateChecksums()
        {
            base.RecalculateChecksums();
            PrimaryChecksum -= 1;
            SecondaryChecksum -= 1;
        }
    }
}
