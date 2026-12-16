using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class MonsterMDEntry
    {
        public enum PokemonGender : byte
        {
            Invalid = 0,
            Male = 1,
            Female = 2,
            Genderless = 3
        }

        public enum PokemonEvolutionMethod : ushort
        {
            None = 0,
            Level = 1,
            IQ = 2,
            Items = 3,
            Unknown = 4,
            LinkCable = 5
        }

        public enum EvolutionaryItem : byte
        {
            None = 0,
            LinkCable = 1,
            Unknown2 = 2,
            Unknown3 = 3,
            Unknown4 = 4,
            SunRibbon = 5,
            LunarRibbon = 6,
            BeautyScarf = 7
        }

        public enum PokemonMovementType : byte
        {
            Standard = 0,
            Unknown1 = 1,
            Hovering = 2,
            Unknown3 = 3,
            Lava = 4,
            Water = 5
        }

        public ushort EntityID { get; set; }
        public ushort Unk_02 { get; set; }
        public ushort DexNumber { get; set; }
        public ushort Unk_06 { get; set; }
        public ushort EvolveFrom { get; set; }
        public PokemonEvolutionMethod EvolveMethod { get; set; }
        public ushort EvolveParam { get; set; }
        public EvolutionaryItem EvolveItem { get; set; }
        public ushort SpriteIndex { get; set; }
        public PokemonGender Gender { get; set; }
        public byte BodySize { get; set; }
        public byte MainType { get; set; }
        public byte AltType { get; set; }
        public PokemonMovementType MovementType { get; set; }
        public byte IqGroup { get; set; }
        public byte Ability1 { get; set; }
        public byte Ability2 { get; set; }
        public ushort Unk_1a { get; set; }
        public ushort ExpYield { get; set; }
        public ushort RecruitRate { get; set; }
        public ushort BaseHP { get; set; }
        public ushort RecruitRate2 { get; set; }
        public byte BaseATK { get; set; }
        public byte BaseSPATK { get; set; }
        public byte BaseDEF { get; set; }
        public byte BaseSPDEF { get; set; }
        public ushort Weight { get; set; }
        public ushort Size { get; set; }
        public uint Unk_29 { get; set; }
        public ushort BaseFormIndex { get; set; }
        public ushort ExclusiveItem1 { get; set; }
        public ushort ExclusiveItem2 { get; set; }
        public ushort ExclusiveItem3 { get; set; }
        public ushort ExclusiveItem4 { get; set; }
        public ushort Unk3C { get; set; }
        public ushort Unk3E { get; set; }
        public ushort Unk40 { get; set; }
        public ushort Unk42 { get; set; }

        public static MonsterMDEntry FromBytes(byte[] rawData)
        {
            return new MonsterMDEntry
            {
                EntityID = BitConverter.ToUInt16(rawData, 0),
                Unk_02 = BitConverter.ToUInt16(rawData, 2),
                DexNumber = BitConverter.ToUInt16(rawData, 4),
                Unk_06 = BitConverter.ToUInt16(rawData, 6),
                EvolveFrom = BitConverter.ToUInt16(rawData, 8),
                EvolveMethod = (PokemonEvolutionMethod)BitConverter.ToUInt16(rawData, 0xA),
                EvolveParam = BitConverter.ToUInt16(rawData, 0xC),
                EvolveItem = (EvolutionaryItem)BitConverter.ToUInt16(rawData, 0xE),
                SpriteIndex = BitConverter.ToUInt16(rawData, 0x10),
                Gender = (PokemonGender)rawData[0x12],
                BodySize = rawData[0x13],
                MainType = rawData[0x14],
                AltType = rawData[0x15],
                MovementType = (PokemonMovementType)rawData[0x16],
                IqGroup = rawData[0x17],
                Ability1 = rawData[0x18],
                Ability2 = rawData[0x19],
                Unk_1a = BitConverter.ToUInt16(rawData, 0x1A),
                ExpYield = BitConverter.ToUInt16(rawData, 0x1C),
                RecruitRate = BitConverter.ToUInt16(rawData, 0x1E),
                BaseHP = BitConverter.ToUInt16(rawData, 0x20),
                RecruitRate2 = BitConverter.ToUInt16(rawData, 0x22),
                BaseATK = rawData[0x24],
                BaseSPATK = rawData[0x25],
                BaseDEF = rawData[0x26],
                BaseSPDEF = rawData[0x27],
                Weight = BitConverter.ToUInt16(rawData, 0x28),
                Size = BitConverter.ToUInt16(rawData, 0x2A),
                Unk_29 = BitConverter.ToUInt16(rawData, 0x30),
                BaseFormIndex = BitConverter.ToUInt16(rawData, 0x32),
                ExclusiveItem1 = BitConverter.ToUInt16(rawData, 0x34),
                ExclusiveItem2 = BitConverter.ToUInt16(rawData, 0x36),
                ExclusiveItem3 = BitConverter.ToUInt16(rawData, 0x38),
                ExclusiveItem4 = BitConverter.ToUInt16(rawData, 0x3A),
                Unk3C = BitConverter.ToUInt16(rawData, 0x3C),
                Unk3E = BitConverter.ToUInt16(rawData, 0x3E),
                Unk40 = BitConverter.ToUInt16(rawData, 0x40),
                Unk42 = BitConverter.ToUInt16(rawData, 0x42)
            };
        }
    }

    public class MonsterMDFile
    {
        public static MonsterMDFile FromBytes(byte[] rawData)
        {
            var result = new MonsterMDFile();
            result.ProcessData(rawData);
            return result;
        }

        public static async Task<MonsterMDFile> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData);
        }

        private int Magic { get; set; }
        private uint NumberOfEntries { get; set; }
        public List<MonsterMDEntry> Entries { get; set; } = new List<MonsterMDEntry>();

        protected void ProcessData(byte[] rawData)
        {
            Entries = new List<MonsterMDEntry>();
            Magic = BitConverter.ToInt32(rawData, 0); // MD\0\0
            NumberOfEntries = BitConverter.ToUInt32(rawData, 4);
            for (uint count = 0; count < NumberOfEntries; count++)
            {
                Entries.Add(MonsterMDEntry.FromBytes(rawData.Skip((int)(8 + count * 0x44)).Take(0x44).ToArray()));
            }
        }
    }
}
