using Mimeo.DynamicUI;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.StatsAndMoves
{
    public class MoveListTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;
        private readonly bool _isEgg;
        private readonly bool _isEditable;
        private readonly List<ListItem> _moveOptions;

        public MoveListTabViewModel(PokemonFormViewModel form, string headerName, bool isEgg, bool isEditable)
        {
            _form = form;
            HeaderName = headerName;
            _isEgg = isEgg;
            _isEditable = isEditable;
            _moveOptions = LevelUpMovesTabViewModel.BuildMoveOptions(form.Parent.Rom);

            var wazaP = form.Parent.Rom.WazaP;
            if (wazaP != null && form.MdIndex >= 0 && form.MdIndex < wazaP.PokemonLearnsets.Count)
            {
                var ls = wazaP.PokemonLearnsets[form.MdIndex];
                var ids = isEgg ? ls.EggMoves : ls.TMMoves;
                foreach (ushort moveId in ids)
                {
                    Entries.Add(new MoveRow(_moveOptions)
                    {
                        MoveId = moveId.ToString()
                    });
                }
            }
        }

        public override string? HeaderName { get; }
        public override bool HideFieldNames => true;
        public List<MoveRow> Entries { get; } = [];

        public void CommitToModel()
        {
            var rom = _form.Parent.Rom;
            if (!_isEditable || rom.WazaP == null || _form.MdIndex < 0 || _form.MdIndex >= rom.WazaP.PokemonLearnsets.Count)
            {
                return;
            }

            var ls = rom.WazaP.PokemonLearnsets[_form.MdIndex];
            var updated = Entries
                .Select(r => ushort.TryParse(r.MoveId, out ushort id) ? id : (ushort)0)
                .ToList();
            if (_isEgg)
            {
                ls.EggMoves = updated;
            }
            else
            {
                ls.TMMoves = updated;
            }
            rom.IsWazaPDirty = true;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return _isEditable
                ? Table(() => Entries, TableEditMode.IndividualInline)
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
