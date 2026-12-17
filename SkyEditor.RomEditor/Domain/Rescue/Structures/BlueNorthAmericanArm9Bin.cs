using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Domain.Rescue.Structures
{
    public class BlueNorthAmericanArm9Bin : IRescueTeamStarters, IDisposable
    {
        public BlueNorthAmericanArm9Bin(IBinaryDataAccessor data)
        {
            Data = data ?? throw new ArgumentNullException(nameof(data));
        }

        public static async Task<BlueNorthAmericanArm9Bin> OpenFile(string filename, IFileSystem provider)
        {
            var data = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return new BlueNorthAmericanArm9Bin(new BinaryFile(data));
        }

        private IBinaryDataAccessor Data { get; }

        public async Task Save(string filename, IFileSystem provider)
        {
            var bytes = await Data.ReadArrayAsync(0, (int)Data.Length).ConfigureAwait(false);
            await provider.WriteAllBytesAsync(filename, bytes).ConfigureAwait(false);
        }

        public void Dispose()
        {
            (Data as IDisposable)?.Dispose();
        }

        #region Starter Block
        protected int StarterBlockOffset { get; set; } = 0xBE5F0;

        public ushort HardyMale { get => Data.ReadUInt16(StarterBlockOffset + 0); set => Data.WriteUInt16(StarterBlockOffset + 0, value); }
        public ushort HardyFemale { get => Data.ReadUInt16(StarterBlockOffset + 2); set => Data.WriteUInt16(StarterBlockOffset + 2, value); }
        public ushort DocileMale { get => Data.ReadUInt16(StarterBlockOffset + 4); set => Data.WriteUInt16(StarterBlockOffset + 4, value); }
        public ushort DocileFemale { get => Data.ReadUInt16(StarterBlockOffset + 6); set => Data.WriteUInt16(StarterBlockOffset + 6, value); }
        public ushort BraveMale { get => Data.ReadUInt16(StarterBlockOffset + 8); set => Data.WriteUInt16(StarterBlockOffset + 8, value); }
        public ushort BraveFemale { get => Data.ReadUInt16(StarterBlockOffset + 10); set => Data.WriteUInt16(StarterBlockOffset + 10, value); }
        public ushort JollyMale { get => Data.ReadUInt16(StarterBlockOffset + 12); set => Data.WriteUInt16(StarterBlockOffset + 12, value); }
        public ushort JollyFemale { get => Data.ReadUInt16(StarterBlockOffset + 14); set => Data.WriteUInt16(StarterBlockOffset + 14, value); }
        public ushort ImpishMale { get => Data.ReadUInt16(StarterBlockOffset + 16); set => Data.WriteUInt16(StarterBlockOffset + 16, value); }
        public ushort ImpishFemale { get => Data.ReadUInt16(StarterBlockOffset + 18); set => Data.WriteUInt16(StarterBlockOffset + 18, value); }
        public ushort NaiveMale { get => Data.ReadUInt16(StarterBlockOffset + 20); set => Data.WriteUInt16(StarterBlockOffset + 20, value); }
        public ushort NaiveFemale { get => Data.ReadUInt16(StarterBlockOffset + 22); set => Data.WriteUInt16(StarterBlockOffset + 22, value); }
        public ushort TimidMale { get => Data.ReadUInt16(StarterBlockOffset + 24); set => Data.WriteUInt16(StarterBlockOffset + 24, value); }
        public ushort TimidFemale { get => Data.ReadUInt16(StarterBlockOffset + 26); set => Data.WriteUInt16(StarterBlockOffset + 26, value); }
        public ushort HastyMale { get => Data.ReadUInt16(StarterBlockOffset + 28); set => Data.WriteUInt16(StarterBlockOffset + 28, value); }
        public ushort HastyFemale { get => Data.ReadUInt16(StarterBlockOffset + 30); set => Data.WriteUInt16(StarterBlockOffset + 30, value); }
        public ushort SassyMale { get => Data.ReadUInt16(StarterBlockOffset + 32); set => Data.WriteUInt16(StarterBlockOffset + 32, value); }
        public ushort SassyFemale { get => Data.ReadUInt16(StarterBlockOffset + 34); set => Data.WriteUInt16(StarterBlockOffset + 34, value); }
        public ushort CalmMale { get => Data.ReadUInt16(StarterBlockOffset + 36); set => Data.WriteUInt16(StarterBlockOffset + 36, value); }
        public ushort CalmFemale { get => Data.ReadUInt16(StarterBlockOffset + 38); set => Data.WriteUInt16(StarterBlockOffset + 38, value); }
        public ushort RelaxedMale { get => Data.ReadUInt16(StarterBlockOffset + 40); set => Data.WriteUInt16(StarterBlockOffset + 40, value); }
        public ushort RelaxedFemale { get => Data.ReadUInt16(StarterBlockOffset + 42); set => Data.WriteUInt16(StarterBlockOffset + 42, value); }
        public ushort LonelyMale { get => Data.ReadUInt16(StarterBlockOffset + 44); set => Data.WriteUInt16(StarterBlockOffset + 44, value); }
        public ushort LonelyFemale { get => Data.ReadUInt16(StarterBlockOffset + 46); set => Data.WriteUInt16(StarterBlockOffset + 46, value); }
        public ushort QuirkyMale { get => Data.ReadUInt16(StarterBlockOffset + 48); set => Data.WriteUInt16(StarterBlockOffset + 48, value); }
        public ushort QuirkyFemale { get => Data.ReadUInt16(StarterBlockOffset + 50); set => Data.WriteUInt16(StarterBlockOffset + 50, value); }
        #endregion

        #region Partner Block
        protected int PartnerBlockOffset { get; set; } = 0xC0B64;

        public ushort Partner01 { get => Data.ReadUInt16(PartnerBlockOffset + 0); set => Data.WriteUInt16(PartnerBlockOffset + 0, value); }
        public ushort Partner02 { get => Data.ReadUInt16(PartnerBlockOffset + 2); set => Data.WriteUInt16(PartnerBlockOffset + 2, value); }
        public ushort Partner03 { get => Data.ReadUInt16(PartnerBlockOffset + 4); set => Data.WriteUInt16(PartnerBlockOffset + 4, value); }
        public ushort Partner04 { get => Data.ReadUInt16(PartnerBlockOffset + 6); set => Data.WriteUInt16(PartnerBlockOffset + 6, value); }
        public ushort Partner05 { get => Data.ReadUInt16(PartnerBlockOffset + 8); set => Data.WriteUInt16(PartnerBlockOffset + 8, value); }
        public ushort Partner06 { get => Data.ReadUInt16(PartnerBlockOffset + 10); set => Data.WriteUInt16(PartnerBlockOffset + 10, value); }
        public ushort Partner07 { get => Data.ReadUInt16(PartnerBlockOffset + 12); set => Data.WriteUInt16(PartnerBlockOffset + 12, value); }
        public ushort Partner08 { get => Data.ReadUInt16(PartnerBlockOffset + 14); set => Data.WriteUInt16(PartnerBlockOffset + 14, value); }
        public ushort Partner09 { get => Data.ReadUInt16(PartnerBlockOffset + 16); set => Data.WriteUInt16(PartnerBlockOffset + 16, value); }
        public ushort Partner10 { get => Data.ReadUInt16(PartnerBlockOffset + 18); set => Data.WriteUInt16(PartnerBlockOffset + 18, value); }
        #endregion
    }
}
