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

        public byte[]? ExportSheetPng()
        {
            if (!IsValidEntry)
            {
                return null;
            }

            var slots = Form.Parent.Rom.Kao!.Entries[KaoEntryId];
            int maxEvenSlot = 0;
            for (int i = 0; i < Kao.SubEntriesPerPokemon; i += 2)
            {
                if (slots[i] != null)
                {
                    maxEvenSlot = i;
                }
            }

            const int cols = 5;
            int rows = Math.Max(1, (maxEvenSlot / 2) / cols + 1);
            int tileW = KaoImage.PortraitWidth;
            int tileH = KaoImage.PortraitHeight;

            using var sheet = new SKBitmap(cols * tileW, rows * tileH, SKColorType.Bgra8888, SKAlphaType.Unpremul);
            using (var canvas = new SKCanvas(sheet))
            {
                canvas.Clear(SKColors.Transparent);
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        int slot = (r * cols + c) * 2;
                        if (slot >= Kao.SubEntriesPerPokemon || slots[slot] == null)
                        {
                            continue;
                        }

                        using var tile = slots[slot]!.ToSKBitmap();
                        using var img = SKImage.FromBitmap(tile);
                        canvas.DrawImage(img, c * tileW, r * tileH, SKSamplingOptions.Default);
                    }
                }
            }

            using var sheetImg = SKImage.FromBitmap(sheet);
            using var data = sheetImg.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }

        public void ImportSheetPng(byte[] pngBytes)
        {
            if (!IsValidEntry)
            {
                return;
            }

            using var sheet = SKBitmap.Decode(pngBytes);
            if (sheet == null)
            {
                throw new InvalidDataException("Could not decode PNG image.");
            }

            const int cols = 5;
            int tileW = KaoImage.PortraitWidth;
            int tileH = KaoImage.PortraitHeight;
            int rows = sheet.Height / tileH;
            var slots = Form.Parent.Rom.Kao!.Entries[KaoEntryId];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int slot = (r * cols + c) * 2;
                    if (slot >= Kao.SubEntriesPerPokemon)
                    {
                        continue;
                    }

                    int srcX = c * tileW;
                    int srcY = r * tileH;
                    if (srcX + tileW > sheet.Width || srcY + tileH > sheet.Height)
                    {
                        continue;
                    }

                    using var tile = new SKBitmap(tileW, tileH, SKColorType.Bgra8888, SKAlphaType.Unpremul);
                    bool hasPixels = false;
                    for (int y = 0; y < tileH; y++)
                    {
                        for (int x = 0; x < tileW; x++)
                        {
                            var px = sheet.GetPixel(srcX + x, srcY + y);
                            if (px.Alpha > 0)
                            {
                                hasPixels = true;
                            }
                            tile.SetPixel(x, y, px);
                        }
                    }

                    slots[slot] = hasPixels ? KaoImage.FromSKBitmap(tile) : null;
                }
            }

            Form.Parent.Rom.IsKaoDirty = true;
        }

        public void ExportToDirectory(string directoryPath)
        {
            if (!IsValidEntry)
            {
                return;
            }

            Directory.CreateDirectory(directoryPath);
            var slots = Form.Parent.Rom.Kao!.Entries[KaoEntryId];
            for (int i = 0; i < Kao.SubEntriesPerPokemon; i++)
            {
                var png = slots[i]?.ToPngBytes(1);
                if (png != null)
                {
                    File.WriteAllBytes(Path.Combine(directoryPath, $"{KaoEntryId}_{i}.png"), png);
                }
            }
        }

        public void ImportFromDirectory(string directoryPath)
        {
            if (!IsValidEntry)
            {
                return;
            }

            if (!Directory.Exists(directoryPath))
            {
                throw new DirectoryNotFoundException($"Directory not found: {directoryPath}");
            }

            var files = Directory.GetFiles(directoryPath, "*.png");
            string prefix = $"{KaoEntryId}_";
            bool hasPrefixed = files.Any(f => Path.GetFileName(f).StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

            foreach (var file in files)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                if (hasPrefixed && !name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string slotPart = name.Contains('_') ? name[(name.LastIndexOf('_') + 1)..] : name;
                if (int.TryParse(slotPart, out int slot) && slot >= 0 && slot < Kao.SubEntriesPerPokemon)
                {
                    ImportSlotPng(slot, File.ReadAllBytes(file));
                }
            }
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(PokemonFormPortraitsViewModel));
        }
    }
}
