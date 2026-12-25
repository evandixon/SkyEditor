using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Settings
{
    public class SpriteInfoTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;

        public SpriteInfoTabViewModel(PokemonFormViewModel form)
        {
            _form = form;
            var rom = form.Parent.Rom;
            var e = rom.MonsterMd?.Entries[form.MdIndex]
                ?? throw new InvalidOperationException($"Could not load MonsterMd entry for form {_form.MdIndex}");
            SpriteVramSize = rom.HasSpriteSizeInMonsterData ? e.Unk17 : 0;
            SpriteFileSize = rom.HasSpriteSizeInMonsterData ? e.Unk18 : 0;
            BodySize = e.BodySize;
            ShadowSize = ((sbyte)e.ShadowSize).ToString();
        }

        public override string? HeaderName => "Sprite Info";

        [Display(Name = "Sprite VRAM Size")] public int SpriteVramSize { get; }
        [Display(Name = "Sprite File Size")] public int SpriteFileSize { get; }
        [Display(Name = "Body Size")] public int BodySize { get; set; }
        [Display(Name = "Shadow Size")] public string ShadowSize { get; set; } = string.Empty;

        public void CommitToModel()
        {
            var e = _form.Parent.Rom.MonsterMd!.Entries[_form.MdIndex];
            e.BodySize = (byte)Math.Clamp(BodySize, 0, byte.MaxValue);
            if (sbyte.TryParse(ShadowSize, out sbyte shadow))
            {
                e.ShadowSize = (MonsterMDEntry.PokemonShadowSize)shadow;
            }
            _form.Parent.Rom.IsMonsterMdDirty = true;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => SpriteVramSize, readOnly: true);
            yield return FormField(() => SpriteFileSize, readOnly: true);
            yield return FormField(() => BodySize);
            yield return new SingleSelectDropDownFormFieldDefinition(() => ShadowSize,
                MonsterConstants.ShadowSizeNames.Select((n, i) => new ListItem(n, i.ToString())).ToList());
        }
    }
}
