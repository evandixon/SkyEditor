using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Message;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Moves
{
    public class LevelUpMovesTabViewModel : MoveListTabViewModel<LevelUpMovesTabViewModel.LevelUpMoveRow>
    {
        private readonly List<Tuple<byte, ushort>>? _moves;

        public LevelUpMovesTabViewModel(List<Tuple<byte, ushort>>? moves, LanguageString? primaryLanguage)
            : base("Level Up", primaryLanguage)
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

        public override void CommitToModel()
        {
            if (_moves == null)
            {
                return;
            }

            _moves.Clear();
            _moves.AddRange(Entries
                .Select(r => Tuple.Create(
                    (byte)Math.Clamp(r.Level, 0, byte.MaxValue),
                    ushort.TryParse(r.MoveId, out ushort id) ? id : (ushort)0)));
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
