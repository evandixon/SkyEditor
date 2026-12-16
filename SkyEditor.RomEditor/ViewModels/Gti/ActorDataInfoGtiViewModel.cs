using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Gti.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Gti
{
    public class ActorDataInfoGtiViewModel : ViewModel
    {
        public ActorDataInfoGtiViewModel(ActorDataInfoGti model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Entries = model.Entries.Select(e => new EntryViewModel { ActorName = e.ActorName, PokemonID = e.PokemonID }).ToList();
        }

        private readonly ActorDataInfoGti model;
        public List<EntryViewModel> Entries { get; set; }

        public ActorDataInfoGti ToModel()
        {
            model.Entries = Entries.Select(e => new ActorDataInfoGti.Entry
            {
                ActorName = e.ActorName,
                PokemonID = e.PokemonID
            }).ToList();
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            [Display(Name = "Actor Name")] public string ActorName { get; set; } = string.Empty;
            [Display(Name = "Pokemon ID")] public int PokemonID { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => ActorName);
                yield return FormField(() => PokemonID);
            }
        }
    }
}
