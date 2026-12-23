using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    /// <summary>
    /// The overlay that controls the personality test.
    /// </summary>
    public class Overlay13
    {
        public Overlay13(byte[] rawData)
        {
            RawData = rawData ?? throw new ArgumentNullException(nameof(rawData));
        }

        public static async Task<Overlay13> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return new Overlay13(rawData);
        }

        public byte[] RawData { get; set; }

        private ushort ReadUInt16(int offset) => BitConverter.ToUInt16(RawData, offset);

        private void WriteUInt16(int offset, ushort value)
        {
            var bytes = BitConverter.GetBytes(value);
            RawData[offset] = bytes[0];
            RawData[offset + 1] = bytes[1];
        }

        #region RawIDs
        public ushort Partner01 { get => ReadUInt16(0x1F4C); set => WriteUInt16(0x1F4C, value); }
        public ushort Partner02 { get => ReadUInt16(0x1F4E); set => WriteUInt16(0x1F4E, value); }
        public ushort Partner03 { get => ReadUInt16(0x1F50); set => WriteUInt16(0x1F50, value); }
        public ushort Partner04 { get => ReadUInt16(0x1F52); set => WriteUInt16(0x1F52, value); }
        public ushort Partner05 { get => ReadUInt16(0x1F54); set => WriteUInt16(0x1F54, value); }
        public ushort Partner06 { get => ReadUInt16(0x1F56); set => WriteUInt16(0x1F56, value); }
        public ushort Partner07 { get => ReadUInt16(0x1F58); set => WriteUInt16(0x1F58, value); }
        public ushort Partner08 { get => ReadUInt16(0x1F5A); set => WriteUInt16(0x1F5A, value); }
        public ushort Partner09 { get => ReadUInt16(0x1F5C); set => WriteUInt16(0x1F5C, value); }
        public ushort Partner10 { get => ReadUInt16(0x1F5E); set => WriteUInt16(0x1F5E, value); }
        public ushort Partner11 { get => ReadUInt16(0x1F60); set => WriteUInt16(0x1F60, value); }
        public ushort Partner12 { get => ReadUInt16(0x1F62); set => WriteUInt16(0x1F62, value); }
        public ushort Partner13 { get => ReadUInt16(0x1F64); set => WriteUInt16(0x1F64, value); }
        public ushort Partner14 { get => ReadUInt16(0x1F66); set => WriteUInt16(0x1F66, value); }
        public ushort Partner15 { get => ReadUInt16(0x1F68); set => WriteUInt16(0x1F68, value); }
        public ushort Partner16 { get => ReadUInt16(0x1F6A); set => WriteUInt16(0x1F6A, value); }
        public ushort Partner17 { get => ReadUInt16(0x1F6C); set => WriteUInt16(0x1F6C, value); }
        public ushort Partner18 { get => ReadUInt16(0x1F6E); set => WriteUInt16(0x1F6E, value); }
        public ushort Partner19 { get => ReadUInt16(0x1F70); set => WriteUInt16(0x1F70, value); }
        public ushort Partner20 { get => ReadUInt16(0x1F72); set => WriteUInt16(0x1F72, value); }
        public ushort Partner21 { get => ReadUInt16(0x1F74); set => WriteUInt16(0x1F74, value); }

        public ushort HardyMale { get => ReadUInt16(0x1F78); set => WriteUInt16(0x1F78, value); }
        public ushort HardyFemale { get => ReadUInt16(0x1F7A); set => WriteUInt16(0x1F7A, value); }
        public ushort DocileMale { get => ReadUInt16(0x1F7C); set => WriteUInt16(0x1F7C, value); }
        public ushort DocileFemale { get => ReadUInt16(0x1F7E); set => WriteUInt16(0x1F7E, value); }
        public ushort BraveMale { get => ReadUInt16(0x1F80); set => WriteUInt16(0x1F80, value); }
        public ushort BraveFemale { get => ReadUInt16(0x1F82); set => WriteUInt16(0x1F82, value); }
        public ushort JollyMale { get => ReadUInt16(0x1F84); set => WriteUInt16(0x1F84, value); }
        public ushort JollyFemale { get => ReadUInt16(0x1F86); set => WriteUInt16(0x1F86, value); }
        public ushort ImpishMale { get => ReadUInt16(0x1F88); set => WriteUInt16(0x1F88, value); }
        public ushort ImpishFemale { get => ReadUInt16(0x1F8A); set => WriteUInt16(0x1F8A, value); }
        public ushort NaiveMale { get => ReadUInt16(0x1F8C); set => WriteUInt16(0x1F8C, value); }
        public ushort NaiveFemale { get => ReadUInt16(0x1F8E); set => WriteUInt16(0x1F8E, value); }
        public ushort TimidMale { get => ReadUInt16(0x1F90); set => WriteUInt16(0x1F90, value); }
        public ushort TimidFemale { get => ReadUInt16(0x1F92); set => WriteUInt16(0x1F92, value); }
        public ushort HastyMale { get => ReadUInt16(0x1F94); set => WriteUInt16(0x1F94, value); }
        public ushort HastyFemale { get => ReadUInt16(0x1F96); set => WriteUInt16(0x1F96, value); }
        public ushort SassyMale { get => ReadUInt16(0x1F98); set => WriteUInt16(0x1F98, value); }
        public ushort SassyFemale { get => ReadUInt16(0x1F9A); set => WriteUInt16(0x1F9A, value); }
        public ushort CalmMale { get => ReadUInt16(0x1F9C); set => WriteUInt16(0x1F9C, value); }
        public ushort CalmFemale { get => ReadUInt16(0x1F9E); set => WriteUInt16(0x1F9E, value); }
        public ushort RelaxedMale { get => ReadUInt16(0x1FA0); set => WriteUInt16(0x1FA0, value); }
        public ushort RelaxedFemale { get => ReadUInt16(0x1FA2); set => WriteUInt16(0x1FA2, value); }
        public ushort LonelyMale { get => ReadUInt16(0x1FA4); set => WriteUInt16(0x1FA4, value); }
        public ushort LonelyFemale { get => ReadUInt16(0x1FA6); set => WriteUInt16(0x1FA6, value); }
        public ushort QuirkyMale { get => ReadUInt16(0x1FA8); set => WriteUInt16(0x1FA8, value); }
        public ushort QuirkyFemale { get => ReadUInt16(0x1FAA); set => WriteUInt16(0x1FAA, value); }
        public ushort QuietMale { get => ReadUInt16(0x1FAC); set => WriteUInt16(0x1FAC, value); }
        public ushort QuietFemale { get => ReadUInt16(0x1FAE); set => WriteUInt16(0x1FAE, value); }
        public ushort RashMale { get => ReadUInt16(0x1FB0); set => WriteUInt16(0x1FB0, value); }
        public ushort RashFemale { get => ReadUInt16(0x1FB2); set => WriteUInt16(0x1FB2, value); }
        public ushort BoldMale { get => ReadUInt16(0x1FB4); set => WriteUInt16(0x1FB4, value); }
        public ushort BoldFemale { get => ReadUInt16(0x1FB6); set => WriteUInt16(0x1FB6, value); }
        public ushort Unk1 { get => ReadUInt16(0x1FB8); set => WriteUInt16(0x1FB8, value); }
        public ushort Unk2 { get => ReadUInt16(0x1FBA); set => WriteUInt16(0x1FBA, value); }
        #endregion

        /// <summary>
        /// Returns the rawID, subtracted by 600 if applicable.
        /// </summary>
        public static ushort GetPokemonID(ushort rawId) => rawId > 600 ? (ushort)(rawId - 600) : rawId;

        /// <summary>
        /// Returns whether the given raw ID represents a female Pokemon.
        /// </summary>
        public static bool IsFemale(ushort rawId) => rawId > 600;

        /// <summary>
        /// Sets the PokemonID to be the given gender.
        /// </summary>
        public static ushort SetPokemonIDGender(ushort rawId, bool isFemale) => isFemale ? (ushort)(rawId + 600) : rawId;

        public async Task Save(string filename, IFileSystem provider)
        {
            // Patch to allow the player and partner to be the same type
            // Credit to End45: https://projectpokemon.org/home/forums/topic/53341-pmd2-getting-a-partner-with-the-same-type/?do=findComment&comment=246145
            RawData[0x180C] = 0;    // Original: 0x07
            RawData[0x180D] = 0;    // Original: 0x00
            RawData[0x180E] = 0xA0; // Original: 0x00
            RawData[0x180F] = 0xE1; // Original: 0x1A

            await provider.WriteAllBytesAsync(filename, RawData).ConfigureAwait(false);
        }
    }
}
