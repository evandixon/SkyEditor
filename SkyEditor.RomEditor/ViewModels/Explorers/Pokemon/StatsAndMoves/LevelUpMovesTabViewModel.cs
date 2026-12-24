using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.StatsAndMoves
{
    public class LevelUpMovesTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;
        private readonly bool _isEditable;
        private readonly List<ListItem> _moveOptions;

        public LevelUpMovesTabViewModel(PokemonFormViewModel form, bool isEditable)
        {
            _form = form;
            _isEditable = isEditable;
            _moveOptions = BuildMoveOptions(form.Parent.Rom);

            var wazaP = form.Parent.Rom.WazaP;
            if (wazaP != null && form.MdIndex >= 0 && form.MdIndex < wazaP.PokemonLearnsets.Count)
            {
                foreach (var m in wazaP.PokemonLearnsets[form.MdIndex].LevelUpMoves)
                {
                    Entries.Add(new LevelUpMoveRow(_moveOptions)
                    {
                        Level = m.Item1,
                        MoveId = m.Item2.ToString()
                    });
                }
            }
        }

        public override string? HeaderName => "Level Up Moves";
        public override bool HideFieldNames => true;
        public List<LevelUpMoveRow> Entries { get; } = [];

        internal static List<ListItem> BuildMoveOptions(ExplorersSkyRomViewModel rom)
        {
            var lang = rom.PrimaryLanguage;
            var moveRange = lang?.GetStringBlockRange(LanguageString.StringBlock.MoveNames, rom.RomRegion);
            int count = moveRange != null ? moveRange.Value.End - moveRange.Value.Begin : 559;
            var list = new List<ListItem>(count);
            for (int i = 0; i < count; i++)
            {
                string name = lang != null && moveRange != null && moveRange.Value.Begin + i < lang.Items.Count
                    ? lang.Items[moveRange.Value.Begin + i]
                    : $"Move {i}";
                list.Add(new ListItem($"{i}: {name}", i.ToString()));
            }
            return list;
        }

        public void CommitToModel()
        {
            var rom = _form.Parent.Rom;
            if (!_isEditable || rom.WazaP == null || _form.MdIndex < 0 || _form.MdIndex >= rom.WazaP.PokemonLearnsets.Count)
            {
                return;
            }

            rom.WazaP.PokemonLearnsets[_form.MdIndex].LevelUpMoves = Entries
                .Select(r => Tuple.Create(
                    (byte)Math.Clamp(r.Level, 0, byte.MaxValue),
                    ushort.TryParse(r.MoveId, out ushort id) ? id : (ushort)0))
                .ToList();
            rom.IsWazaPDirty = true;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return _isEditable
                ? Table(() => Entries, TableEditMode.IndividualInline)
                : TableFieldDefinition.Create(() => Entries);
        }

        public class LevelUpMoveRow : ViewModel
        {
            private readonly List<ListItem> _moveOptions;

            public LevelUpMoveRow() : this([])
            {
            }

            public LevelUpMoveRow(List<ListItem> moveOptions)
            {
                _moveOptions = moveOptions;
            }

            public int Level { get; set; }
            [Display(Name = "Move")] public string MoveId { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => Level);
                yield return new SingleSelectDropDownFormFieldDefinition(() => MoveId, _moveOptions);
            }
        }
    }
}
