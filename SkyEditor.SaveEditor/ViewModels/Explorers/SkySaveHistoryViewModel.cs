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
    public class SkySaveHistoryViewModel : SectionViewModel
    {
        public SkySaveHistoryViewModel(SkySave model)
        {
            this.OriginalPlayerName = model.OriginalPlayerName;
            this.OriginalPartnerName = model.OriginalPartnerName;
            this.OriginalPlayerPokemon = new ExplorersPokemonIdViewModel(model.OriginalPlayerPokemon);
            this.OriginalPartnerPokemon = new ExplorersPokemonIdViewModel(model.OriginalPartnerPokemon);
        }

        public void UpdateModel(SkySave model)
        {
            model.OriginalPlayerName = this.OriginalPlayerName;
            model.OriginalPartnerName = this.OriginalPartnerName;
            model.OriginalPlayerPokemon = this.OriginalPlayerPokemon.ToModel();
            model.OriginalPartnerPokemon = this.OriginalPartnerPokemon.ToModel();
        }

        public override string? HeaderName => "skysaveviewmodel_history";

        [Display(Name = "Original Player Name")]
        public string OriginalPlayerName { get; set; }

        [Display(Name = "Original Partner Name")]
        public string OriginalPartnerName { get; set; }

        [Display(Name = "Original Player Pokemon")]
        public ExplorersPokemonIdViewModel OriginalPlayerPokemon { get; set; }

        [Display(Name = "Original Partner Pokemon")]
        public ExplorersPokemonIdViewModel OriginalPartnerPokemon { get; set; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => OriginalPlayerName);
            yield return FormField(() => OriginalPartnerName);
            yield return new CustomFormFieldDefinition(() => OriginalPlayerPokemon, nameof(ExplorersPokemonIdViewModel));
            yield return new CustomFormFieldDefinition(() => OriginalPartnerPokemon, nameof(ExplorersPokemonIdViewModel));
        }
    }
}
