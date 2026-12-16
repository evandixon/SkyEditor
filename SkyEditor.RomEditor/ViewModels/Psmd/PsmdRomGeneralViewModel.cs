using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Psmd;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PsmdRomGeneralViewModel : SectionViewModel
    {
        public PsmdRomGeneralViewModel(PsmdRom model)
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
