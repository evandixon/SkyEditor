using System.Collections.Generic;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    public sealed class MonsterXmlMoveset
    {
        [XmlArray("LevelUpMoves")]
        [XmlArrayItem("Learn")]
        public List<MonsterXmlLearn> LevelUpMoves { get; set; } = [];

        [XmlArray("EggMoves")]
        [XmlArrayItem("MoveID")]
        public List<ushort> EggMoves { get; set; } = [];

        [XmlArray("HmTmMoves")]
        [XmlArrayItem("MoveID")]
        public List<ushort> HmTmMoves { get; set; } = [];
    }
}
