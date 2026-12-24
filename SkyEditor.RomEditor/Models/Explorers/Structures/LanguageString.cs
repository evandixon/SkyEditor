using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.CustomEncoding;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class LanguageString
    {
        public enum Region
        {
            Unknown,
            US,
            Europe
        }

        public enum StringBlock
        {
            ItemNames,
            MoveNames,
            PokemonNames,
            PokemonCategories,
            MoveDescriptions,
            ItemLongDescriptions,
            ItemShortDescriptions,
            TypeNames,
            AbilityNames,
            AbilityDescriptions,
            PortraitNames,
            LocationNames,
            DialogueHealthy,
            DialogueHalfLife,
            DialoguePinch,
            DialogueLevelUp,
            DialogueWait,
            DialogueGroundWait
        }

        public LanguageString()
        {
            Items = new List<string>();
        }

        public static int ConvertEUToUS(int offset)
        {
            if (offset == 3938 || offset == 3939)
            {
                throw new IndexOutOfRangeException("Indexes 3938 and 3939 do not have a US equivalent.");
            }
            else if (offset < 3938)
            {
                return offset;
            }
            else if (3938 < offset && offset < 17600)
            {
                return offset - 2;
            }
            else if (17600 <= offset && offset < 17812)
            {
                throw new NotImplementedException("Conversion in the Staff Credits is currently not supported.");
            }
            else
            {
                return offset - 31;
            }
        }

        public static int ConvertUSToEU(int offset)
        {
            if (offset < 3938)
            {
                return offset;
            }
            else if (3938 <= offset && offset < 17598)
            {
                return offset + 2;
            }
            else if (17598 <= offset && offset < 17781)
            {
                throw new NotImplementedException("Conversion in the Staff Credits is currently not supported.");
            }
            else
            {
                return offset + 31;
            }
        }

        public Region FileRegion
        {
            get
            {
                if (Items.Count == 18451) return Region.US;
                if (Items.Count == 18482) return Region.Europe;
                return Region.Unknown;
            }
        }

        public List<string> Items { get; set; }

        public string this[int index]
        {
            get => Items[index];
            set => Items[index] = value;
        }

        public static async Task<LanguageString> OpenFile(string filename, IFileSystem provider)
        {
            var bytes = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return OpenFile(bytes);
        }

        public static LanguageString OpenFile(byte[] bytes)
        {
            var result = new LanguageString();
            uint offset1 = BitConverter.ToUInt32(bytes, 0);
            var encoding = new Pmd2StringEncoding();

            for (int count = 0; count <= (int)offset1 - 5; count += 4)
            {
                uint startOffset = BitConverter.ToUInt32(bytes, count);
                uint endOffset = startOffset;
                while (endOffset < bytes.Length && bytes[endOffset] != 0)
                {
                    endOffset++;
                }
                result.Items.Add(encoding.GetString(bytes, (int)startOffset, (int)(endOffset - startOffset)));
            }

            return result;
        }

        public byte[] ToByteArray()
        {
            var encoding = new Pmd2StringEncoding();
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

        public (int Begin, int End) GetStringBlockRange(StringBlock block)
        {
            return GetStringBlockRange(block, FileRegion);
        }

        public (int Begin, int End) GetStringBlockRange(StringBlock block, Region region)
        {
            bool isUs = region != Region.Europe;
            return block switch
            {
                StringBlock.ItemNames => isUs ? (6773, 8173) : (6775, 8175),
                StringBlock.MoveNames => isUs ? (8173, 8734) : (8175, 8736),
                StringBlock.PokemonNames => isUs ? (8734, 9334) : (8736, 9336),
                StringBlock.PokemonCategories => isUs ? (9334, 9934) : (9336, 9936),
                StringBlock.MoveDescriptions => isUs ? (10145, 10704) : (10147, 10706),
                StringBlock.ItemLongDescriptions => isUs ? (10704, 12104) : (10706, 12106),
                StringBlock.ItemShortDescriptions => isUs ? (12104, 13504) : (12106, 13506),
                StringBlock.TypeNames => isUs ? (13770, 13789) : (13772, 13791),
                StringBlock.AbilityNames => isUs ? (13789, 13913) : (13791, 13915),
                StringBlock.AbilityDescriptions => isUs ? (13913, 14037) : (13915, 14039),
                StringBlock.PortraitNames => isUs ? (16076, 16108) : (16078, 16110),
                StringBlock.LocationNames => isUs ? (16564, Items.Count) : (16566, Items.Count),
                StringBlock.DialogueHealthy => isUs ? (4628, 5738) : (4630, 5740),
                StringBlock.DialogueHalfLife => isUs ? (5738, 6083) : (5740, 6085),
                StringBlock.DialoguePinch => isUs ? (6083, 6428) : (6085, 6430),
                StringBlock.DialogueLevelUp => isUs ? (3938, 4283) : (3940, 4285),
                StringBlock.DialogueWait => isUs ? (4283, 4628) : (4285, 4630),
                StringBlock.DialogueGroundWait => isUs ? (6428, 6773) : (6430, 6775),
                _ => throw new ArgumentOutOfRangeException(nameof(block), block, null)
            };
        }

        public string GetPokemonName(int pokemonId)
        {
            return FileRegion == Region.US ? Items[8734 + pokemonId] : Items[8736 + pokemonId];
        }

        public string GetPokemonCategory(int pokemonId)
        {
            return FileRegion == Region.US ? Items[9334 + pokemonId] : Items[9336 + pokemonId];
        }

        public string GetItemName(int itemId)
        {
            return FileRegion == Region.US ? Items[6773 + itemId] : Items[6775 + itemId];
        }

        public string GetItemLongDescription(int itemId)
        {
            return FileRegion == Region.US ? Items[10704 + itemId] : Items[10706 + itemId];
        }

        public string GetItemShortDescription(int itemId)
        {
            return FileRegion == Region.US ? Items[12104 + itemId] : Items[12106 + itemId];
        }

        public string GetLocationName(int locationId)
        {
            return FileRegion == Region.US ? Items[16564 + locationId] : Items[16566 + locationId];
        }

        public string GetMoveName(int moveId)
        {
            return FileRegion == Region.US ? Items[8173 + moveId] : Items[8175 + moveId];
        }

        public string GetMoveDescription(int moveId)
        {
            return FileRegion == Region.US ? Items[10145 + moveId] : Items[10147 + moveId];
        }

        public string GetTypeName(int typeId)
        {
            return FileRegion == Region.US ? Items[13770 + typeId] : Items[13772 + typeId];
        }

        public string GetAbilityName(int abilityId)
        {
            return FileRegion == Region.US ? Items[13789 + abilityId] : Items[13791 + abilityId];
        }

        public string GetAbilityDescription(int abilityId)
        {
            return FileRegion == Region.US ? Items[13913 + abilityId] : Items[13915 + abilityId];
        }

        public string GetPortraitName(int portraitId)
        {
            return FileRegion == Region.US ? Items[16076 + portraitId] : Items[16078 + portraitId];
        }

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
