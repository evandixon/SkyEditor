using Mimeo.DynamicUI;
using SkyEditor.Core;
using SkyEditor.CtrToolkit;
using SkyEditor.IO.FileSystem;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.ViewModels.Ctr
{
    public class ThreeDsRomViewModel : ViewModel, IUnpackableRomViewModel, IDisposable
    {
        public ThreeDsRomViewModel(ThreeDsRom model, CtrRomFormat format = CtrRomFormat.Ncsd, SkyEditorOptions? options = null)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Format = format;

            General = new ThreeDsRomGeneralViewModel(model, format);
            Files = new ThreeDsRomFilesViewModel(model.FileSystem);
            Partitions = new ThreeDsRomPartitionsViewModel(model.Partitions);
            Tabs = options?.DeveloperMode == true ? [General, Files, Partitions] : [General];
        }

        private readonly ThreeDsRom model;

        public CtrRomFormat Format { get; }

        public ThreeDsRom ToModel()
        {
            return model;
        }

        public override bool HideFieldNames => true;

        private ThreeDsRomGeneralViewModel General { get; }
        private ThreeDsRomFilesViewModel Files { get; }
        private ThreeDsRomPartitionsViewModel Partitions { get; }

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
            return ToModel().Unpack(directoryName, progressReportToken);
        }

        public Task Unpack(string directoryName, IFileSystem fileSystem, ProgressReportToken? progressReportToken = null)
        {
            return ToModel().Unpack(directoryName, fileSystem, progressReportToken);
        }

        public virtual Task PrepareForSaveAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            model.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
