using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Domain.Rtdx;
using SkyEditor.RomEditor.Domain.Rtdx.Models;

namespace SkyEditor.RomEditor.ViewModels.Rtdx
{
    public class RtdxStarterCollectionViewModel : SectionViewModel
    {
        public RtdxStarterCollectionViewModel(IStarterCollection starterCollection, ICommonStrings commonStrings)
        {
            if (starterCollection == null)
            {
                throw new ArgumentNullException(nameof(starterCollection));
            }

            Starters = starterCollection.Starters
                .Select(s => new RtdxStarterViewModel(s, commonStrings))
                .ToList();
            selectedStarter = Starters.FirstOrDefault();
        }

        private RtdxStarterViewModel? selectedStarter;

        public override string? HeaderName => "Starters";

        public override bool HideFieldNames => true;

        // Workaround for DynamicUI requirements
        public RtdxStarterCollectionViewModel Self => this;

        public IReadOnlyList<RtdxStarterViewModel> Starters { get; }

        public RtdxStarterViewModel? SelectedStarter
        {
            get => selectedStarter;
            set
            {
                if (selectedStarter != value)
                {
                    selectedStarter = value;
                    RaisePropertyChanged(nameof(SelectedStarter));
                }
            }
        }

        /// <summary>
        /// Signals that properties on the model were changed and the view model should emit property changed events where appropriate
        /// </summary>
        public void ReloadFromModel()
        {
            foreach (var starter in Starters)
            {
                starter.ReloadFromModel();
            }
            SelectedStarter?.ReloadFromModel();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(RtdxStarterCollectionViewModel));
        }
    }
}
