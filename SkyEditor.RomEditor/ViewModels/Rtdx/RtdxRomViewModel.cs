using Mimeo.DynamicUI;
using SkyEditor.Core;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Rtdx;
using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.RomEditor.ViewModels.Nds;

namespace SkyEditor.RomEditor.ViewModels.Rtdx
{
    public class RtdxRomViewModel : ViewModel
    {
        public RtdxRomViewModel(RtdxRom model, IFileSystem? fileSystem = null, SkyEditorOptions? options = null)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            RomDirectory = model.RomDirectory;
            FileSystem = new SubdirectoryFileSystem(fileSystem ?? PhysicalFileSystem.Instance, model.RomDirectory);
            FilesTab = new NdsRomFilesViewModel(FileSystem);
            GeneralTab = new RtdxRomGeneralViewModel(model);
            StartersTab = new RtdxStarterCollectionViewModel(model.GetStarters(), model.GetCommonStrings());
            Tabs = options?.DeveloperMode == true 
                ? [GeneralTab, StartersTab, FilesTab] 
                : [GeneralTab, StartersTab];
        }

        private readonly RtdxRom model;

        public RtdxRom ToModel() => model;

        public string RomDirectory { get; }
        public IFileSystem FileSystem { get; }

        private RtdxRomGeneralViewModel GeneralTab { get; }
        private RtdxStarterCollectionViewModel StartersTab { get; }
        private NdsRomFilesViewModel FilesTab { get; }
        public List<ViewModel> Tabs { get; }

        /// <summary>
        /// Signals that properties on the model were changed and the view model should emit property changed events where appropriate
        /// </summary>
        public void ReloadFromModel()
        {
            StartersTab.ReloadFromModel();
        }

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
