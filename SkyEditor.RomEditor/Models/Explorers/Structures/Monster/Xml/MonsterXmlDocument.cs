using System.Collections.Generic;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    [XmlRoot("Pokemon")]
    public sealed class MonsterXmlDocument
    {
        [XmlAttribute("gameVersion")]
        public string GameVersion { get; set; } = string.Empty;

        [XmlElement("Entry")]
        public List<MonsterXmlEntry> Entries { get; set; } = [];
    }
}
