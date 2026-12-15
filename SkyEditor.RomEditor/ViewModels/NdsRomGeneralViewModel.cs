using Mimeo.DynamicUI;
using SkyEditor.NdsToolkit.Subtypes;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels
{
    public class NdsRomGeneralViewModel : SectionViewModel
    {
        public NdsRomGeneralViewModel(NdsHeader? header)
        {
            if (header == null)
            {
                return;
            }

            GameTitle = header.GameTitle;
            GameCode = header.GameCode;
            MakerCode = header.MakerCode;
            UnitCode = header.UnitCode;
            EncryptionSeedSelect = header.EncryptionSeedSelect;
            DeviceCapacity = header.DeviceCapacity;
            NdsRegion = header.NdsRegion;
            RomVersion = header.RomVersion;
            Arm9RamAddress = header.Arm9RamAddress;
            Arm7RamAddress = header.Arm7RamAddress;
        }

        public override string? HeaderName => "ndsromviewmodel_general";

        public void UpdateModel(NdsHeader header)
        {
            header.GameTitle = GameTitle;
            header.GameCode = GameCode;
            header.MakerCode = MakerCode;
            header.UnitCode = (byte)UnitCode;
            header.EncryptionSeedSelect = (byte)EncryptionSeedSelect;
            header.DeviceCapacity = (byte)DeviceCapacity;
            header.NdsRegion = (byte)NdsRegion;
            header.RomVersion = (byte)RomVersion;
            header.Arm9RamAddress = Arm9RamAddress;
            header.Arm7RamAddress = Arm7RamAddress;
        }

        [Display(Name = "Game Title")]
        public string GameTitle { get; set; } = string.Empty;

        [Display(Name = "Game Code")]
        public string GameCode { get; set; } = string.Empty;

        [Display(Name = "Maker Code")]
        public string MakerCode { get; set; } = string.Empty;

        [Display(Name = "Unit Code")]
        public int UnitCode { get; set; }

        [Display(Name = "Encryption Seed Select")]
        public int EncryptionSeedSelect { get; set; }

        [Display(Name = "Device Capacity")]
        public int DeviceCapacity { get; set; }

        [Display(Name = "NDS Region")]
        public int NdsRegion { get; set; }

        [Display(Name = "ROM Version")]
        public int RomVersion { get; set; }

        [Display(Name = "ARM9 RAM Address")]
        public int Arm9RamAddress { get; set; }

        [Display(Name = "ARM7 RAM Address")]
        public int Arm7RamAddress { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => GameTitle);
            yield return FormField(() => GameCode);
            yield return FormField(() => MakerCode);
            yield return new CustomFormFieldDefinition(() => UnitCode, "hexinteger");
            yield return new CustomFormFieldDefinition(() => EncryptionSeedSelect, "hexinteger");
            yield return new CustomFormFieldDefinition(() => DeviceCapacity, "hexinteger");
            yield return new CustomFormFieldDefinition(() => NdsRegion, "hexinteger");
            yield return new CustomFormFieldDefinition(() => RomVersion, "hexinteger");
            yield return new CustomFormFieldDefinition(() => Arm9RamAddress, "hexinteger");
            yield return new CustomFormFieldDefinition(() => Arm7RamAddress, "hexinteger");
        }
    }
}
