using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using System.ComponentModel.DataAnnotations;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon
{
    public class PokemonFormGeneralTabViewModel : SectionViewModel
    {
        private readonly PokemonFormViewModel _form;

        public PokemonFormGeneralTabViewModel(PokemonFormViewModel form)
        {
            _form = form ?? throw new ArgumentNullException(nameof(form));
            var e = form.Parent.Rom.MonsterMd!.Entries[form.MdIndex];

            EntityId = e.EntityID;
            SpriteIndex = e.SpriteIndex;
            NationalPokedexNumber = e.DexNumber;
            Gender = ((byte)e.Gender).ToString();
            TypePrimary = e.MainType.ToString();
            TypeSecondary = e.AltType.ToString();
        }

        public override string? HeaderName => "General";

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
            var e = rom.MonsterMd!.Entries[_form.MdIndex];
            e.EntityID = (ushort)Math.Clamp(EntityId, 0, ushort.MaxValue);
            e.SpriteIndex = (short)Math.Clamp(SpriteIndex, short.MinValue, short.MaxValue);
            e.DexNumber = (ushort)Math.Clamp(NationalPokedexNumber, 0, ushort.MaxValue);
            if (byte.TryParse(Gender, out byte genderVal))
            {
                e.Gender = (MonsterMDEntry.PokemonGender)genderVal;
            }
            if (byte.TryParse(TypePrimary, out byte t1))
            {
                e.MainType = t1;
            }
            if (byte.TryParse(TypeSecondary, out byte t2))
            {
                e.AltType = t2;
            }
            rom.IsMonsterMdDirty = true;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => EntityId);
            yield return FormField(() => SpriteIndex);
            yield return FormField(() => NationalPokedexNumber);
            yield return new SingleSelectDropDownFormFieldDefinition(() => Gender,
                Enum.GetValues<MonsterMDEntry.PokemonGender>()
                    .Select(g => new ListItem(g.ToString(), ((byte)g).ToString()))
                    .ToList());

            var typeOptions = GetTypeOptions();
            yield return new SingleSelectDropDownFormFieldDefinition(() => TypePrimary, typeOptions);
            yield return new SingleSelectDropDownFormFieldDefinition(() => TypeSecondary, typeOptions);
        }
    }
}
