namespace SkyEditor.RomEditor.Models.Explorers
{
    /// <summary>
    /// Represents a single rectangular OAM-style tile piece within a metaframe.
    /// A metaframe is a composite sprite frame (referenced by <see cref="WanSequenceFrame.FrameIndex"/>)
    /// built from one or more <see cref="WanMetaFramePiece"/> entries, each specifying an image source,
    /// tile dimensions, signed offset, flip flags, and palette index.
    /// </summary>
    public class WanMetaFramePiece
    {
        private static readonly (int WidthTiles, int HeightTiles)[] DimTable =
        [
            (1, 1), // 0
            (2, 2), // 1
            (4, 4), // 2
            (8, 8), // 3
            (2, 1), // 4
            (4, 1), // 5
            (4, 2), // 6
            (8, 4), // 7
            (1, 2), // 8
            (1, 4), // 9
            (2, 4), // 10
            (4, 8)  // 11
        ];

        public short ImgIndex { get; set; }
        public ushort Unk0 { get; set; }
        public ushort Attr0 { get; set; }
        public ushort Attr1 { get; set; }
        public ushort Attr2 { get; set; }

        public (int WidthTiles, int HeightTiles) GetDimensionsInTiles()
        {
            int res = ((Attr1 & 0xC000) >> 14) | ((Attr0 & 0xC000) >> 12);
            return res >= 0 && res < DimTable.Length ? DimTable[res] : (1, 1);
        }

        public int GetXOffset() => (Attr1 & 0x01FF) - 256;
        public int GetYOffset() => (Attr0 & 0x03FF) - 512;
        public bool GetHFlip() => (Attr1 & 0x1000) != 0;
        public bool GetVFlip() => (Attr1 & 0x2000) != 0;
        public int GetTileNum() => Attr2 & 0x03FF;
        public int GetPaletteIndex() => (Attr2 & 0xF000) >> 12;
        public bool GetIs256Color() => (Attr0 & 0x2000) != 0;
    }
}
