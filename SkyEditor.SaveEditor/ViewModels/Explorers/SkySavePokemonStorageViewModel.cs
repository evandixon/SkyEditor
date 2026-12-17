using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    public class SkySavePokemonStorageViewModel : SectionViewModel
    {
        public SkySavePokemonStorageViewModel(SkySave model)
        {
            this.StoredPokemon = model.StoredPokemon.Select(p => new SkyStoredPokemonViewModel(p)).ToList();
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName => "skysaveviewmodel_storedpokemon";

        [Display(Name = "Stored Pokemon")]
        public List<SkyStoredPokemonViewModel> StoredPokemon { get; set; }

        public void UpdateModel(SkySave model)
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
