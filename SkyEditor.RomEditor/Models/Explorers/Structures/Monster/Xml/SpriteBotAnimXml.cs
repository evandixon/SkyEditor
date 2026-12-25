using System.Collections.Generic;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    public sealed class SpriteBotAnimXml
    {
        public string Name { get; set; } = string.Empty;
        public int Index { get; set; }
        public int FrameWidth { get; set; }
        public int FrameHeight { get; set; }
        public string? CopyOf { get; set; }

        [XmlArray("Durations")]
        [XmlArrayItem("Duration")]
        public List<byte> Durations { get; set; } = [];
    }
}
