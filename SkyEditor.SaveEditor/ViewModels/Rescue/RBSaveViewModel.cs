using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Rescue;
using System.Collections.Generic;

namespace SkyEditor.SaveEditor.ViewModels.Rescue
{
    public class RBSaveViewModel : ViewModel
    {
        public RBSaveViewModel(RBSave model)
        {
            this.model = model;

            this.General = new RBSaveGeneralViewModel(model);
            this.HeldItems = new RBSaveHeldItemsViewModel("rbsaveviewmodel_helditems", model.HeldItems);
            this.StoredItems = new RBSaveStoredItemsViewModel("rbsaveviewmodel_storeditems", model.StoredItems);
            this.StoredPokemon = new RBSavePokemonStorageViewModel(model);

            this.Tabs = [General, HeldItems, StoredItems, StoredPokemon];
        }

        private readonly RBSave model;

        public RBSave ToModel()
        {
            this.General.UpdateModel(model);
            model.HeldItems = this.HeldItems.ToModel();
            model.StoredItems = this.StoredItems.ToModel();
            this.StoredPokemon.UpdateModel(model);

            return this.model;
        }

        public override bool HideFieldNames => true;

        private RBSaveGeneralViewModel General { get; }
        private RBSaveHeldItemsViewModel HeldItems { get; }
        private RBSaveStoredItemsViewModel StoredItems { get; }
        private RBSavePokemonStorageViewModel StoredPokemon { get; }

        public List<ViewModel> Tabs { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Left
            };
        }
    }
}
