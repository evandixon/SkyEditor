using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using System;
using System.Buffers.Binary;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class ExplorersOverlay11
    {
        private const int GroundIdleAnimTableLength = 0x800;

        private readonly byte[] _rawData;
        private readonly LanguageString.Region _region;

        public ExplorersOverlay11(byte[] rawData, LanguageString.Region region)
        {
            _rawData = rawData ?? throw new ArgumentNullException(nameof(rawData));
            _region = region;

            int checkOffset = region == LanguageString.Region.Europe ? 0x19B70 : 0x19B10;
            HasChangePokemonGroundAnim = _rawData.Length >= checkOffset + 4 &&
                BinaryPrimitives.ReadUInt32LittleEndian(_rawData.AsSpan(checkOffset, 4)) != 0xE59F2F9C;

            int tableOffset = GetGroundIdleAnimTableOffset(region);
            if (HasChangePokemonGroundAnim && _rawData.Length >= tableOffset + GroundIdleAnimTableLength)
            {
                GroundIdleAnims = Overlay11MonsterGroundIdleAnim.FromBytes(
                    _rawData.AsSpan(tableOffset, GroundIdleAnimTableLength));
            }
        }

        public bool HasChangePokemonGroundAnim { get; }
        public Overlay11MonsterGroundIdleAnim? GroundIdleAnims { get; }

        public static async Task<ExplorersOverlay11> OpenFile(string filename, IFileSystem provider, LanguageString.Region region)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return new ExplorersOverlay11(rawData, region);
        }

        public byte[] ToByteArray()
        {
            if (GroundIdleAnims != null)
            {
                int tableOffset = GetGroundIdleAnimTableOffset(_region);
                byte[] tableBytes = GroundIdleAnims.ToByteArray();
                int copyLen = Math.Min(tableBytes.Length, Math.Min(GroundIdleAnimTableLength, _rawData.Length - tableOffset));
                if (copyLen > 0)
                {
                    Buffer.BlockCopy(tableBytes, 0, _rawData, tableOffset, copyLen);
                }
            }
            return _rawData;
        }

        public Task Save(string destination, IFileSystem provider)
        {
            return provider.WriteAllBytesAsync(destination, ToByteArray());
        }

        private static int GetGroundIdleAnimTableOffset(LanguageString.Region region) =>
            region == LanguageString.Region.Europe ? 0x19B74 : 0x19B14;
    }
}
