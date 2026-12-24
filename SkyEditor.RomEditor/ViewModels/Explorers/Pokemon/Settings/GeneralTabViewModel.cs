using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Settings
{
    public class GeneralTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;

        public GeneralTabViewModel(PokemonFormViewModel form)
        {
            _form = form;
            var rom = form.Parent.Rom;
            var e = rom.MonsterMd?.Entries[form.MdIndex]
                ?? throw new InvalidOperationException($"Could not load MonsterMd entry for form {form.MdIndex}");

            MovementType = ((byte)e.MovementType).ToString();
            IqGroup = GetIqGroupLabel(e.IqGroup);
            Ability1 = e.Ability1.ToString();
            Ability2 = e.Ability2.ToString();
            ExpYield = e.ExpYield;
            RecruitRate1 = e.RecruitRate;
            RecruitRate2 = e.RecruitRate2;

            if (rom.TblTalk != null && form.MdIndex < rom.TblTalk.MonsterPersonalities.Count)
            {
                TalkGroup = rom.TblTalk.MonsterPersonalities[form.MdIndex];
            }

            if (rom.HasChangePokemonGroundAnim && rom.GroundIdleAnims != null && form.MdIndex < rom.GroundIdleAnims.Entries.Count)
            {
                IdleAnimType = ((byte)rom.GroundIdleAnims.Entries[form.MdIndex]).ToString();
            }
            else
            {
                IdleAnimType = ((byte)Overlay11MonsterGroundIdleAnim.GroundIdleAnimType.StandLoop).ToString();
            }
        }

        public override string? HeaderName => "General";

        [Display(Name = "Movement")]
        public string MovementType { get; set; } = string.Empty;

        [Display(Name = "IQ Group")]
        public string IqGroup { get; set; } = string.Empty;

        [Display(Name = "Ability 1")]
        public string Ability1 { get; set; } = string.Empty;

        [Display(Name = "Ability 2")]
        public string Ability2 { get; set; } = string.Empty;

        [Display(Name = "Exp. Yield")]
        public int ExpYield { get; set; }

        [Display(Name = "Recruit Rate 1 (0.1%)")]
        public int RecruitRate1 { get; set; }

        [Display(Name = "Recruit Rate 2 (0.1%)")]
        public int RecruitRate2 { get; set; }

        [Display(Name = "Talk Group")]
        public int TalkGroup { get; set; }

        [Display(Name = "Idle Animation Type")]
        public string IdleAnimType { get; set; } = string.Empty;

        private string GetIqGroupLabel(byte val) =>
            val < MonsterConstants.IqGroupNames.Count ? $"{val:X}: {MonsterConstants.IqGroupNames[val]}" : $"0x{val:X2}";

        private static byte ParseLeadingHexOrZero(string label, IReadOnlyList<string> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (string.Equals(label, $"{i:X}: {list[i]}", StringComparison.Ordinal))
                {
                    return (byte)i;
                }
            }
            return 0;
        }

        private string GetAbilityName(byte val)
        {
            if (val == 0xFF) return "NONE (0xFF)";
            var lang = _form.Parent.Rom.PrimaryLanguage;
            if (lang != null && val < MonsterConstants.AbilityNameCount)
            {
                var range = lang.GetStringBlockRange(LanguageString.StringBlock.AbilityNames, _form.Parent.Rom.RomRegion);
                if (range.Begin + val < lang.Items.Count)
                {
                    return $"{val}: {lang.Items[range.Begin + val]}";
                }
            }
            return $"{val}: Unused 0x{val:X2}";
        }

        private List<ListItem> GetAbilityOptions()
        {
            var options = new List<ListItem>(MonsterConstants.AbilityNameCount + 1);
            for (int i = 0; i < 256; i++)
            {
                if (i < MonsterConstants.AbilityNameCount || i == 0xFF)
                {
                    options.Add(new ListItem(GetAbilityName((byte)i), i.ToString()));
                }
            }
            return options;
        }

        public void CommitToModel()
        {
            var rom = _form.Parent.Rom;
            var e = rom.MonsterMd!.Entries[_form.MdIndex];

            if (byte.TryParse(MovementType, out byte mv))
            {
                e.MovementType = (MonsterMDEntry.PokemonMovementType)mv;
            }
            e.IqGroup = ParseLeadingHexOrZero(IqGroup, MonsterConstants.IqGroupNames);
            if (byte.TryParse(Ability1, out byte a1))
            {
                e.Ability1 = a1;
            }
            if (byte.TryParse(Ability2, out byte a2))
            {
                e.Ability2 = a2;
            }
            e.ExpYield = (ushort)Math.Clamp(ExpYield, 0, ushort.MaxValue);
            e.RecruitRate = (short)Math.Clamp(RecruitRate1, short.MinValue, short.MaxValue);
            e.RecruitRate2 = (short)Math.Clamp(RecruitRate2, short.MinValue, short.MaxValue);
            rom.IsMonsterMdDirty = true;

            if (rom.TblTalk != null && _form.MdIndex < rom.TblTalk.MonsterPersonalities.Count)
            {
                byte tg = (byte)Math.Clamp(TalkGroup, 0, byte.MaxValue);
                if (rom.TblTalk.MonsterPersonalities[_form.MdIndex] != tg)
                {
                    rom.TblTalk.MonsterPersonalities[_form.MdIndex] = tg;
                    rom.IsTblTalkDirty = true;
                }
            }

            if (rom.HasChangePokemonGroundAnim && rom.GroundIdleAnims != null && _form.MdIndex < rom.GroundIdleAnims.Entries.Count)
            {
                if (byte.TryParse(IdleAnimType, out byte animVal))
                {
                    var anim = (Overlay11MonsterGroundIdleAnim.GroundIdleAnimType)animVal;
                    if (rom.GroundIdleAnims.Entries[_form.MdIndex] != anim)
                    {
                        rom.GroundIdleAnims.Entries[_form.MdIndex] = anim;
                        rom.IsGroundIdleAnimsDirty = true;
                    }
                }
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new SingleSelectDropDownFormFieldDefinition(() => MovementType,
                MonsterConstants.MovementTypeNames.Select((n, i) => new ListItem(n, i.ToString())).ToList());
            yield return new SingleSelectDropDownFormFieldDefinition(() => IqGroup,
                MonsterConstants.IqGroupNames.Select((n, i) => $"{i:X}: {n}").ToList());
            var abilities = GetAbilityOptions();
            yield return new SingleSelectDropDownFormFieldDefinition(() => Ability1, abilities);
            yield return new SingleSelectDropDownFormFieldDefinition(() => Ability2, abilities);
            yield return FormField(() => ExpYield);
            yield return FormField(() => RecruitRate1);
            yield return FormField(() => RecruitRate2);
            yield return FormField(() => TalkGroup);
            yield return new SingleSelectDropDownFormFieldDefinition(() => IdleAnimType,
                MonsterConstants.GroundIdleAnimNames.Select((n, i) => new ListItem(n, i.ToString())).ToList())
            {
                IsVisible = _form.Parent.Rom.HasChangePokemonGroundAnim
            };
        }
    }
}
