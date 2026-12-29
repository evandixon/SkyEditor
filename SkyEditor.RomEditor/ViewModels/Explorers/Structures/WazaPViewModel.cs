using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Script;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class WazaPViewModel : ViewModel
    {
        public WazaPViewModel(WazaP model)
        {
            Moves = model.Moves.Select((m, idx) => new MoveViewModel
            {
                Index = idx,
                BasePower = m.BasePower,
                Type = m.Type,
                Category = m.Category.ToString(),
                BasePP = m.BasePP,
                MoveAccuracy = m.MoveAccuracy
            }).ToList();
        }

        public List<MoveViewModel> Moves { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return TableFieldDefinition.Create(() => Moves);
        }

        public class MoveViewModel : ViewModel
        {
            public int Index { get; set; }
            [Display(Name = "Base Power")] public int BasePower { get; set; }
            public int Type { get; set; }
            public string Category { get; set; } = string.Empty;
            [Display(Name = "Base PP")] public int BasePP { get; set; }
            public int MoveAccuracy { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Index);
                yield return FormField(() => BasePower);
                yield return FormField(() => Type);
                yield return new SingleSelectDropDownFormFieldDefinition(() => Category, Enum.GetNames<WazaP.MoveCategory>());
                yield return FormField(() => BasePP);
                yield return FormField(() => MoveAccuracy);
            }
        }
    }
}
