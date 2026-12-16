using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.ViewModels.Nds
{
    public class NdsRomFilesViewModel : SectionViewModel
    {
        public NdsRomFilesViewModel(IFileSystem fileSystem)
        {
            FileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
        }

        public override string? HeaderName => "ndsromviewmodel_files";

        public override bool HideFieldNames => true;

        public IFileSystem FileSystem { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => FileSystem, nameof(IFileSystem));
        }
    }
}
