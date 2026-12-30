using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Moves
{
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

    public abstract class MoveListTabViewModel<TRow> : SectionViewModel where TRow : MoveRow
    {
        protected readonly List<ListItem> MoveOptions;

        protected MoveListTabViewModel(string headerName, LanguageString? primaryLanguage)
        {
            HeaderName = headerName;
            MoveOptions = BuildMoveOptions(primaryLanguage);
        }

        public override string? HeaderName { get; }
        public override bool HideFieldNames => true;
        public List<TRow> Entries { get; } = [];

        internal static List<ListItem> BuildMoveOptions(LanguageString? primaryLanguage)
        {
            var moveNames = primaryLanguage?.GetStringBlock(LanguageStringBlock.MoveNames);
            int count = moveNames?.Count ?? 559;
            var list = new List<ListItem>(count);
            for (int i = 0; i < count; i++)
            {
                string name = moveNames != null && i < moveNames.Count ? moveNames[i] : $"Move {i}";
                list.Add(new ListItem($"{i}: {name}", i.ToString()));
            }
            return list;
        }

        public abstract void CommitToModel();

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return Table(() => Entries, TableEditMode.FullInline);
        }
    }

    public class MoveListTabViewModel : MoveListTabViewModel<MoveRow>
    {
        private readonly List<ushort>? _moves;

        public MoveListTabViewModel(string headerName, List<ushort>? moves, LanguageString? primaryLanguage)
            : base(headerName, primaryLanguage)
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

        public override void CommitToModel()
        {
            if (_moves == null)
            {
                return;
            }

            _moves.Clear();
            _moves.AddRange(Entries
                .Select(r => ushort.TryParse(r.MoveId, out ushort id) ? id : (ushort)0));
        }
    }
}
