using System.Collections.Generic;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    [XmlRoot("AnimData")]
    public sealed class SpriteBotAnimDataXml
    {
        public sbyte ShadowSize { get; set; }

        [XmlArray("Anims")]
        [XmlArrayItem("Anim")]
        public List<SpriteBotAnimXml> Anims { get; set; } = [];
    }
}
