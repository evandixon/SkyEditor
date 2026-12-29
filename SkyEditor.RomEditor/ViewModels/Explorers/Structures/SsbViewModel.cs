using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class SsbViewModel : ViewModel
    {
        public SsbViewModel(Ssb model)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            IsMultiLang = model.IsMultiLang;
            Commands = model.Commands.Select((c, idx) => new CommandViewModel
            {
                Index = idx,
                Description = c.ToString() ?? c.GetType().Name
            }).ToList();
        }

        private readonly Ssb model;

        [Display(Name = "Multi-Language")] public bool IsMultiLang { get; }
        public List<CommandViewModel> Commands { get; }

        public Ssb ToModel() => model;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new FormFieldDefinition(FormFieldType.Checkbox, () => IsMultiLang);
            yield return TableFieldDefinition.Create(() => Commands);
        }

        public class CommandViewModel : ViewModel
        {
            public int Index { get; set; }
            public string Description { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => Description);
            }
        }
    }
}
