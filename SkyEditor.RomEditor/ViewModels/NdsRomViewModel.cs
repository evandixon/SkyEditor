using Mimeo.DynamicUI;
using SkyEditor.IO.Binary;
using SkyEditor.NdsToolkit;
using SkyEditor.NdsToolkit.Subtypes;

namespace SkyEditor.RomEditor.ViewModels
{
    public class NdsRomViewModel : ViewModel, IDisposable
    {
        public NdsRomViewModel(NdsRom model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));

            General = new NdsRomGeneralViewModel(model.Header);
            Files = new NdsRomFilesViewModel(model.FileSystem);
            Tabs = [General, Files];
        }

        protected readonly NdsRom model;

        public NdsRom ToModel()
        {
            if (model.FileSystem.FileExists("/header.bin"))
            {
                var headerBytes = model.FileSystem.ReadAllBytes("/header.bin");
                var headerData = new BinaryFile(headerBytes);
                var writableHeader = new NdsHeader(headerData);
                General.UpdateModel(writableHeader);

                using var stream = model.FileSystem.OpenFileWriteOnly("/header.bin");
                stream.SetLength(0);
                var updatedBytes = headerData.ReadArray();
                stream.Write(updatedBytes, 0, updatedBytes.Length);
            }

            return model;
        }

        public override bool HideFieldNames => true;

        private NdsRomGeneralViewModel General { get; }
        private NdsRomFilesViewModel Files { get; }

        public List<ViewModel> Tabs { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }

        public void Dispose()
        {
            model.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
