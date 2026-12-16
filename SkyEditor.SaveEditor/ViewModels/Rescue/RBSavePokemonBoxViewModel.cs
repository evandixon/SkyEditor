using Mimeo.DynamicUI;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.SaveEditor.ViewModels.Rescue
{
    public class RBSavePokemonBoxViewModel : SectionViewModel
    {
        public RBSavePokemonBoxViewModel(string name, List<RBStoredPokemonViewModel> pokemon)
        {
            this.HeaderName = name;
            this.Pokemon = pokemon;
        }

        public override bool HideFieldNames => true;
        public override string? HeaderName { get; }

        [Display(Name = "Pokemon")]
        public List<RBStoredPokemonViewModel> Pokemon { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Pokemon, TableEditMode.Dialog);
        }
    }
}
