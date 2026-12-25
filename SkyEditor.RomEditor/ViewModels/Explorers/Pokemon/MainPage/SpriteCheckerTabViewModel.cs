using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.Sprites;
using System.Text;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Pokemon.MainPage
{
    public class SpriteCheckerTabViewModel : SectionViewModel
    {
        private readonly PokemonMainPageViewModel _main;
        private readonly PokemonFormSpritesViewModel _sprites;

        public SpriteCheckerTabViewModel(PokemonMainPageViewModel main, PokemonFormSpritesViewModel sprites)
        {
            _main = main;
            _sprites = sprites ?? throw new ArgumentNullException(nameof(sprites));
        }

        public override string? HeaderName => "Sprite Checker";
        public override bool HideFieldNames => true;

        public string Report { get; private set; } = string.Empty;

        public void FixSpriteInfo()
        {
            var rom = _main.Parent.Rom;
            if (rom.MonsterMd == null || rom.MonsterBin == null)
            {
                Report = "monster.md or monster.bin is not loaded.";
                RaisePropertyChanged(nameof(Report));
                return;
            }

            int updated = 0;
            var sb = new StringBuilder();
            for (int i = 0; i < rom.MonsterMd.Entries.Count; i++)
            {
                var entry = rom.MonsterMd.Entries[i];
                if (entry.SpriteIndex < 0)
                {
                    if (rom.HasSpriteSizeInMonsterData)
                    {
                        entry.Unk17 = 0;
                        entry.Unk18 = 0;
                    }
                    continue;
                }

                var wan = _sprites.LoadWanFromMonsterBin(entry.SpriteIndex);
                if (wan == null)
                {
                    continue;
                }

                byte[] decompressed = wan.ToByteArray();
                int maxTileSlots = Math.Max(6, WanRenderer.GetMaxBlocks(wan));
                int maxFileSize = (int)Math.Ceiling(decompressed.Length / 512.0);
                byte minBodySize = (byte)Math.Ceiling(maxTileSlots / 6.0);

                if (rom.HasSpriteSizeInMonsterData)
                {
                    entry.Unk17 = (byte)Math.Min(255, maxTileSlots);
                    entry.Unk18 = (byte)Math.Min(255, maxFileSize);
                }

                if (entry.BodySize * 6 < maxTileSlots)
                {
                    entry.BodySize = minBodySize;
                }

                rom.IsMonsterMdDirty = true;
                updated++;
            }

            sb.AppendLine($"Processed {updated} entries.");
            if (!rom.HasSpriteSizeInMonsterData)
            {
                sb.AppendLine("Note: SpriteSizeInMonsterData patch is not applied; ARM9 MONSTER_SPRITE_DATA updates are omitted in this iteration.");
            }
            Report = sb.ToString().TrimEnd();
            RaisePropertyChanged(nameof(Report));
        }

        public void CheckBodySizes()
        {
            var rom = _main.Parent.Rom;
            if (rom.MonsterMd == null)
            {
                Report = "monster.md is not loaded.";
                RaisePropertyChanged(nameof(Report));
                return;
            }

            if (!rom.HasSpriteSizeInMonsterData)
            {
                Report = "Body size check requires SpriteSizeInMonsterData patch (ARM9 MONSTER_SPRITE_DATA is omitted in this iteration).";
                RaisePropertyChanged(nameof(Report));
                return;
            }

            var issues = new List<string>();
            for (int i = 0; i < rom.MonsterMd.Entries.Count; i++)
            {
                var entry = rom.MonsterMd.Entries[i];
                int expected = (int)Math.Ceiling(entry.Unk17 / 6.0);
                if (entry.BodySize < expected)
                {
                    issues.Add($"#{i:0000} (Entity {entry.EntityID}): body_size={entry.BodySize}, expected >= {expected} (unk17={entry.Unk17})");
                }
            }

            Report = issues.Count == 0
                ? "All body sizes are valid."
                : string.Join(Environment.NewLine, issues);
            RaisePropertyChanged(nameof(Report));
        }

        public SpriteCheckerTabViewModel Self => this;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(SpriteCheckerTabViewModel));
        }
    }
}
