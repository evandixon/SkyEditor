using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    public class TDSavePokemonStorageViewModel : SectionViewModel
    {
        public TDSavePokemonStorageViewModel(TDSave model)
        {
            this.StoredPokemon = model.StoredPokemon.Select(p => new TDStoredPokemonViewModel(p)).ToList();
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName => "tdsaveviewmodel_storedpokemon";

        [Display(Name = "Stored Pokemon")]
        public List<TDStoredPokemonViewModel> StoredPokemon { get; set; }

        public void UpdateModel(TDSave model)
        {
            model.StoredPokemon = StoredPokemon
                .Select(p => p.ToModel())
                .ToList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => StoredPokemon, TableEditMode.Dialog);
        }
    }
}
