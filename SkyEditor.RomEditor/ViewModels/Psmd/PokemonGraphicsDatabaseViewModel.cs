using Mimeo.DynamicUI;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Domain.Psmd.Constants;
using SkyEditor.RomEditor.Domain.Psmd.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PokemonGraphicsDatabaseViewModel : ViewModel
    {
        public PokemonGraphicsDatabaseViewModel(PokemonGraphicsDatabase model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            Entries = model.Entries.Select((e, idx) => new EntryViewModel
            {
                Index = idx,
                BgrsFilename = e.BgrsFilename,
                SecondaryBgrsFilename = e.SecondaryBgrsFilename,
                PortraitName = e.PortraitName
            }).ToList();
        }

        private readonly PokemonGraphicsDatabase model;
        public List<EntryViewModel> Entries { get; }

        public PokemonGraphicsDatabase ToModel()
        {
            for (int i = 0; i < Math.Min(Entries.Count, model.Entries.Count); i++)
            {
                model.Entries[i].BgrsFilename = Entries[i].BgrsFilename;
                model.Entries[i].SecondaryBgrsFilename = Entries[i].SecondaryBgrsFilename;
                model.Entries[i].PortraitName = Entries[i].PortraitName;
            }
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Entries);
        }

        public class EntryViewModel : ViewModel
        {
            public int Index { get; set; }
            [Display(Name = "Primary BGRS")] public string BgrsFilename { get; set; } = string.Empty;
            [Display(Name = "Secondary BGRS")] public string SecondaryBgrsFilename { get; set; } = string.Empty;
            [Display(Name = "Portrait Name")] public string PortraitName { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => BgrsFilename);
                yield return FormField(() => SecondaryBgrsFilename);
                yield return FormField(() => PortraitName);
            }
        }
    }
}
