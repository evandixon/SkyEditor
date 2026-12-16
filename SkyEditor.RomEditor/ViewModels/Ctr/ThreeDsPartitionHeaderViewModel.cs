using Mimeo.DynamicUI;
using SkyEditor.CtrToolkit.Ctr;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Ctr
{
    public class ThreeDsPartitionHeaderViewModel : SectionViewModel
    {
        public ThreeDsPartitionHeaderViewModel(NcchPartition.NcchHeader? header)
        {
            if (header == null)
            {
                return;
            }

            Magic = header.Magic ?? string.Empty;
            ContentSize = header.ContentSize;
            PartitionId = header.PartitionId;
            MakerCode = header.MakerCode;
            Version = header.Version;
            ContentLockSeedHash = header.ContentLockSeedHash;
            ProgramId = header.ProgramId;
            ProductCode = header.ProductCode ?? string.Empty;
            ExHeaderSize = header.ExHeaderSize;
            Flags = FormatBytes(header.Flags);
            PlainRegionOffset = header.PlainRegionOffset;
            PlainRegionSize = header.PlainRegionSize;
            LogoRegionOffset = header.LogoRegionOffset;
            LogoRegionSize = header.LogoRegionSize;
            ExeFsOffset = header.ExeFsOffset;
            ExeFsSize = header.ExeFsSize;
            ExeFsHashRegionSize = header.ExeFsHashRegionSize;
            RomFsOffset = header.RomFsOffset;
            RomFsSize = header.RomFsSize;
            RomFsHashRegionSize = header.RomFsHashRegionSize;
            LogoRegionHash = FormatBytes(header.LogoRegionHash);
            ExHeaderHash = FormatBytes(header.ExHeaderHash);
            ExeFsSuperblockHash = FormatBytes(header.ExeFsSuperblockHash);
            RomFsSuperblockHash = FormatBytes(header.RomFsSuperblockHash);
            Signature = FormatBytes(header.Signature);
            Reserved1 = FormatBytes(header.Reserved1);
            Reserved2 = header.Reserved2;
            Reserved3 = header.Reserved3;
            Reserved4 = header.Reserved4;
        }

        public override string? HeaderName => "Header";

        [Display(Name = "Magic")]
        [ReadOnly(true)]
        public string Magic { get; set; } = string.Empty;

        [Display(Name = "Content Size")]
        [ReadOnly(true)]
        public int ContentSize { get; set; }

        [Display(Name = "Partition ID")]
        [ReadOnly(true)]
        public long PartitionId { get; set; }

        [Display(Name = "Maker Code")]
        [ReadOnly(true)]
        public int MakerCode { get; set; }

        [Display(Name = "Version")]
        [ReadOnly(true)]
        public int Version { get; set; }

        [Display(Name = "Content Lock Seed Hash")]
        [ReadOnly(true)]
        public int ContentLockSeedHash { get; set; }

        [Display(Name = "Program ID")]
        [ReadOnly(true)]
        public long ProgramId { get; set; }

        [Display(Name = "Product Code")]
        [ReadOnly(true)]
        public string ProductCode { get; set; } = string.Empty;

        [Display(Name = "ExHeader Size")]
        [ReadOnly(true)]
        public int ExHeaderSize { get; set; }

        [Display(Name = "Flags")]
        [ReadOnly(true)]
        public string Flags { get; set; } = string.Empty;

        [Display(Name = "Plain Region Offset")]
        [ReadOnly(true)]
        public int PlainRegionOffset { get; set; }

        [Display(Name = "Plain Region Size")]
        [ReadOnly(true)]
        public int PlainRegionSize { get; set; }

        [Display(Name = "Logo Region Offset")]
        [ReadOnly(true)]
        public int LogoRegionOffset { get; set; }

        [Display(Name = "Logo Region Size")]
        [ReadOnly(true)]
        public int LogoRegionSize { get; set; }

        [Display(Name = "ExeFS Offset")]
        [ReadOnly(true)]
        public int ExeFsOffset { get; set; }

        [Display(Name = "ExeFS Size")]
        [ReadOnly(true)]
        public int ExeFsSize { get; set; }

        [Display(Name = "ExeFS Hash Region Size")]
        [ReadOnly(true)]
        public int ExeFsHashRegionSize { get; set; }

        [Display(Name = "RomFS Offset")]
        [ReadOnly(true)]
        public int RomFsOffset { get; set; }

        [Display(Name = "RomFS Size")]
        [ReadOnly(true)]
        public int RomFsSize { get; set; }

        [Display(Name = "RomFS Hash Region Size")]
        [ReadOnly(true)]
        public int RomFsHashRegionSize { get; set; }

        [Display(Name = "Logo Region Hash")]
        [ReadOnly(true)]
        public string LogoRegionHash { get; set; } = string.Empty;

        [Display(Name = "ExHeader Hash")]
        [ReadOnly(true)]
        public string ExHeaderHash { get; set; } = string.Empty;

        [Display(Name = "ExeFS Superblock Hash")]
        [ReadOnly(true)]
        public string ExeFsSuperblockHash { get; set; } = string.Empty;

        [Display(Name = "RomFS Superblock Hash")]
        [ReadOnly(true)]
        public string RomFsSuperblockHash { get; set; } = string.Empty;

        [Display(Name = "Signature")]
        [ReadOnly(true)]
        public string Signature { get; set; } = string.Empty;

        [Display(Name = "Reserved 1")]
        [ReadOnly(true)]
        public string Reserved1 { get; set; } = string.Empty;

        [Display(Name = "Reserved 2")]
        [ReadOnly(true)]
        public int Reserved2 { get; set; }

        [Display(Name = "Reserved 3")]
        [ReadOnly(true)]
        public int Reserved3 { get; set; }

        [Display(Name = "Reserved 4")]
        [ReadOnly(true)]
        public int Reserved4 { get; set; }

        private static string FormatBytes(byte[]? bytes)
        {
            return bytes == null ? string.Empty : Convert.ToHexString(bytes);
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => Magic);
            yield return new CustomFormFieldDefinition(() => ContentSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => PartitionId, "hexinteger");
            yield return new CustomFormFieldDefinition(() => MakerCode, "hexinteger");
            yield return FormField(() => Version);
            yield return new CustomFormFieldDefinition(() => ContentLockSeedHash, "hexinteger");
            yield return new CustomFormFieldDefinition(() => ProgramId, "hexinteger");
            yield return FormField(() => ProductCode);
            yield return new CustomFormFieldDefinition(() => ExHeaderSize, "hexinteger");
            yield return FormField(() => Flags);
            yield return new CustomFormFieldDefinition(() => PlainRegionOffset, "hexinteger");
            yield return new CustomFormFieldDefinition(() => PlainRegionSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => LogoRegionOffset, "hexinteger");
            yield return new CustomFormFieldDefinition(() => LogoRegionSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => ExeFsOffset, "hexinteger");
            yield return new CustomFormFieldDefinition(() => ExeFsSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => ExeFsHashRegionSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => RomFsOffset, "hexinteger");
            yield return new CustomFormFieldDefinition(() => RomFsSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => RomFsHashRegionSize, "hexinteger");
            yield return FormField(() => LogoRegionHash);
            yield return FormField(() => ExHeaderHash);
            yield return FormField(() => ExeFsSuperblockHash);
            yield return FormField(() => RomFsSuperblockHash);
            yield return FormField(() => Signature);
            yield return FormField(() => Reserved1);
            yield return new CustomFormFieldDefinition(() => Reserved2, "hexinteger");
            yield return new CustomFormFieldDefinition(() => Reserved3, "hexinteger");
            yield return new CustomFormFieldDefinition(() => Reserved4, "hexinteger");
        }
    }
}
