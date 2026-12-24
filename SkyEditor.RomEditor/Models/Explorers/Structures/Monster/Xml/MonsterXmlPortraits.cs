using System.Collections.Generic;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    public sealed class MonsterXmlPortraits
    {
        [XmlElement("Portrait")]
        public List<MonsterXmlPortrait> Portraits { get; set; } = [];
    }
}
