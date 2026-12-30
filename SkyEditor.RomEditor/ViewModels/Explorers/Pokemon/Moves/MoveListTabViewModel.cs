using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Moves
{
    public class MoveListTabViewModel : SectionViewModel
    {
        protected readonly PokemonFormViewModel Form;
        protected readonly bool IsEditable;
        protected readonly List<ListItem> MoveOptions;
        private readonly List<ushort>? _moves;

        protected MoveListTabViewModel(PokemonFormViewModel form, string headerName, bool isEditable)
        {
            Form = form ?? throw new ArgumentNullException(nameof(form));
            HeaderName = headerName;
            IsEditable = isEditable;
            MoveOptions = BuildMoveOptions(form.Parent.Rom);
        }

        public MoveListTabViewModel(PokemonFormViewModel form, string headerName, List<ushort>? moves, bool isEditable)
            : this(form, headerName, isEditable)
        {
            _moves = moves;
            if (_moves != null)
            {
                foreach (ushort moveId in _moves)
                {
                    Entries.Add(new MoveRow(MoveOptions)
                    {
                        MoveId = moveId.ToString()
                    });
                }
            }
        }

        public override string? HeaderName { get; }
        public override bool HideFieldNames => true;
        public List<MoveRow> Entries { get; } = [];

        internal static List<ListItem> BuildMoveOptions(ExplorersSkyRomViewModel rom)
        {
            var moveNames = rom.PrimaryLanguage?.GetStringBlock(LanguageStringBlock.MoveNames);
            int count = moveNames?.Count ?? 559;
            var list = new List<ListItem>(count);
            for (int i = 0; i < count; i++)
            {
                string name = moveNames != null && i < moveNames.Count ? moveNames[i] : $"Move {i}";
                list.Add(new ListItem($"{i}: {name}", i.ToString()));
            }
            return list;
        }

        public virtual void CommitToModel()
        {
            if (!IsEditable || _moves == null)
            {
                return;
            }

            _moves.Clear();
            _moves.AddRange(Entries
                .Select(r => ushort.TryParse(r.MoveId, out ushort id) ? id : (ushort)0));
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return IsEditable
                ? Table(() => Entries, TableEditMode.FullInline)
                : TableFieldDefinition.Create(() => Entries);
        }

        public class MoveRow : ViewModel
        {
            private readonly List<ListItem> _moveOptions;

            public MoveRow() : this([])
            {
            }

            public MoveRow(List<ListItem> moveOptions)
            {
                _moveOptions = moveOptions;
            }

            [Display(Name = "Move")] public string MoveId { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return new SingleSelectDropDownFormFieldDefinition(() => MoveId, _moveOptions);
            }
        }
    }
}
