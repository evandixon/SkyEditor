namespace SkyEditor.RomEditor.Models.Explorers
{
    /// <summary>
    /// Represents a single rectangular OAM-style tile piece within a metaframe.
    /// A metaframe is a composite sprite frame (referenced by <see cref="WanSequenceFrame.FrameIndex"/>)
    /// built from one or more <see cref="WanMetaFramePiece"/> entries, each specifying an image source,
    /// tile dimensions, signed offset, flip flags, and palette index.
    /// </summary>
    public record class WanMetaFramePiece
    {
        public const ushort LastPieceFlag = 0x0800;
        public const ushort HFlipFlag = 0x1000;
        public const ushort VFlipFlag = 0x2000;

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

        /// <summary>
        /// All valid DS OAM piece sizes paired with their resolution code, ordered from largest area to smallest.
        /// </summary>
        public static readonly IReadOnlyList<(int Res, int WidthTiles, int HeightTiles)> OamDimensionsByAreaDescending =
            DimTable
                .Select((dim, res) => (Res: res, dim.WidthTiles, dim.HeightTiles))
                .OrderByDescending(d => d.WidthTiles * d.HeightTiles)
                .ThenByDescending(d => d.Res)
                .ToArray();

        public short ImgIndex { get; set; }
        public ushort Unk0 { get; set; }
        public ushort Attr0 { get; set; }
        public ushort Attr1 { get; set; }
        public ushort Attr2 { get; set; }

        public bool IsLastPiece
        {
            get => (Attr1 & LastPieceFlag) != 0;
            set => Attr1 = value ? (ushort)(Attr1 | LastPieceFlag) : (ushort)(Attr1 & ~LastPieceFlag);
        }

        public static WanMetaFramePiece Create(short imgIndex, int xOffset, int yOffset, int resolutionCode, ushort attr2 = 0)
        {
            ushort attr0 = (ushort)(((yOffset + 512) & 0x03FF) | ((resolutionCode & 0x0C) << 12));
            ushort attr1 = (ushort)(((xOffset + 256) & 0x01FF) | ((resolutionCode & 0x03) << 14));
            return new WanMetaFramePiece
            {
                ImgIndex = imgIndex,
                Attr0 = attr0,
                Attr1 = attr1,
                Attr2 = attr2
            };
        }

        public (int WidthTiles, int HeightTiles) GetDimensionsInTiles()
        {
            int res = ((Attr1 & 0xC000) >> 14) | ((Attr0 & 0xC000) >> 12);
            return res >= 0 && res < DimTable.Length ? DimTable[res] : (1, 1);
        }

        public int GetXOffset() => (Attr1 & 0x01FF) - 256;
        public int GetYOffset() => (Attr0 & 0x03FF) - 512;
        public bool GetHFlip() => (Attr1 & HFlipFlag) != 0;
        public bool GetVFlip() => (Attr1 & VFlipFlag) != 0;
        public int GetTileNum() => Attr2 & 0x03FF;
        public int GetPaletteIndex() => (Attr2 & 0xF000) >> 12;
        public bool GetIs256Color() => (Attr0 & 0x2000) != 0;

        public void SetXOffset(int xOffset) => Attr1 = (ushort)((Attr1 & ~0x01FF) | ((xOffset + 256) & 0x01FF));
        public void SetYOffset(int yOffset) => Attr0 = (ushort)((Attr0 & ~0x03FF) | ((yOffset + 512) & 0x03FF));
        public void SetHFlip(bool flip) => Attr1 = flip ? (ushort)(Attr1 | HFlipFlag) : (ushort)(Attr1 & ~HFlipFlag);
        public void SetVFlip(bool flip) => Attr1 = flip ? (ushort)(Attr1 | VFlipFlag) : (ushort)(Attr1 & ~VFlipFlag);
    }
}
