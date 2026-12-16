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
    public class SkySavePartyViewModel : SectionViewModel
    {
        public SkySavePartyViewModel(string name, List<SkyActivePokemon> activePokemon)
        {
            this.HeaderName = name;
            this.ActivePokemon = activePokemon.Select(p => new SkyActivePokemonViewModel(p)).ToList();
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName { get; }

        [Display(Name = "Active Pokemon")]
        public List<SkyActivePokemonViewModel> ActivePokemon { get; set; }

        public List<SkyActivePokemon> ToModel()
        {
            return ActivePokemon.Select(p => p.ToModel()).ToList();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => ActivePokemon, TableEditMode.Dialog);
        }
    }
}
