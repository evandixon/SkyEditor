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
            _pokemonId = id.ID.ToString();
            _isFemale = id.IsFemale;
        }

        public ExplorersPokemonId ToModel()
        {
            return new ExplorersPokemonId(int.Parse(PokemonId), IsFemale);
        }

        [Display(Name = "Pokemon")]
        public string PokemonId
        {
            get => _pokemonId;
            set
            {
                if (_pokemonId == value) return;
                _pokemonId = value;
                RaisePropertyChanged(nameof(PokemonId));
            }
        }
        private string _pokemonId;

        [Display(Name = "Is Female")]
        public bool IsFemale
        {
            get => _isFemale;
            set
            {
                if (_isFemale == value) return;
                _isFemale = value;
                RaisePropertyChanged(nameof(IsFemale));
            }
        }
        private bool _isFemale;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new SingleSelectDropDownFormFieldDefinition(() => PokemonId, 
                Lists.ExplorersPokemon.Select(p => new ListItem(p.Value, p.Key.ToString())).ToList());
            yield return FormField(() => IsFemale);
        }
    }
}
