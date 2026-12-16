using Mimeo.DynamicUI;
using SkyEditor.CtrToolkit.Ctr;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Ctr
{
    public class ThreeDsPartitionExHeaderViewModel : SectionViewModel
    {
        public ThreeDsPartitionExHeaderViewModel(NcchExtendedHeader? exHeader)
        {
            if (exHeader == null)
            {
                return;
            }

            ApplicationTitle = exHeader.ApplicationTitle ?? string.Empty;
            Flag = exHeader.Flag;
            RemasterVersion = exHeader.RemasterVersion;
            StackSize = exHeader.StackSize;
            BssSize = exHeader.BssSize;

            if (exHeader.TextCodeSetInfo != null)
            {
                TextAddress = exHeader.TextCodeSetInfo.Address;
                TextPhysicalRegionSize = exHeader.TextCodeSetInfo.PhysicalRegionSize;
                TextSize = exHeader.TextCodeSetInfo.Size;
            }

            if (exHeader.ReadOnlyCodeSetInfo != null)
            {
                ReadOnlyAddress = exHeader.ReadOnlyCodeSetInfo.Address;
                ReadOnlyPhysicalRegionSize = exHeader.ReadOnlyCodeSetInfo.PhysicalRegionSize;
                ReadOnlySize = exHeader.ReadOnlyCodeSetInfo.Size;
            }

            if (exHeader.DataCodeSetInfo != null)
            {
                DataAddress = exHeader.DataCodeSetInfo.Address;
                DataPhysicalRegionSize = exHeader.DataCodeSetInfo.PhysicalRegionSize;
                DataSize = exHeader.DataCodeSetInfo.Size;
            }

            if (exHeader.SystemInformation != null)
            {
                SaveDataSize = exHeader.SystemInformation.SaveDataSize;
                JumpId = exHeader.SystemInformation.JumpId;
                SystemInfoReserved = FormatBytes(exHeader.SystemInformation.Reserved);
            }

            DependencyModuleIds = exHeader.DependencyModuleIds == null
                ? string.Empty
                : string.Join(", ", exHeader.DependencyModuleIds.Select(id => id.ToString("X16")));

            if (exHeader.LocalSystemCapabilities != null)
            {
                var lsc = exHeader.LocalSystemCapabilities;
                LocalProgramId = lsc.ProgramId;
                CoreVersion = lsc.CoreVersion;
                LocalFlag0 = lsc.Flag0;
                LocalFlag1 = lsc.Flag1;
                LocalFlag2 = lsc.Flag2;
                Priority = lsc.Priority;
                ResourceLimitCategory = lsc.ResourceLimitCategory;
                ResourceLimitDescriptors = FormatBytes(lsc.ResourceLimitDescriptors);
                StorageInformation = lsc.StorageInformation?.ToString() ?? string.Empty;
                ServiceAccessControl = lsc.ServiceAccessControl == null
                    ? string.Empty
                    : string.Join(", ", lsc.ServiceAccessControl.Select(s => s.ToString("X16")));
                ExtendedServiceAccessControl = lsc.ExtendedServiceAccessControl == null
                    ? string.Empty
                    : string.Join(", ", lsc.ExtendedServiceAccessControl.Select(s => s.ToString("X16")));
                LocalReserved = FormatBytes(lsc.Reserved);
            }

            if (exHeader.KernelCapabilities != null)
            {
                KernelDescriptors = exHeader.KernelCapabilities.Descriptors == null
                    ? string.Empty
                    : string.Join(", ", exHeader.KernelCapabilities.Descriptors.Select(d => d.ToString("X8")));
                KernelReserved = FormatBytes(exHeader.KernelCapabilities.Reserved);
            }

            if (exHeader.AccessControl != null)
            {
                Arm9Version = exHeader.AccessControl.Version;
                Arm9Descriptors = exHeader.AccessControl.Descriptors.ToString();
                Arm9Descriptors2 = FormatBytes(exHeader.AccessControl.Descriptors2);
            }

            Reserved1 = FormatBytes(exHeader.Reserved1);
            Reserved2 = exHeader.Reserved2;
            AccessDescSignature = FormatBytes(exHeader.AccessDescSignature);
            NcchHdrPublicKey = FormatBytes(exHeader.NcchHdrPublicKey);
            Aci = FormatBytes(exHeader.Aci);
        }

        public override string? HeaderName => "Extended Header";

        [Display(Name = "Application Title")]
        [ReadOnly(true)]
        public string ApplicationTitle { get; set; } = string.Empty;

        [Display(Name = "Flag")]
        [ReadOnly(true)]
        public int Flag { get; set; }

        [Display(Name = "Remaster Version")]
        [ReadOnly(true)]
        public int RemasterVersion { get; set; }

        [Display(Name = "Text Address")]
        [ReadOnly(true)]
        public int TextAddress { get; set; }

        [Display(Name = "Text Physical Region Size")]
        [ReadOnly(true)]
        public int TextPhysicalRegionSize { get; set; }

        [Display(Name = "Text Size")]
        [ReadOnly(true)]
        public int TextSize { get; set; }

        [Display(Name = "Stack Size")]
        [ReadOnly(true)]
        public int StackSize { get; set; }

        [Display(Name = "Read-Only Address")]
        [ReadOnly(true)]
        public int ReadOnlyAddress { get; set; }

        [Display(Name = "Read-Only Physical Region Size")]
        [ReadOnly(true)]
        public int ReadOnlyPhysicalRegionSize { get; set; }

        [Display(Name = "Read-Only Size")]
        [ReadOnly(true)]
        public int ReadOnlySize { get; set; }

        [Display(Name = "Data Address")]
        [ReadOnly(true)]
        public int DataAddress { get; set; }

        [Display(Name = "Data Physical Region Size")]
        [ReadOnly(true)]
        public int DataPhysicalRegionSize { get; set; }

        [Display(Name = "Data Size")]
        [ReadOnly(true)]
        public int DataSize { get; set; }

        [Display(Name = "BSS Size")]
        [ReadOnly(true)]
        public int BssSize { get; set; }

        [Display(Name = "Save Data Size")]
        [ReadOnly(true)]
        public long SaveDataSize { get; set; }

        [Display(Name = "Jump ID")]
        [ReadOnly(true)]
        public long JumpId { get; set; }

        [Display(Name = "System Info Reserved")]
        [ReadOnly(true)]
        public string SystemInfoReserved { get; set; } = string.Empty;

        [Display(Name = "Dependency Module IDs")]
        [ReadOnly(true)]
        public string DependencyModuleIds { get; set; } = string.Empty;

        [Display(Name = "Local Program ID")]
        [ReadOnly(true)]
        public long LocalProgramId { get; set; }

        [Display(Name = "Core Version")]
        [ReadOnly(true)]
        public int CoreVersion { get; set; }

        [Display(Name = "Local Flag 0")]
        [ReadOnly(true)]
        public int LocalFlag0 { get; set; }

        [Display(Name = "Local Flag 1")]
        [ReadOnly(true)]
        public int LocalFlag1 { get; set; }

        [Display(Name = "Local Flag 2")]
        [ReadOnly(true)]
        public int LocalFlag2 { get; set; }

        [Display(Name = "Priority")]
        [ReadOnly(true)]
        public int Priority { get; set; }

        [Display(Name = "Resource Limit Category")]
        [ReadOnly(true)]
        public int ResourceLimitCategory { get; set; }

        [Display(Name = "Resource Limit Descriptors")]
        [ReadOnly(true)]
        public string ResourceLimitDescriptors { get; set; } = string.Empty;

        [Display(Name = "Storage Information")]
        [ReadOnly(true)]
        public string StorageInformation { get; set; } = string.Empty;

        [Display(Name = "Service Access Control")]
        [ReadOnly(true)]
        public string ServiceAccessControl { get; set; } = string.Empty;

        [Display(Name = "Extended Service Access Control")]
        [ReadOnly(true)]
        public string ExtendedServiceAccessControl { get; set; } = string.Empty;

        [Display(Name = "Local System Capabilities Reserved")]
        [ReadOnly(true)]
        public string LocalReserved { get; set; } = string.Empty;

        [Display(Name = "Kernel Capability Descriptors")]
        [ReadOnly(true)]
        public string KernelDescriptors { get; set; } = string.Empty;

        [Display(Name = "Kernel Capabilities Reserved")]
        [ReadOnly(true)]
        public string KernelReserved { get; set; } = string.Empty;

        [Display(Name = "ARM9 Access Control Version")]
        [ReadOnly(true)]
        public int Arm9Version { get; set; }

        [Display(Name = "ARM9 Descriptors")]
        [ReadOnly(true)]
        public string Arm9Descriptors { get; set; } = string.Empty;

        [Display(Name = "ARM9 Descriptors 2")]
        [ReadOnly(true)]
        public string Arm9Descriptors2 { get; set; } = string.Empty;

        [Display(Name = "Reserved 1")]
        [ReadOnly(true)]
        public string Reserved1 { get; set; } = string.Empty;

        [Display(Name = "Reserved 2")]
        [ReadOnly(true)]
        public int Reserved2 { get; set; }

        [Display(Name = "Access Desc Signature")]
        [ReadOnly(true)]
        public string AccessDescSignature { get; set; } = string.Empty;

        [Display(Name = "NCCH Header Public Key")]
        [ReadOnly(true)]
        public string NcchHdrPublicKey { get; set; } = string.Empty;

        [Display(Name = "ACI")]
        [ReadOnly(true)]
        public string Aci { get; set; } = string.Empty;

        private static string FormatBytes(byte[]? bytes)
        {
            return bytes == null ? string.Empty : Convert.ToHexString(bytes);
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => ApplicationTitle);
            yield return new CustomFormFieldDefinition(() => Flag, "hexinteger");
            yield return FormField(() => RemasterVersion);
            yield return new CustomFormFieldDefinition(() => TextAddress, "hexinteger");
            yield return new CustomFormFieldDefinition(() => TextPhysicalRegionSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => TextSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => StackSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => ReadOnlyAddress, "hexinteger");
            yield return new CustomFormFieldDefinition(() => ReadOnlyPhysicalRegionSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => ReadOnlySize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => DataAddress, "hexinteger");
            yield return new CustomFormFieldDefinition(() => DataPhysicalRegionSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => DataSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => BssSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => SaveDataSize, "hexinteger");
            yield return new CustomFormFieldDefinition(() => JumpId, "hexinteger");
            yield return FormField(() => SystemInfoReserved);
            yield return FormField(() => DependencyModuleIds);
            yield return new CustomFormFieldDefinition(() => LocalProgramId, "hexinteger");
            yield return new CustomFormFieldDefinition(() => CoreVersion, "hexinteger");
            yield return new CustomFormFieldDefinition(() => LocalFlag0, "hexinteger");
            yield return new CustomFormFieldDefinition(() => LocalFlag1, "hexinteger");
            yield return new CustomFormFieldDefinition(() => LocalFlag2, "hexinteger");
            yield return FormField(() => Priority);
            yield return FormField(() => ResourceLimitCategory);
            yield return FormField(() => ResourceLimitDescriptors);
            yield return FormField(() => StorageInformation);
            yield return FormField(() => ServiceAccessControl);
            yield return FormField(() => ExtendedServiceAccessControl);
            yield return FormField(() => LocalReserved);
            yield return FormField(() => KernelDescriptors);
            yield return FormField(() => KernelReserved);
            yield return FormField(() => Arm9Version);
            yield return FormField(() => Arm9Descriptors);
            yield return FormField(() => Arm9Descriptors2);
            yield return FormField(() => Reserved1);
            yield return new CustomFormFieldDefinition(() => Reserved2, "hexinteger");
            yield return FormField(() => AccessDescSignature);
            yield return FormField(() => NcchHdrPublicKey);
            yield return FormField(() => Aci);
        }
    }
}
