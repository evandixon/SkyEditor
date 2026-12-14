using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class ActorDataInfoViewModel : ViewModel
    {
        public ActorDataInfoViewModel(ActorDataInfo model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Entries = model.Entries.Select(e => new EntryViewModel { Name = e.Name, PokemonID = e.PokemonID }).ToList();
        }

        private readonly ActorDataInfo model;
        public List<EntryViewModel> Entries { get; }

        public ActorDataInfo ToModel()
        {
            for (int i = 0; i < Math.Min(Entries.Count, model.Entries.Count); i++)
            {
                model.Entries[i].Name = Entries[i].Name;
                model.Entries[i].PokemonID = (short)Entries[i].PokemonID;
            }
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            public string Name { get; set; } = string.Empty;
            [Display(Name = "Pokemon ID")] public int PokemonID { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Name);
                yield return FormField(() => PokemonID);
            }
        }
    }
}
