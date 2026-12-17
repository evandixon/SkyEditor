using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Domain.Rtdx;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Rtdx
{
    public class RtdxRomGeneralViewModel : SectionViewModel
    {
        public RtdxRomGeneralViewModel(RtdxRom model)
        {
            RomDirectory = model.RomDirectory;
        }

        public override string? HeaderName => "General";

        [Display(Name = "ROM Directory")]
        public string RomDirectory { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => RomDirectory, readOnly: true);
        }
    }
}
