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
    public class ExplorersPokemonIdViewModel : ViewModel
    {
        public ExplorersPokemonIdViewModel(ExplorersPokemonId id)
        {
            PokemonId = id.ID.ToString();
            IsFemale = id.IsFemale;
        }

        public ExplorersPokemonId ToModel()
        {
            return new ExplorersPokemonId(int.Parse(PokemonId), IsFemale);
        }

        [Display(Name = "Pokemon")]
        public string PokemonId { get; set; }

        [Display(Name = "Is Female")]
        public bool IsFemale { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new SingleSelectDropDownFormFieldDefinition(() => PokemonId, 
                Lists.ExplorersPokemon.Select(p => new ListItem(p.Value, p.Key.ToString())).ToList());
            yield return FormField(() => IsFemale);
        }
    }
}
