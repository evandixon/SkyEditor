using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Domain.Gti.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Gti
{
    public class CodeBinGtiUSViewModel : ViewModel, IDisposable
    {
        public CodeBinGtiUSViewModel(CodeBinGtiUS model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
        }

        private readonly CodeBinGtiUS model;

        [Display(Name = "Starter 1 (Snivy/etc.)")] public int? Starter1 { get; set; }
        [Display(Name = "Starter 39")] public int? Starter39 { get; set; }
        [Display(Name = "Starter 42")] public int? Starter42 { get; set; }
        [Display(Name = "Starter 45")] public int? Starter45 { get; set; }
        [Display(Name = "Starter 122")] public int? Starter122 { get; set; }

        public async Task<CodeBinGtiUS> ApplyToModelAsync()
        {
            if (Starter1.HasValue) await model.SetStarter1((short)Starter1.Value).ConfigureAwait(false);
            if (Starter39.HasValue) await model.SetStarter39((short)Starter39.Value).ConfigureAwait(false);
            if (Starter42.HasValue) await model.SetStarter42((short)Starter42.Value).ConfigureAwait(false);
            if (Starter45.HasValue) await model.SetStarter45((short)Starter45.Value).ConfigureAwait(false);
            if (Starter122.HasValue) await model.SetStarter122((short)Starter122.Value).ConfigureAwait(false);
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => Starter1);
            yield return FormField(() => Starter39);
            yield return FormField(() => Starter42);
            yield return FormField(() => Starter45);
            yield return FormField(() => Starter122);
        }

        public void Dispose()
        {
            model.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
