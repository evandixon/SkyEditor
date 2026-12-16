using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.ViewModels.Ctr
{
    public class ThreeDsRomFilesViewModel : SectionViewModel
    {
        public ThreeDsRomFilesViewModel(IFileSystem fileSystem)
        {
            FileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
        }

        public override string? HeaderName => "threedsromviewmodel_files";

        public override bool HideFieldNames => true;

        public IFileSystem FileSystem { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => FileSystem, nameof(IFileSystem));
        }
    }
}
