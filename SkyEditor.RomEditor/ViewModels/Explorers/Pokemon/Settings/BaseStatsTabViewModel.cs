using Mimeo.DynamicUI;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Settings
{
    public class BaseStatsTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;

        public BaseStatsTabViewModel(PokemonFormViewModel form)
        {
            _form = form;
            var e = form.Parent.Rom.MonsterMd?.Entries[form.MdIndex]
                ?? throw new InvalidOperationException($"Could not load MonsterMd entry for form {form.MdIndex}");
            BaseHP = e.BaseHP;
            Weight = e.Weight;
            BaseATK = e.BaseATK;
            BaseSPATK = e.BaseSPATK;
            BaseDEF = e.BaseDEF;
            BaseSPDEF = e.BaseSPDEF;
            Size = e.Size;
            BaseMovementSpeed = e.BaseMovementSpeed;
        }

        public override string? HeaderName => "Base Stats";

        [Display(Name = "Base HP")] public int BaseHP { get; set; }
        public int Weight { get; set; }
        [Display(Name = "Base Atk")] public int BaseATK { get; set; }
        [Display(Name = "Base Sp. Atk")] public int BaseSPATK { get; set; }
        [Display(Name = "Base Def")] public int BaseDEF { get; set; }
        [Display(Name = "Base Sp. Def")] public int BaseSPDEF { get; set; }
        public int Size { get; set; }
        [Display(Name = "Movement Speed")] public int BaseMovementSpeed { get; set; }

        public void CommitToModel()
        {
            var e = _form.Parent.Rom.MonsterMd!.Entries[_form.MdIndex];
            e.BaseHP = (ushort)Math.Clamp(BaseHP, 0, ushort.MaxValue);
            e.Weight = (short)Math.Clamp(Weight, short.MinValue, short.MaxValue);
            e.BaseATK = (byte)Math.Clamp(BaseATK, 0, byte.MaxValue);
            e.BaseSPATK = (byte)Math.Clamp(BaseSPATK, 0, byte.MaxValue);
            e.BaseDEF = (byte)Math.Clamp(BaseDEF, 0, byte.MaxValue);
            e.BaseSPDEF = (byte)Math.Clamp(BaseSPDEF, 0, byte.MaxValue);
            e.Size = (short)Math.Clamp(Size, short.MinValue, short.MaxValue);
            e.BaseMovementSpeed = (ushort)Math.Clamp(BaseMovementSpeed, 0, ushort.MaxValue);
            _form.Parent.Rom.IsMonsterMdDirty = true;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => BaseHP);
            yield return FormField(() => Weight);
            yield return FormField(() => BaseATK);
            yield return FormField(() => BaseSPATK);
            yield return FormField(() => BaseDEF);
            yield return FormField(() => BaseSPDEF);
            yield return FormField(() => Size);
            yield return FormField(() => BaseMovementSpeed);
        }
    }
}
