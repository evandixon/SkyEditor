using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon;
using System.Text;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class SpriteCheckerTabViewModel : SectionViewModel
    {
        private readonly MonsterMDFile _monsterMd;
        private readonly bool _hasSpriteSizeInMonsterData;
        private readonly PokemonFormSpritesViewModel _sprites;

        public SpriteCheckerTabViewModel(
            MonsterMDFile monsterMd,
            bool hasSpriteSizeInMonsterData,
            PokemonFormSpritesViewModel sprites)
        {
            _monsterMd = monsterMd ?? throw new ArgumentNullException(nameof(monsterMd));
            _hasSpriteSizeInMonsterData = hasSpriteSizeInMonsterData;
            _sprites = sprites ?? throw new ArgumentNullException(nameof(sprites));
        }

        public override string? HeaderName => "Sprite Checker";
        public override bool HideFieldNames => true;

        public string Report { get; private set; } = string.Empty;

        public void FixSpriteInfo()
        {
            int updated = 0;
            var sb = new StringBuilder();
            for (int i = 0; i < _monsterMd.Entries.Count; i++)
            {
                var entry = _monsterMd.Entries[i];
                if (entry.SpriteIndex < 0)
                {
                    if (_hasSpriteSizeInMonsterData)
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

                if (_hasSpriteSizeInMonsterData)
                {
                    entry.Unk17 = (byte)Math.Min(255, maxTileSlots);
                    entry.Unk18 = (byte)Math.Min(255, maxFileSize);
                }

                if (entry.BodySize * 6 < maxTileSlots)
                {
                    entry.BodySize = minBodySize;
                }

                updated++;
            }

            sb.AppendLine($"Processed {updated} entries.");
            if (!_hasSpriteSizeInMonsterData)
            {
                sb.AppendLine("Note: SpriteSizeInMonsterData patch is not applied; ARM9 MONSTER_SPRITE_DATA updates are omitted in this iteration.");
            }
            Report = sb.ToString().TrimEnd();
            RaisePropertyChanged(nameof(Report));
        }

        public void CheckBodySizes()
        {
            if (!_hasSpriteSizeInMonsterData)
            {
                Report = "Body size check requires SpriteSizeInMonsterData patch (ARM9 MONSTER_SPRITE_DATA is omitted in this iteration).";
                RaisePropertyChanged(nameof(Report));
                return;
            }

            var issues = new List<string>();
            for (int i = 0; i < _monsterMd.Entries.Count; i++)
            {
                var entry = _monsterMd.Entries[i];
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
