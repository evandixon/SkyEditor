using Mimeo.DynamicUI;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SkyEditor.SaveEditor.ViewModels.Explorers
{
    public class TDSavePartyViewModel : SectionViewModel
    {
        public TDSavePartyViewModel(string name, List<TDActivePokemon> activePokemon)
        {
            this.HeaderName = name;
            this.ActivePokemon = activePokemon.Select(p => new TDActivePokemonViewModel(p)).ToList();
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName { get; }

        [Display(Name = "Active Pokemon")]
        public List<TDActivePokemonViewModel> ActivePokemon { get; set; }

        public List<TDActivePokemon> ToModel()
        {
            return ActivePokemon.Select(p => p.ToModel()).ToList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => ActivePokemon, TableEditMode.Dialog);
        }
    }
}
