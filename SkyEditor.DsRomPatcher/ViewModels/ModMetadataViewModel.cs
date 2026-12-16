using Mimeo.DynamicUI;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.DsRomPatcher.ViewModels
{
    public class ModMetadataViewModel : SectionViewModel
    {
        public ModMetadataViewModel()
        {
        }

        public ModMetadataViewModel(ModMetadata metadata)
        {
            if (metadata == null)
            {
                return;
            }

            ID = metadata.ID ?? string.Empty;
            Name = metadata.Name ?? string.Empty;
            Version = metadata.Version ?? string.Empty;
            Author = metadata.Author ?? string.Empty;
            Description = metadata.Description ?? string.Empty;
            UpdateUrl = metadata.UpdateUrl ?? string.Empty;
            GameCodes = metadata.GameCodes?.ToList() ?? [];
            DependenciesBefore = metadata.DependenciesBefore?.ToList() ?? [];
            DependenciesAfter = metadata.DependenciesAfter?.ToList() ?? [];
        }

        public override string? HeaderName => "Metadata";

        [Display(Name = "Mod ID")]
        public string ID { get; set; } = string.Empty;

        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Version")]
        public string Version { get; set; } = "1.0.0";

        [Display(Name = "Author")]
        public string Author { get; set; } = string.Empty;

        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Update URL")]
        public string UpdateUrl { get; set; } = string.Empty;

        [Display(Name = "Game Codes")]
        public List<string> GameCodes { get; set; } = [];

        [Display(Name = "Dependencies (Before)")]
        public List<string> DependenciesBefore { get; set; } = [];

        [Display(Name = "Dependencies (After)")]
        public List<string> DependenciesAfter { get; set; } = [];

        public void EnsureGameCode(string gameCode)
        {
            if (!string.IsNullOrWhiteSpace(gameCode) &&
                !GameCodes.Contains(gameCode, StringComparer.OrdinalIgnoreCase))
            {
                GameCodes.Add(gameCode);
            }
        }

        public ModMetadata ToModMetadata()
        {
            return new ModMetadata
            {
                ID = ID,
                Name = Name,
                Version = Version,
                Author = Author,
                Description = Description,
                UpdateUrl = UpdateUrl,
                GameCodes = GameCodes.Where(s => !string.IsNullOrWhiteSpace(s)).ToList(),
                DependenciesBefore = DependenciesBefore.Where(s => !string.IsNullOrWhiteSpace(s)).ToList(),
                DependenciesAfter = DependenciesAfter.Where(s => !string.IsNullOrWhiteSpace(s)).ToList()
            };
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => ID);
            yield return FormField(() => Name);
            yield return FormField(() => Version);
            yield return FormField(() => Author);
            yield return FormField(() => Description);
            yield return FormField(() => UpdateUrl);
            yield return Table(() => GameCodes);
            yield return Table(() => DependenciesBefore);
            yield return Table(() => DependenciesAfter);
        }
    }
}
