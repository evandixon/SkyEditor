using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.SaveEditor.ViewModels
{
    public class SkySavePokemonStorageViewModel : SectionViewModel
    {
        public SkySavePokemonStorageViewModel(SkySave model)
        {
            this.StoredPlayerPartner = model.StoredPokemon.Take(2).Select(p => new SkyStoredPokemonViewModel(p)).ToList();
            this.StoredSpEpisodePokemon = model.StoredPokemon.Skip(2).Take(3).Select(p => new SkyStoredPokemonViewModel(p)).ToList();
            this.StoredPokemon = model.StoredPokemon.Skip(5).Select(p => new SkyStoredPokemonViewModel(p)).ToList();
        }

        public override string? HeaderName => "skysaveviewmodel_storedpokemon";

        [Display(Name = "Stored Player & Partner")]
        public List<SkyStoredPokemonViewModel> StoredPlayerPartner { get; set; }

        [Display(Name = "Stored Sp. Episode Pokemon")]
        public List<SkyStoredPokemonViewModel> StoredSpEpisodePokemon { get; set; }

        [Display(Name = "Stored Pokemon")]
        public List<SkyStoredPokemonViewModel> StoredPokemon { get; set; }

        public void UpdateModel(SkySave model)
        {
            model.StoredPokemon = StoredPlayerPartner
                .Concat(StoredSpEpisodePokemon)
                .Concat(StoredPokemon)
                .Select(p => p.ToModel())
                .ToList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => StoredPlayerPartner, TableEditMode.Dialog);
            yield return Table(() => StoredSpEpisodePokemon, TableEditMode.Dialog);
            yield return Table(() => StoredPokemon, TableEditMode.Dialog);
        }
    }
}
