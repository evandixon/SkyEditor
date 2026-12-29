using Mimeo.DynamicUI;
using SkyEditor.RomEditor.Models.Explorers.Structures;

namespace SkyEditor.RomEditor.ViewModels.Explorers.Structures
{
    public class LanguageStringViewModel : SectionViewModel
    {
        public sealed record CategoryInfo(string Key, string? ResourceKey);

        private readonly LanguageString model;
        private readonly string? headerName;
        private readonly Action<int>? onEntryChanged;

        public LanguageStringViewModel(LanguageString model, string? headerName = null, Action<int>? onEntryChanged = null)
        {
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.headerName = headerName;
            this.onEntryChanged = onEntryChanged;

            var blocks = model.GetAllStringBlocks();
            int count = model.Items.Count;
            var resolvedBlocks = new LanguageStringBlock?[count];

            for (int idx = 0; idx < count; idx++)
            {
                LanguageStringBlock? best = null;
                int bestLen = int.MaxValue;
                foreach (var (block, start, blockCount) in blocks)
                {
                    if (idx >= start && idx < start + blockCount)
                    {
                        if (blockCount < bestLen)
                        {
                            bestLen = blockCount;
                            best = block;
                        }
                    }
                }
                resolvedBlocks[idx] = best;
            }

            var categories = new List<CategoryInfo>();
            var seenCategories = new HashSet<string>(StringComparer.Ordinal);
            var entries = new List<StringEntryViewModel>(count);

            int i = 0;
            while (i < count)
            {
                if (resolvedBlocks[i] is LanguageStringBlock blk)
                {
                    string key = blk.ToString();
                    if (seenCategories.Add(key))
                    {
                        categories.Add(new CategoryInfo(key, $"languagestringrange_{key.ToLowerInvariant()}"));
                    }
                    entries.Add(new StringEntryViewModel
                    {
                        Index = i,
                        Category = key,
                        Value = model.Items[i]
                    });
                    i++;
                }
                else
                {
                    int gapStart = i;
                    while (i < count && resolvedBlocks[i] == null)
                    {
                        i++;
                    }
                    int gapEnd = i - 1;
                    string gapKey = gapStart == gapEnd ? $"({gapStart + 1})" : $"({gapStart + 1}-{gapEnd + 1})";
                    if (seenCategories.Add(gapKey))
                    {
                        categories.Add(new CategoryInfo(gapKey, null));
                    }
                    for (int g = gapStart; g <= gapEnd; g++)
                    {
                        entries.Add(new StringEntryViewModel
                        {
                            Index = g,
                            Category = gapKey,
                            Value = model.Items[g]
                        });
                    }
                }
            }

            Categories = categories;
            Items = entries;
        }

        public override string? HeaderName => headerName;
        public override bool HideFieldNames => true;
        public LanguageStringViewModel Self => this;

        public IReadOnlyList<CategoryInfo> Categories { get; }
        public List<StringEntryViewModel> Items { get; set; }

        public void NotifyEntryChanged(StringEntryViewModel entry)
        {
            if (entry.Index >= 0 && entry.Index < model.Items.Count &&
                !string.Equals(model.Items[entry.Index], entry.Value, StringComparison.Ordinal))
            {
                model.Items[entry.Index] = entry.Value;
                onEntryChanged?.Invoke(entry.Index);
            }
        }

        public LanguageString ToModel()
        {
            model.Items = Items.Select(i => i.Value).ToList();
            return model;
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(LanguageStringViewModel));
        }

        public class StringEntryViewModel : ViewModel
        {
            public int Index { get; set; }
            public int DisplayIndex => Index + 1;
            public string Category { get; set; } = string.Empty;
            public string Value { get; set; } = string.Empty;

            protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
            {
                yield return FormField(() => DisplayIndex);
                yield return FormField(() => Value);
            }
        }
    }
}
