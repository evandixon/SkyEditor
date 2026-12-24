namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    public sealed class MonsterXmlLevelGrowth
    {
        public int RequiredExp { get; set; }
        public ushort HP { get; set; }
        public byte Attack { get; set; }
        public byte SpAttack { get; set; }
        public byte Defense { get; set; }
        public byte SpDefense { get; set; }
    }
}
