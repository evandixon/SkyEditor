using System.Collections.Generic;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    public sealed class MonsterXmlEntry
    {
        [XmlAttribute("mdIndex")]
        public int MdIndex { get; set; }

        [XmlElement("Strings")]
        public MonsterXmlStrings? Strings { get; set; }

        [XmlElement("GenderedEntity")]
        public List<MonsterXmlGenderedEntity> GenderedEntities { get; set; } = [];

        [XmlElement("Moveset")]
        public List<MonsterXmlMoveset> Movesets { get; set; } = [];

        [XmlElement("MovesetEoT")]
        public List<MonsterXmlMoveset> MovesetsEoT { get; set; } = [];

        [XmlArray("StatsGrowth")]
        [XmlArrayItem("Level")]
        public List<MonsterXmlLevelGrowth>? StatsGrowth { get; set; }

        [XmlElement("Portraits")]
        public List<MonsterXmlPortraits> Portraits { get; set; } = [];
    }
}
