using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Rescue.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Rescue
{
    public class SBinViewModel : ViewModel
    {
        public SBinViewModel(SBin model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            FileSystem = new InMemoryFileSystem();
            foreach (var kvp in model.Files)
            {
                FileSystem.WriteAllBytes("/" + kvp.Key, kvp.Value);
            }
        }

        private readonly SBin model;

        public IFileSystem FileSystem { get; }

        public SBin ToModel()
        {
            model.Files.Clear();
            foreach (var file in FileSystem.GetFiles("/", "*", true))
            {
                model.Files[file.TrimStart('/')] = FileSystem.ReadAllBytes(file);
            }
            return model;
        }

        public override bool HideFieldNames => true;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => FileSystem, nameof(IFileSystem));
        }
    }
}
