using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.Models.Explorers.Structures.Monster;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.MainPage
{
    public class PokemonDataTabViewModel : SectionViewModel
    {
        private readonly PokemonMainPageViewModel _main;

        public PokemonDataTabViewModel(PokemonMainPageViewModel main)
        {
            _main = main;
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
            var rom = _main.Parent.Rom;
            if (rom.MonsterMd == null)
            {
                return string.Empty;
            }

            _main.CommitPendingEdits();
            LastExportedXml = MonsterXmlExporter.ExportXml(
                rom.GameVersionName,
                rom.MonsterMd,
                rom.HasExpandPokeList,
                MonsterConstants.DefaultNumEntities,
                rom.Languages,
                rom.MLevel,
                rom.WazaP,
                rom.WazaP2,
                rom.Kao,
                rom.TblTalk,
                rom.GroundIdleAnims,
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
            var rom = _main.Parent.Rom;
            if (rom.MonsterMd == null)
            {
                throw new InvalidOperationException("monster.md is not loaded.");
            }

            var result = MonsterXmlImporter.ImportXml(
                xml,
                rom.MonsterMd,
                rom.HasExpandPokeList,
                MonsterConstants.DefaultNumEntities,
                rom.Languages,
                rom.MLevel,
                rom.WazaP,
                rom.WazaP2,
                rom.Kao,
                rom.TblTalk,
                rom.GroundIdleAnims);

            if (result.MonsterMdModified) rom.IsMonsterMdDirty = true;
            if (result.MLevelModified) rom.IsMLevelDirty = true;
            if (result.WazaPEosModified) rom.IsWazaPDirty = true;
            if (result.WazaPEotModified) rom.IsWazaP2Dirty = true;
            if (result.KaoModified) rom.IsKaoDirty = true;
            if (result.TblTalkModified) rom.IsTblTalkDirty = true;
            if (result.IdleAnimsModified) rom.IsGroundIdleAnimsDirty = true;

            foreach (var lang in result.ModifiedLanguages)
            {
                rom.DirtyLanguages.Add(lang);
            }
            foreach (var lang in result.ModifiedNameLanguages)
            {
                rom.DirtyNameLanguages.Add(lang);
            }

            _main.InitializeFromRom();
            _main.Parent.RebuildTree();
            if (_main.Parent.SelectedMdIndex is int selectedMdIndex)
            {
                _main.Parent.SelectForm(selectedMdIndex);
            }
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
