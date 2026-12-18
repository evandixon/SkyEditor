using Mimeo.DynamicUI;
using SkyEditor.Core;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd;
using SkyEditor.RomEditor.ViewModels.Nds;
using SkyEditor.RomEditor.Infrastructure;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PsmdRomViewModel : ViewModel
    {
        public PsmdRomViewModel(PsmdRom model, IFileSystem? fileSystem = null, SkyEditorOptions? options = null)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            RomDirectory = model.RomDirectory;
            FileSystem = new SubdirectoryFileSystem(fileSystem ?? PhysicalFileSystem.Instance, model.RomDirectory);
            GeneralTab = new PsmdRomGeneralViewModel(model);
            FilesTab = new NdsRomFilesViewModel(FileSystem);
            Tabs = options?.DeveloperMode == true ? [GeneralTab, FilesTab] : [GeneralTab];
        }

        private readonly PsmdRom model;

        public PsmdRom ToModel() => model;

        public string RomDirectory { get; }
        public IFileSystem FileSystem { get; }

        private PsmdRomGeneralViewModel GeneralTab { get; }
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
