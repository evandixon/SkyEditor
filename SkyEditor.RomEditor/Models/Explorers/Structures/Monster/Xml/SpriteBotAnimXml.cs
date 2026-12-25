using System.Collections.Generic;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    public sealed class SpriteBotAnimXml
    {
        public string Name { get; set; } = string.Empty;
        public int Index { get; set; } = -1;
        public bool ShouldSerializeIndex() => Index >= 0;

        public int FrameWidth { get; set; }
        public bool ShouldSerializeFrameWidth() => string.IsNullOrEmpty(CopyOf) && FrameWidth > 0;

        public int FrameHeight { get; set; }
        public bool ShouldSerializeFrameHeight() => string.IsNullOrEmpty(CopyOf) && FrameHeight > 0;

        public int RushFrame { get; set; } = -1;
        public bool ShouldSerializeRushFrame() => string.IsNullOrEmpty(CopyOf) && RushFrame >= 0;

        public int HitFrame { get; set; } = -1;
        public bool ShouldSerializeHitFrame() => string.IsNullOrEmpty(CopyOf) && HitFrame >= 0;

        public int ReturnFrame { get; set; } = -1;
        public bool ShouldSerializeReturnFrame() => string.IsNullOrEmpty(CopyOf) && ReturnFrame >= 0;

        public string? CopyOf { get; set; }
        public bool ShouldSerializeCopyOf() => !string.IsNullOrEmpty(CopyOf);

        [XmlArray("Durations")]
        [XmlArrayItem("Duration")]
        public List<byte> Durations { get; set; } = [];
        public bool ShouldSerializeDurations() => string.IsNullOrEmpty(CopyOf) && Durations.Count > 0;
    }
}
