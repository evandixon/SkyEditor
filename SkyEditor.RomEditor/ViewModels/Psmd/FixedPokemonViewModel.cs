using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class FixedPokemonViewModel : ViewModel
    {
        public FixedPokemonViewModel(FixedPokemon model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Entries = model.Entries.Select((e, idx) => new EntryViewModel(e, idx)).ToList();
        }

        private readonly FixedPokemon model;
        public List<EntryViewModel> Entries { get; }

        public FixedPokemon ToModel()
        {
            foreach (var item in Entries)
            {
                item.ApplyToModel();
            }
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            public EntryViewModel(FixedPokemon.PokemonEntry entry, int index)
            {
                this.entry = entry;
                Index = index;
                PokemonID = entry.PokemonID;
                if (entry is FixedPokemon.PokemonEntryPsmd psmd)
                {
                    Level = psmd.Level;
                    Move1 = psmd.Move1;
                    Move2 = psmd.Move2;
                    Move3 = psmd.Move3;
                    Move4 = psmd.Move4;
                }
            }

            private readonly FixedPokemon.PokemonEntry entry;
            public int Index { get; }
            [Display(Name = "Pokemon ID")] public int PokemonID { get; set; }
            public int Level { get; set; }
            public int Move1 { get; set; }
            public int Move2 { get; set; }
            public int Move3 { get; set; }
            public int Move4 { get; set; }

            public void ApplyToModel()
            {
                entry.PokemonID = (short)PokemonID;
                if (entry is FixedPokemon.PokemonEntryPsmd psmd)
                {
                    psmd.Level = (byte)Level;
                    psmd.Move1 = (ushort)Move1;
                    psmd.Move2 = (ushort)Move2;
                    psmd.Move3 = (ushort)Move3;
                    psmd.Move4 = (ushort)Move4;
                }
            }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index, readOnly: true);
                yield return FormField(() => PokemonID);
                yield return FormField(() => Level);
                yield return FormField(() => Move1);
                yield return FormField(() => Move2);
                yield return FormField(() => Move3);
                yield return FormField(() => Move4);
            }
        }
    }
}
