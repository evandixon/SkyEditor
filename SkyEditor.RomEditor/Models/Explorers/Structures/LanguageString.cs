using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.CustomEncoding;
using SkyEditor.RomEditor.Infrastructure;
using System.Text.RegularExpressions;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public partial class LanguageString
    {
        public ExplorersRomRegion FileRegion
        {
            get
            {
                if (Items.Count == 18451 // Base game
                    || Items.Count == 22547) // Wii virtual console
                { 
                    return ExplorersRomRegion.US;
                }

                if (Items.Count == 18482 // Base game
                    || Items.Count == 22578) // Wii virtual console
                { 
                    return ExplorersRomRegion.Europe; 
                }

                if (Items.Count == 19009) 
                { 
                    return ExplorersRomRegion.Japan; 
                }

                return ExplorersRomRegion.Unknown;
            }
        }

        public List<string> Items { get; set; } = [];

        public static async Task<LanguageString> OpenFile(string filename, IFileSystem provider)
        {
            var bytes = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return OpenFile(bytes);
        }

        public static LanguageString OpenFile(byte[] bytes)
        {
            var result = new LanguageString();
            int offset1 = BitConverter.ToInt32(bytes, 0);
            var encoding = Pmd2StringEncoding.Instance;

            for (int count = 0; count <= offset1 - 5; count += 4)
            {
                int startOffset = BitConverter.ToInt32(bytes, count);
                int endOffset = startOffset;
                while (endOffset < bytes.Length && bytes[endOffset] != 0)
                {
                    endOffset++;
                }
                result.Items.Add(encoding.GetString(bytes, startOffset, endOffset - startOffset));
            }

            return result;
        }

        public byte[] ToByteArray()
        {
            var encoding = Pmd2StringEncoding.Instance;
            var offsets = new uint[Items.Count + 1];
            var stringDataBytes = new List<byte>();

            for (int count = 0; count < Items.Count; count++)
            {
                uint offset = (uint)(offsets.Length * 4 + stringDataBytes.Count);
                offsets[count] = offset;
                var strBytes = encoding.GetBytes(Items[count].Replace("\r\n", "\r"));
                stringDataBytes.AddRange(strBytes);
                stringDataBytes.Add(0);
            }

            offsets[offsets.Length - 1] = (uint)(offsets.Length * 4 + stringDataBytes.Count);

            var totalData = new List<byte>(offsets.Length * 4 + stringDataBytes.Count);
            foreach (uint offset in offsets)
            {
                totalData.AddRange(BitConverter.GetBytes(offset));
            }
            totalData.AddRange(stringDataBytes);
            return totalData.ToArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }

        private static readonly Dictionary<ExplorersRomRegion, Dictionary<LanguageStringBlock, (int Start, int Count)>> StringBlockRanges = new()
        {
            [ExplorersRomRegion.US] = GetUSStringBlockRanges(),
            [ExplorersRomRegion.Europe] = GetEuropeStringBlockRanges(),
            [ExplorersRomRegion.Japan] = GetJapanStringBlockRanges(),
        };

        public (int Start, int Count) GetStringBlockRange(LanguageStringBlock block)
        {
            if (!StringBlockRanges.TryGetValue(FileRegion, out var map))
            {
                throw new InvalidOperationException($"Unsupported or unknown language string region: {FileRegion}");
            }

            if (map.TryGetValue(block, out var range))
            {
                return range;
            }

            throw new ArgumentOutOfRangeException(nameof(block), block, null);
        }

        public List<string> GetStringBlock(LanguageStringBlock block)
        {
            var (start, count) = GetStringBlockRange(block);
            int clampedCount = Math.Min(Items.Count - start, count);
            if (clampedCount <= 0)
            {
                return [];
            }
            return Items.GetRange(start, clampedCount);
        }

        public string? GetString(LanguageStringBlock block, int index)
        {
            var (start, count) = GetStringBlockRange(block);
            if (index < 0 || index >= count)
            {
                return null;
            }
            int itemIndex = start + index;
            if (itemIndex < 0 || itemIndex >= Items.Count)
            {
                return null;
            }
            return Items[itemIndex];
        }

        public bool SetString(LanguageStringBlock block, int index, string value)
        {
            var (start, count) = GetStringBlockRange(block);
            if (index < 0 || index >= count)
            {
                return false;
            }
            int itemIndex = start + index;
            if (itemIndex < 0 || itemIndex >= Items.Count || string.Equals(Items[itemIndex], value, StringComparison.Ordinal))
            {
                return false;
            }
            Items[itemIndex] = value;
            return true;
        }

        public IReadOnlyList<(LanguageStringBlock Block, int Start, int Count)> GetAllStringBlocks()
        {
            var effectiveRegion = FileRegion switch
            {
                ExplorersRomRegion.Europe => ExplorersRomRegion.Europe,
                ExplorersRomRegion.Japan => ExplorersRomRegion.Japan,
                _ => ExplorersRomRegion.US
            };

            return StringBlockRanges[effectiveRegion]
                .Select(kvp => (Block: kvp.Key, kvp.Value.Start, kvp.Value.Count))
                .OrderBy(x => x.Start)
                .ThenBy(x => x.Count)
                .ToList();
        }

        public string? GetPokemonName(int pokemonId) => GetString(LanguageStringBlock.PokemonNames, pokemonId);
        public string? GetPokemonCategory(int pokemonId) => GetString(LanguageStringBlock.PokemonCategories, pokemonId);
        public string? GetItemName(int itemId) => GetString(LanguageStringBlock.ItemNames, itemId);
        public string? GetItemLongDescription(int itemId) => GetString(LanguageStringBlock.ItemLongDescriptions, itemId);
        public string? GetItemShortDescription(int itemId) => GetString(LanguageStringBlock.ItemShortDescriptions, itemId);
        public string? GetLocationName(int locationId) => GetString(LanguageStringBlock.DungeonNamesMain, locationId);
        public string? GetMoveName(int moveId) => GetString(LanguageStringBlock.MoveNames, moveId);
        public string? GetMoveDescription(int moveId) => GetString(LanguageStringBlock.MoveDescriptions, moveId);
        public string? GetTypeName(int typeId) => GetString(LanguageStringBlock.TypeNames, typeId);
        public string? GetAbilityName(int abilityId) => GetString(LanguageStringBlock.AbilityNames, abilityId);
        public string? GetAbilityDescription(int abilityId) => GetString(LanguageStringBlock.AbilityDescriptions, abilityId);
        public string? GetPortraitName(int portraitId) => GetString(LanguageStringBlock.PortraitNames, portraitId);

        public void UpdatePersonalityTestResult(int resultIndex, int pokemonId)
        {
            var r = new Regex(@"(\[CS\:K\])(.*)(\[CR\])");
            if (pokemonId > 600)
            {
                pokemonId -= 600;
            }
            Items[resultIndex] = r.Replace(Items[resultIndex], "[CS:K]" + GetPokemonName(pokemonId) + "[CR]");
        }
    }
}
