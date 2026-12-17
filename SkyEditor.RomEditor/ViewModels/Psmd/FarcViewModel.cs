using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class FarcViewModel : ViewModel, IDisposable
    {
        public FarcViewModel(Farc model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
        }

        private readonly Farc model;
        public IFileSystem FileSystem => model;

        public Farc ToModel() => model;

        public override bool HideFieldNames => true;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => FileSystem, nameof(IFileSystem));
        }

        public void Dispose()
        {
            model.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
