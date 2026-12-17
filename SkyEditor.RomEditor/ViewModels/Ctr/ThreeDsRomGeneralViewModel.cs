using Mimeo.DynamicUI;
using SkyEditor.CtrToolkit;

namespace SkyEditor.RomEditor.ViewModels.Ctr
{
    public class ThreeDsRomGeneralViewModel : SectionViewModel
    {
        public ThreeDsRomGeneralViewModel(ThreeDsRom model, CtrRomFormat format)
        {
            Rom = model ?? throw new ArgumentNullException(nameof(model));
            Format = format;
        }

        public ThreeDsRom Rom { get; }

        public CtrRomFormat Format { get; }

        public string GameCode => Rom.GetPartitionOrDefault(0)?.Header?.ProgramId.ToString("X16") ?? string.Empty;

        public string ProductCode => Rom.GetPartitionOrDefault(0)?.Header?.ProductCode ?? string.Empty;

        public override string? HeaderName => "General";

        public override bool HideFieldNames => true;

        public ThreeDsRomGeneralViewModel Self => this;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(ThreeDsRomGeneralViewModel));
        }
    }
}
