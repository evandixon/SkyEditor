using Mimeo.DynamicUI;
using SkiaSharp;
using SkyEditor.RomEditor.Models.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Portraits
{
    public class PokemonFormPortraitsViewModel : SectionViewModel
    {
        public PokemonFormPortraitsViewModel(PokemonFormViewModel form)
        {
            Form = form ?? throw new ArgumentNullException(nameof(form));
        }

        public PokemonFormViewModel Form { get; }
        public override string? HeaderName => "Portraits";
        public override bool HideFieldNames => true;
        public PokemonFormPortraitsViewModel Self => this;

        public int KaoEntryId => Form.MdIndex - 1;

        public bool IsValidEntry
        {
            get
            {
                var kao = Form.Parent.Rom.Kao;
                return kao != null && KaoEntryId >= 0 && KaoEntryId < kao.Entries.Count;
            }
        }

        public byte[]? GetSlotPng(int subIndex, int scale = 2)
        {
            if (!IsValidEntry || subIndex < 0 || subIndex >= Kao.SubEntriesPerPokemon)
            {
                return null;
            }

            return Form.Parent.Rom.Kao!.Entries[KaoEntryId][subIndex]?.ToPngBytes(scale);
        }

        public void ImportSlotPng(int subIndex, byte[] pngBytes)
        {
            if (!IsValidEntry || subIndex < 0 || subIndex >= Kao.SubEntriesPerPokemon)
            {
                return;
            }

            using var bmp = SKBitmap.Decode(pngBytes);
            if (bmp == null)
            {
                throw new InvalidDataException("Could not decode PNG image.");
            }

            Form.Parent.Rom.Kao!.Entries[KaoEntryId][subIndex] = KaoImage.FromSKBitmap(bmp);
            Form.Parent.Rom.IsKaoDirty = true;
        }

        public void ClearSlot(int subIndex)
        {
            if (!IsValidEntry || subIndex < 0 || subIndex >= Kao.SubEntriesPerPokemon)
            {
                return;
            }

            Form.Parent.Rom.Kao!.Entries[KaoEntryId][subIndex] = null;
            Form.Parent.Rom.IsKaoDirty = true;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(PokemonFormPortraitsViewModel));
        }
    }
}
