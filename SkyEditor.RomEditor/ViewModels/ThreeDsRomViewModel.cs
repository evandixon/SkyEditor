using Mimeo.DynamicUI;
using SkyEditor.CtrToolkit;

namespace SkyEditor.RomEditor.ViewModels
{
    public class ThreeDsRomViewModel : ViewModel, IDisposable
    {
        public ThreeDsRomViewModel(ThreeDsRom model, CtrRomFormat format = CtrRomFormat.Ncsd)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Format = format;

            Files = new ThreeDsRomFilesViewModel(model.FileSystem);
            Tabs = [Files];
        }

        private readonly ThreeDsRom model;

        public CtrRomFormat Format { get; }

        public ThreeDsRom ToModel()
        {
            return model;
        }

        public override bool HideFieldNames => true;

        private ThreeDsRomFilesViewModel Files { get; }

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
