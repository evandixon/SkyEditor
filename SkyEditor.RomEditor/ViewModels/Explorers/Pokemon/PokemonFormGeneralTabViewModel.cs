using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Settings;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class PokemonFormGeneralTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;

        public PokemonFormGeneralTabViewModel(PokemonFormViewModel form)
        {
            _form = form ?? throw new ArgumentNullException(nameof(form));
            var rom = form.Parent.Rom;
            var e = rom.MonsterMd?.Entries[form.MdIndex]
                ?? throw new InvalidOperationException($"Could not load MonsterMd entry for form {form.MdIndex}");

            int idx = form.BaseId;
            var languageOptions = rom.Languages.Keys.ToList();
            foreach (var (langKey, langStr) in rom.Languages)
            {
                var nameRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonNames, rom.RomRegion);
                var catRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonCategories, rom.RomRegion);
                Names.Add(new NameTabViewModel.LanguageNameRow(languageOptions)
                {
                    Language = langKey,
                    Name = nameRange.Begin + idx < langStr.Items.Count ? langStr.Items[nameRange.Begin + idx] : string.Empty,
                    Category = catRange.Begin + idx < langStr.Items.Count ? langStr.Items[catRange.Begin + idx] : string.Empty
                });
            }

            EntityId = e.EntityID;
            SpriteIndex = e.SpriteIndex;
            NationalPokedexNumber = e.DexNumber;
            Gender = ((byte)e.Gender).ToString();
            TypePrimary = e.MainType.ToString();
            TypeSecondary = e.AltType.ToString();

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

            BaseHP = e.BaseHP;
            Weight = e.Weight;
            BaseATK = e.BaseATK;
            BaseSPATK = e.BaseSPATK;
            BaseDEF = e.BaseDEF;
            BaseSPDEF = e.BaseSPDEF;
            Size = e.Size;
            BaseMovementSpeed = e.BaseMovementSpeed;

            SpriteVramSize = rom.HasSpriteSizeInMonsterData ? e.Unk17 : 0;
            SpriteFileSize = rom.HasSpriteSizeInMonsterData ? e.Unk18 : 0;
            BodySize = e.BodySize;
            ShadowSize = ((sbyte)e.ShadowSize).ToString();
        }

        public override string? HeaderName => "General";

        [Display(Name = "Names")]
        public List<NameTabViewModel.LanguageNameRow> Names { get; } = [];

        [Display(Name = "Entity ID")]
        public int EntityId { get; set; }

        [Display(Name = "Sprite ID")]
        public int SpriteIndex { get; set; }

        [Display(Name = "Pokédex")]
        public int NationalPokedexNumber { get; set; }

        public string Gender { get; set; } = string.Empty;

        [Display(Name = "Type 1")]
        public string TypePrimary { get; set; } = string.Empty;

        [Display(Name = "Type 2")]
        public string TypeSecondary { get; set; } = string.Empty;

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

        [Display(Name = "Base HP")]
        public int BaseHP { get; set; }

        [Display(Name = "Weight")]
        public int Weight { get; set; }

        [Display(Name = "Base Atk")]
        public int BaseATK { get; set; }

        [Display(Name = "Base Sp. Atk")]
        public int BaseSPATK { get; set; }

        [Display(Name = "Base Def")]
        public int BaseDEF { get; set; }

        [Display(Name = "Base Sp. Def")]
        public int BaseSPDEF { get; set; }

        [Display(Name = "Size")]
        public int Size { get; set; }

        [Display(Name = "Movement Speed")]
        public int BaseMovementSpeed { get; set; }

        [Display(Name = "Sprite VRAM Size")]
        public int SpriteVramSize { get; }

        [Display(Name = "Sprite File Size")]
        public int SpriteFileSize { get; }

        [Display(Name = "Body Size")]
        public int BodySize { get; set; }

        [Display(Name = "Shadow Size")]
        public string ShadowSize { get; set; } = string.Empty;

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

        private List<ListItem> GetTypeOptions()
        {
            var list = new List<ListItem>(19);
            for (int i = 0; i <= 18; i++)
            {
                list.Add(new ListItem(_form.GetTypeName(i), i.ToString()));
            }
            return list;
        }

        public void CommitToModel()
        {
            var rom = _form.Parent.Rom;
            int idx = _form.BaseId;
            foreach (var row in Names)
            {
                if (!rom.Languages.TryGetValue(row.Language, out var langStr))
                {
                    continue;
                }

                var nameRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonNames, rom.RomRegion);
                var catRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonCategories, rom.RomRegion);

                if (nameRange.Begin + idx < langStr.Items.Count && !string.Equals(langStr.Items[nameRange.Begin + idx], row.Name, StringComparison.Ordinal))
                {
                    langStr.Items[nameRange.Begin + idx] = row.Name;
                    rom.DirtyLanguages.Add(row.Language);
                    rom.DirtyNameLanguages.Add(row.Language);
                }

                if (catRange.Begin + idx < langStr.Items.Count && !string.Equals(langStr.Items[catRange.Begin + idx], row.Category, StringComparison.Ordinal))
                {
                    langStr.Items[catRange.Begin + idx] = row.Category;
                    rom.DirtyLanguages.Add(row.Language);
                }
            }

            var e = rom.MonsterMd!.Entries[_form.MdIndex];
            bool mdChanged = false;

            void SetIfChanged<T>(T current, T next, Action<T> apply) where T : IEquatable<T>
            {
                if (!current.Equals(next))
                {
                    apply(next);
                    mdChanged = true;
                }
            }

            SetIfChanged(e.EntityID, (ushort)Math.Clamp(EntityId, 0, ushort.MaxValue), v => e.EntityID = v);
            SetIfChanged(e.SpriteIndex, (short)Math.Clamp(SpriteIndex, short.MinValue, short.MaxValue), v => e.SpriteIndex = v);
            SetIfChanged(e.DexNumber, (ushort)Math.Clamp(NationalPokedexNumber, 0, ushort.MaxValue), v => e.DexNumber = v);
            if (byte.TryParse(Gender, out byte genderVal))
            {
                SetIfChanged((byte)e.Gender, genderVal, v => e.Gender = (MonsterMDEntry.PokemonGender)v);
            }
            if (byte.TryParse(TypePrimary, out byte t1))
            {
                SetIfChanged(e.MainType, t1, v => e.MainType = v);
            }
            if (byte.TryParse(TypeSecondary, out byte t2))
            {
                SetIfChanged(e.AltType, t2, v => e.AltType = v);
            }

            if (byte.TryParse(MovementType, out byte mv))
            {
                SetIfChanged((byte)e.MovementType, mv, v => e.MovementType = (MonsterMDEntry.PokemonMovementType)v);
            }
            SetIfChanged(e.IqGroup, ParseLeadingHexOrZero(IqGroup, MonsterConstants.IqGroupNames), v => e.IqGroup = v);
            if (byte.TryParse(Ability1, out byte a1))
            {
                SetIfChanged(e.Ability1, a1, v => e.Ability1 = v);
            }
            if (byte.TryParse(Ability2, out byte a2))
            {
                SetIfChanged(e.Ability2, a2, v => e.Ability2 = v);
            }
            SetIfChanged(e.ExpYield, (ushort)Math.Clamp(ExpYield, 0, ushort.MaxValue), v => e.ExpYield = v);
            SetIfChanged(e.RecruitRate, (short)Math.Clamp(RecruitRate1, short.MinValue, short.MaxValue), v => e.RecruitRate = v);
            SetIfChanged(e.RecruitRate2, (short)Math.Clamp(RecruitRate2, short.MinValue, short.MaxValue), v => e.RecruitRate2 = v);

            SetIfChanged(e.BaseHP, (ushort)Math.Clamp(BaseHP, 0, ushort.MaxValue), v => e.BaseHP = v);
            SetIfChanged(e.Weight, (short)Math.Clamp(Weight, short.MinValue, short.MaxValue), v => e.Weight = v);
            SetIfChanged(e.BaseATK, (byte)Math.Clamp(BaseATK, 0, byte.MaxValue), v => e.BaseATK = v);
            SetIfChanged(e.BaseSPATK, (byte)Math.Clamp(BaseSPATK, 0, byte.MaxValue), v => e.BaseSPATK = v);
            SetIfChanged(e.BaseDEF, (byte)Math.Clamp(BaseDEF, 0, byte.MaxValue), v => e.BaseDEF = v);
            SetIfChanged(e.BaseSPDEF, (byte)Math.Clamp(BaseSPDEF, 0, byte.MaxValue), v => e.BaseSPDEF = v);
            SetIfChanged(e.Size, (short)Math.Clamp(Size, short.MinValue, short.MaxValue), v => e.Size = v);
            SetIfChanged(e.BaseMovementSpeed, (ushort)Math.Clamp(BaseMovementSpeed, 0, ushort.MaxValue), v => e.BaseMovementSpeed = v);

            SetIfChanged(e.BodySize, (byte)Math.Clamp(BodySize, 0, byte.MaxValue), v => e.BodySize = v);
            if (sbyte.TryParse(ShadowSize, out sbyte shadow))
            {
                SetIfChanged((sbyte)e.ShadowSize, shadow, v => e.ShadowSize = (MonsterMDEntry.PokemonShadowSize)v);
            }

            if (mdChanged)
            {
                rom.IsMonsterMdDirty = true;
            }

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
            yield return Table(() => Names, TableEditMode.FullInline);
            yield return FormField(() => EntityId);
            yield return FormField(() => NationalPokedexNumber);
            yield return new SingleSelectDropDownFormFieldDefinition(() => Gender,
                Enum.GetValues<MonsterMDEntry.PokemonGender>()
                    .Select(g => new ListItem(g.ToString(), ((byte)g).ToString()))
                    .ToList());

            var typeOptions = GetTypeOptions();
            yield return new SingleSelectDropDownFormFieldDefinition(() => TypePrimary, typeOptions);
            yield return new SingleSelectDropDownFormFieldDefinition(() => TypeSecondary, typeOptions);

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

            yield return FormField(() => BaseHP);
            yield return FormField(() => Weight);
            yield return FormField(() => BaseATK);
            yield return FormField(() => BaseSPATK);
            yield return FormField(() => BaseDEF);
            yield return FormField(() => BaseSPDEF);
            yield return FormField(() => Size);
            yield return FormField(() => BaseMovementSpeed);

            yield return FormField(() => SpriteVramSize, readOnly: true);
            yield return FormField(() => SpriteFileSize, readOnly: true);
            yield return FormField(() => BodySize);
            yield return new SingleSelectDropDownFormFieldDefinition(() => ShadowSize,
                MonsterConstants.ShadowSizeNames.Select((n, i) => new ListItem(n, i.ToString())).ToList());
        }
    }
}
