using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Rtdx;
using SkyEditor.RomEditor.Infrastructure;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Rtdx
{
    public class RtdxRomViewModel : ViewModel
    {
        public RtdxRomViewModel(RtdxRom model, IFileSystem? fileSystem = null)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            RomDirectory = model.RomDirectory;
            FileSystem = new SubdirectoryFileSystem(fileSystem ?? PhysicalFileSystem.Instance, model.RomDirectory);
            FilesTab = new NdsRomFilesViewModel(FileSystem);
            GeneralTab = new RtdxRomGeneralViewModel(model);
            Tabs = [GeneralTab, FilesTab];
        }

        private readonly RtdxRom model;

        public RtdxRom ToModel() => model;

        public string RomDirectory { get; }
        public IFileSystem FileSystem { get; }

        private RtdxRomGeneralViewModel GeneralTab { get; }
        private NdsRomFilesViewModel FilesTab { get; }
        public List<ViewModel> Tabs { get; }

        public override bool HideFieldNames => true;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }
    }
}
