using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using SkyEditor.RomEditor.Models.Explorers.Font;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.Models.Explorers.Overlay;
using SkyEditor.RomEditor.Models.Explorers.Monster;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class PokemonDataTabViewModel : SectionViewModel
    {
        private readonly string _gameVersionName;
        private readonly MonsterMDFile _monsterMd;
        private readonly bool _hasExpandPokeList;
        private readonly Dictionary<string, LanguageString> _languages;
        private readonly MLevel _mLevel;
        private readonly WazaP _wazaP;
        private readonly WazaP _wazaP2;
        private readonly Kao _kao;
        private readonly TblTalk _tblTalk;
        private readonly Overlay11MonsterGroundIdleAnim? _groundIdleAnims;
        private readonly Action _commitPendingEdits;
        private readonly Action _onImported;

        public PokemonDataTabViewModel(
            string gameVersionName,
            MonsterMDFile monsterMd,
            bool hasExpandPokeList,
            Dictionary<string, LanguageString> languages,
            MLevel mLevel,
            WazaP wazaP,
            WazaP wazaP2,
            Kao kao,
            TblTalk tblTalk,
            Overlay11MonsterGroundIdleAnim? groundIdleAnims,
            Action commitPendingEdits,
            Action onImported)
        {
            _gameVersionName = gameVersionName ?? throw new ArgumentNullException(nameof(gameVersionName));
            _monsterMd = monsterMd ?? throw new ArgumentNullException(nameof(monsterMd));
            _hasExpandPokeList = hasExpandPokeList;
            _languages = languages ?? throw new ArgumentNullException(nameof(languages));
            _mLevel = mLevel ?? throw new ArgumentNullException(nameof(mLevel));
            _wazaP = wazaP ?? throw new ArgumentNullException(nameof(wazaP));
            _wazaP2 = wazaP2 ?? throw new ArgumentNullException(nameof(wazaP2));
            _kao = kao ?? throw new ArgumentNullException(nameof(kao));
            _tblTalk = tblTalk ?? throw new ArgumentNullException(nameof(tblTalk));
            _groundIdleAnims = groundIdleAnims;
            _commitPendingEdits = commitPendingEdits ?? throw new ArgumentNullException(nameof(commitPendingEdits));
            _onImported = onImported ?? throw new ArgumentNullException(nameof(onImported));
        }

        public override string? HeaderName => "Pokémon Data";

        [Display(Name = "Include Names")]
        public bool IncludeNames { get; set; } = true;

        [Display(Name = "Include Stat Growth")]
        public bool IncludeStatGrowth { get; set; } = true;

        [Display(Name = "Include Moveset (EoS)")]
        public bool IncludeMovesetEos { get; set; } = true;

        [Display(Name = "Include Moveset (EoT / EoD)")]
        public bool IncludeMovesetEotEod { get; set; } = true;

        [Display(Name = "Include Portraits")]
        public bool IncludePortraits { get; set; } = true;

        [Display(Name = "Exported XML Preview")]
        public string LastExportedXml { get; private set; } = string.Empty;

        public string GenerateXmlExport()
        {
            _commitPendingEdits();
            LastExportedXml = MonsterXmlExporter.ExportXml(
                _gameVersionName,
                _monsterMd,
                _hasExpandPokeList,
                MonsterConstants.DefaultNumEntities,
                _languages,
                _mLevel,
                _wazaP,
                _wazaP2,
                _kao,
                _tblTalk,
                _groundIdleAnims,
                new MonsterXmlExportOptions
                {
                    IncludeNames = IncludeNames,
                    IncludeStatGrowth = IncludeStatGrowth,
                    IncludeMovesetEos = IncludeMovesetEos,
                    IncludeMovesetEotEod = IncludeMovesetEotEod,
                    IncludePortraits = IncludePortraits
                });

            RaisePropertyChanged(nameof(LastExportedXml));
            return LastExportedXml;
        }

        public void ImportXml(string xml)
        {
            MonsterXmlImporter.ImportXml(
                xml,
                _monsterMd,
                _hasExpandPokeList,
                MonsterConstants.DefaultNumEntities,
                _languages,
                _mLevel,
                _wazaP,
                _wazaP2,
                _kao,
                _tblTalk,
                _groundIdleAnims);

            _onImported();
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => IncludeNames);
            yield return FormField(() => IncludeStatGrowth);
            yield return FormField(() => IncludeMovesetEos);
            yield return FormField(() => IncludeMovesetEotEod);
            yield return FormField(() => IncludePortraits);
        }
    }
}
