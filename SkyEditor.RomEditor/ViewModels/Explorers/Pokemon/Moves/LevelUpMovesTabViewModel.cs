using Mimeo.DynamicUI;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Moves
{
    public class LevelUpMovesTabViewModel : MoveListTabViewModel
    {
        private readonly List<Tuple<byte, ushort>>? _moves;

        public LevelUpMovesTabViewModel(PokemonFormViewModel form, List<Tuple<byte, ushort>>? moves, bool isEditable)
            : base(form, "Level Up", isEditable)
        {
            _moves = moves;
            if (_moves != null)
            {
                foreach (var m in _moves)
                {
                    Entries.Add(new LevelUpMoveRow(MoveOptions)
                    {
                        Level = m.Item1,
                        MoveId = m.Item2.ToString()
                    });
                }
            }
        }

        public new List<LevelUpMoveRow> Entries { get; } = [];

        public override void CommitToModel()
        {
            if (!IsEditable || _moves == null)
            {
                return;
            }

            _moves.Clear();
            _moves.AddRange(Entries
                .Select(r => Tuple.Create(
                    (byte)Math.Clamp(r.Level, 0, byte.MaxValue),
                    ushort.TryParse(r.MoveId, out ushort id) ? id : (ushort)0)));
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return IsEditable
                ? Table(() => Entries, TableEditMode.FullInline)
                : TableFieldDefinition.Create(() => Entries);
        }

        public class LevelUpMoveRow : MoveRow
        {
            public LevelUpMoveRow() : base([])
            {
            }

            public LevelUpMoveRow(List<ListItem> moveOptions) : base(moveOptions)
            {
            }

            public int Level { get; set; }

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Level);
                foreach (var field in base.GetEditFormFields())
                {
                    yield return field;
                }
            }
        }
    }
}
