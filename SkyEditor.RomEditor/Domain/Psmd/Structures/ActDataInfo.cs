using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Domain.Psmd.Structures
{
    public class ActDataInfo
    {
        public class ActDataInfoEntry
        {
            public ushort EffectRate { get; set; }
            public ushort HPBellyChangeValue { get; set; }
            public bool TrapFlag { get; set; }
            public ushort StatusChange { get; set; }
            public ushort StatChangeIndex { get; set; }
            public ushort TypeChange { get; set; }
            public ushort TerrainChange { get; set; }

            /// <summary>Value should be a percentage from 0 to 100, but 101 is a sure shot.</summary>
            public byte BaseAccuracy { get; set; }

            /// <summary>Value should be a percentage from 0 to 100, but 101 is a sure shot.</summary>
            public byte MaxAccuracy { get; set; }

            public byte SizeTypeMove { get; set; }

            /// <summary>The type of the move. (1: Normal, 19: No Type)</summary>
            public byte TypeID { get; set; }
            public byte Attribute { get; set; }
            public byte BaseDamage { get; set; }
            public byte MaxDamage { get; set; }
            public byte BasePP { get; set; }
            public byte MaxPP { get; set; }
            public bool CutsCorners { get; set; }
            public bool MoreTimeToAttack { get; set; }
            public byte TilesCount { get; set; }
            public byte Range { get; set; }
            public byte Target { get; set; }
            public bool PiercingAttack { get; set; }
            public bool SleepAttack { get; set; }
            public bool FaintAttack { get; set; }
            public bool NearbyDamage { get; set; }
            public byte HitCounterIndex { get; set; }

            public ActDataInfoEntry(byte[] rawData)
            {
                EffectRate = BitConverter.ToUInt16(rawData, 0x28);
                HPBellyChangeValue = BitConverter.ToUInt16(rawData, 0x2A);
                TrapFlag = BitConverter.ToUInt16(rawData, 0x2E) != 0;
                StatusChange = BitConverter.ToUInt16(rawData, 0x30);
                StatChangeIndex = BitConverter.ToUInt16(rawData, 0x32);
                TypeChange = BitConverter.ToUInt16(rawData, 0x34);
                TerrainChange = BitConverter.ToUInt16(rawData, 0x36);

                BaseAccuracy = rawData[0x58];
                MaxAccuracy = rawData[0x5A];

                SizeTypeMove = rawData[0x7C];
                TypeID = rawData[0x7D];
                Attribute = rawData[0x7E];
                BaseDamage = rawData[0x7F];
                MaxDamage = rawData[0x80];
                BasePP = rawData[0x81];
                MaxPP = rawData[0x82];
                CutsCorners = rawData[0x84] == 1;
                MoreTimeToAttack = rawData[0x85] == 1;
                TilesCount = rawData[0x88];
                Range = rawData[0x8C];
                Target = rawData[0x8D];
                PiercingAttack = rawData[0x8E] == 1;
                SleepAttack = rawData[0x8F] == 1;
                FaintAttack = rawData[0x90] == 1;
                NearbyDamage = rawData[0x92] == 1;
                HitCounterIndex = rawData[0x93];
            }
        }

        public List<ActDataInfoEntry> Entries { get; set; } = new List<ActDataInfoEntry>();

        public static async Task<ActDataInfo> OpenFile(string filename, IFileSystem provider)
        {
            using var f = new BinaryFile(filename, provider);
            return await OpenFile(f).ConfigureAwait(false);
        }

        public static async Task<ActDataInfo> OpenFile(IBinaryDataAccessor f)
        {
            const int entryLength = 160;
            var result = new ActDataInfo();
            long count = f.Length / entryLength;
            for (long i = 0; i < count; i++)
            {
                result.Entries.Add(new ActDataInfoEntry(await f.ReadArrayAsync(i * entryLength, entryLength).ConfigureAwait(false)));
            }
            return result;
        }
    }
}
