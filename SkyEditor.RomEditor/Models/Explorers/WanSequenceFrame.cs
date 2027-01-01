namespace SkyEditor.RomEditor.Models.Explorers
{
    public record class WanSequenceFrame
    {
        public byte FrameDuration { get; set; }
        public byte Flag { get; set; }
        public ushort FrameIndex { get; set; }
        public short SpriteOffsetX { get; set; }
        public short SpriteOffsetY { get; set; }
        public short ShadowOffsetX { get; set; }
        public short ShadowOffsetY { get; set; }
    }
}
