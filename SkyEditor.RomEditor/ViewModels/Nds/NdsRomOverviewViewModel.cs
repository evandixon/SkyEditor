using Mimeo.DynamicUI;
using SkyEditor.NdsToolkit;

namespace SkyEditor.RomEditor.ViewModels.Nds
{
    public class NdsRomOverviewViewModel : SectionViewModel
    {
        public NdsRomOverviewViewModel(NdsRom model)
        {
            Rom = model ?? throw new ArgumentNullException(nameof(model));
        }

        public NdsRom Rom { get; }

        public string GameTitle => Rom.Header?.GameTitle?.TrimEnd('\0') ?? string.Empty;

        public string GameCode => Rom.Header?.GameCode?.TrimEnd('\0') ?? string.Empty;

        public override string? HeaderName => "General";

        public override bool HideFieldNames => true;

        public NdsRomOverviewViewModel Self => this;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(NdsRomOverviewViewModel));
        }
    }
}
