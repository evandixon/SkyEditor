using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class CteImageViewModel : ViewModel
    {
        public CteImageViewModel(CteImage model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Width = model.ContainedImage?.Width ?? 0;
            Height = model.ContainedImage?.Height ?? 0;
        }

        private readonly CteImage model;

        public int Width { get; }
        public int Height { get; }

        public CteImage ToModel() => model;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => Width, readOnly: true);
            yield return FormField(() => Height, readOnly: true);
        }
    }
}
