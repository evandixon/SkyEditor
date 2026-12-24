using Mimeo.DynamicUI;
using SkyEditor.Core;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.NdsToolkit.Subtypes;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.ViewModels.Nds
{
    public class NdsRomViewModel : ViewModel, IUnpackableRomViewModel, IDisposable
    {
        public NdsRomViewModel(NdsRom model, SkyEditorOptions? options = null)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));

            General = new NdsRomOverviewViewModel(model);
            Details = new NdsRomGeneralViewModel(model.Header);
            Files = new NdsRomFilesViewModel(model.FileSystem);
            Tabs = options?.DeveloperMode == true ? [General, Details, Files] : [General];
        }

        protected readonly NdsRom model;

        public virtual NdsRom ToModel()
        {
            if (model.FileSystem.FileExists("/header.bin"))
            {
                var headerBytes = model.FileSystem.ReadAllBytes("/header.bin");
                var headerData = new BinaryFile(headerBytes);
                var writableHeader = new NdsHeader(headerData);
                Details.UpdateModel(writableHeader);

                using var stream = model.FileSystem.OpenFileWriteOnly("/header.bin");
                stream.SetLength(0);
                var updatedBytes = headerData.ReadArray();
                stream.Write(updatedBytes, 0, updatedBytes.Length);
            }

            return model;
        }

        public override bool HideFieldNames => true;

        private NdsRomOverviewViewModel General { get; }
        private NdsRomGeneralViewModel Details { get; }
        private NdsRomFilesViewModel Files { get; }

        public List<ViewModel> Tabs { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }

        public Task Unpack(string directoryName, ProgressReportToken? progressReportToken = null)
        {
            return Unpack(directoryName, new PhysicalFileSystem(), progressReportToken);
        }

        public Task Unpack(string directoryName, IFileSystem fileSystem, ProgressReportToken? progressReportToken = null)
        {
            return ToModel().Unpack(directoryName, fileSystem, progressReportToken);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                model.Dispose();
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
