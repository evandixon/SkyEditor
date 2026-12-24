using System.Collections.Generic;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    public sealed class MonsterXmlGenderedEntity
    {
        public ushort PokeID { get; set; }
        public ushort Unk31 { get; set; }
        public ushort PokedexNumber { get; set; }
        public ushort MovementSpeed { get; set; }
        public short SpriteIndex { get; set; }
        public byte Gender { get; set; }
        public byte BodySize { get; set; }
        public byte PrimaryType { get; set; }
        public byte SecondaryType { get; set; }
        public byte MovementType { get; set; }
        public byte IQGroup { get; set; }
        public byte PrimaryAbility { get; set; }
        public byte SecondaryAbility { get; set; }
        public ushort ExpYield { get; set; }
        public short RecruitRate1 { get; set; }
        public short RecruitRate2 { get; set; }
        public short Weight { get; set; }
        public short Size { get; set; }
        public byte Unk17 { get; set; }
        public byte Unk18 { get; set; }
        public sbyte ShadowSize { get; set; }
        public sbyte AsleepChance { get; set; }
        public byte HpRegen { get; set; }
        public sbyte Unk21h { get; set; }
        public short BasePokemonIndex { get; set; }
        public short Unk27 { get; set; }
        public short Unk28 { get; set; }
        public short Unk29 { get; set; }
        public short Unk30 { get; set; }
        public byte? Personality { get; set; }
        public bool ShouldSerializePersonality() => Personality.HasValue;
        public byte? IdleAnim { get; set; }
        public bool ShouldSerializeIdleAnim() => IdleAnim.HasValue;
        public MonsterXmlEvolutionReq EvolutionReq { get; set; } = new();
        public MonsterXmlBaseStats BaseStats { get; set; } = new();

        [XmlArray("ExclusiveItems")]
        [XmlArrayItem("ItemID")]
        public List<short> ExclusiveItems { get; set; } = [];

        public MonsterXmlBitfield Bitfield { get; set; } = new();
    }
}
