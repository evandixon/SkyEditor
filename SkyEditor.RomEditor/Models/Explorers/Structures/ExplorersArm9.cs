using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using System;
using System.Buffers.Binary;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class ExplorersArm9
    {
        private readonly byte[] _rawData;

        public ExplorersArm9(byte[] rawData, LanguageString.Region region)
        {
            _rawData = rawData ?? throw new ArgumentNullException(nameof(rawData));

            int expandOffset = region == LanguageString.Region.Europe ? 0x54818 : 0x5449C;
            HasExpandPokeList = _rawData.Length >= expandOffset + 4 &&
                BinaryPrimitives.ReadUInt32LittleEndian(_rawData.AsSpan(expandOffset, 4)) != 0x00000483;

            int spriteSizeOffset = region == LanguageString.Region.Europe ? 0x52B1C : 0x527E4;
            HasSpriteSizeInMonsterData = _rawData.Length >= spriteSizeOffset + 4 &&
                BinaryPrimitives.ReadUInt32LittleEndian(_rawData.AsSpan(spriteSizeOffset, 4)) != 0xE3A01F96;
        }

        public bool HasExpandPokeList { get; }
        public bool HasSpriteSizeInMonsterData { get; }

        public static async Task<ExplorersArm9> OpenFile(string filename, IFileSystem provider, LanguageString.Region region)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return new ExplorersArm9(rawData, region);
        }
    }
}
