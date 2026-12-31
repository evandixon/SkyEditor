using SkiaSharp;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.RomEditor.Models.Common.Structures;
using SkyEditor.RomEditor.Models.Explorers.Compression;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers
{
    /// <summary>
    /// Represents a SIR0-wrapped WAN sprite file (used in MONSTER/monster.bin, m_ground.bin, and m_attack.bin).
    /// </summary>
    public class Wan
    {
        // WAN Header
        public ushort ImgType { get; set; } = 1;
        public ushort Unk12 { get; set; }

        // ImageDataInfo
        public ushort Unk13 { get; set; }
        public ushort Is256ColorSprite { get; set; }
        public ushort Unk11 { get; set; }

        // PaletteInfo
        public ushort PaletteUnk3 { get; set; }
        public ushort NbColorsPerRow { get; set; } = 16;
        public ushort PaletteUnk4 { get; set; }
        public ushort PaletteUnk5 { get; set; } = 255;

        // AnimInfo
        public ushort AnimUnk6 { get; set; }
        public ushort AnimUnk7 { get; set; }
        public ushort AnimUnk8 { get; set; }
        public ushort AnimUnk9 { get; set; }
        public ushort AnimUnk10 { get; set; }

        public List<WanPaletteColor> Palette { get; set; } = new List<WanPaletteColor>();
        public List<WanImage> Images { get; set; } = new List<WanImage>();

        /// <summary>
        /// Composite sprite frames referenced by <see cref="WanSequenceFrame.FrameIndex"/>.
        /// Each metaframe is a list of <see cref="WanMetaFramePiece"/> elements positioned relative to the sprite origin
        /// and rendered in reverse list order.
        /// </summary>
        public List<List<WanMetaFramePiece>> MetaFrames { get; set; } = new List<List<WanMetaFramePiece>>();
        public List<WanParticleOffset> ParticleOffsets { get; set; } = new List<WanParticleOffset>();
        public List<WanAnimationGroup> AnimationGroups { get; set; } = new List<WanAnimationGroup>();

        public static Wan FromBytes(byte[] rawSir0Data)
        {
            if (rawSir0Data == null)
            {
                throw new ArgumentNullException(nameof(rawSir0Data));
            }

            using var sir0 = new Sir0(rawSir0Data);
            var span = rawSir0Data.AsSpan();
            int headerOffset = (int)sir0.SubHeaderOffset;

            uint ptrAnimInfo = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(headerOffset + 0x00, 4));
            uint ptrImageDataInfo = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(headerOffset + 0x04, 4));
            var wan = new Wan
            {
                ImgType = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(headerOffset + 0x08, 2)),
                Unk12 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(headerOffset + 0x0A, 2))
            };

            // ImageDataInfo & Palette
            if (ptrImageDataInfo != 0)
            {
                int imgInfoOff = (int)ptrImageDataInfo;
                uint ptrImageDataTable = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(imgInfoOff + 0x00, 4));
                uint ptrPaletteInfo = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(imgInfoOff + 0x04, 4));
                wan.Unk13 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(imgInfoOff + 0x08, 2));
                wan.Is256ColorSprite = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(imgInfoOff + 0x0A, 2));
                wan.Unk11 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(imgInfoOff + 0x0C, 2));
                ushort nbImgs = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(imgInfoOff + 0x0E, 2));

                if (ptrPaletteInfo != 0)
                {
                    int palInfoOff = (int)ptrPaletteInfo;
                    uint ptrPaletteDataBlock = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(palInfoOff + 0x00, 4));
                    wan.PaletteUnk3 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(palInfoOff + 0x04, 2));
                    wan.NbColorsPerRow = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(palInfoOff + 0x06, 2));
                    wan.PaletteUnk4 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(palInfoOff + 0x08, 2));
                    wan.PaletteUnk5 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(palInfoOff + 0x0A, 2));

                    if (ptrPaletteDataBlock != 0 && ptrPaletteInfo > ptrPaletteDataBlock)
                    {
                        int numColors = (int)(ptrPaletteInfo - ptrPaletteDataBlock) / 4;
                        for (int i = 0; i < numColors; i++)
                        {
                            int cOff = (int)ptrPaletteDataBlock + i * 4;
                            wan.Palette.Add(new WanPaletteColor
                            {
                                R = span[cOff],
                                G = span[cOff + 1],
                                B = span[cOff + 2],
                                X = span[cOff + 3]
                            });
                        }
                    }
                }

                if (ptrImageDataTable != 0)
                {
                    for (int i = 0; i < nbImgs; i++)
                    {
                        uint ptrImg = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice((int)ptrImageDataTable + i * 4, 4));
                        var img = new WanImage();
                        int stripOff = (int)ptrImg;
                        while (stripOff + 12 <= span.Length)
                        {
                            uint ptrPixSrc = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(stripOff + 0x00, 4));
                            ushort amt = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(stripOff + 0x04, 2));
                            ushort unk14 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(stripOff + 0x06, 2));
                            uint zSort = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(stripOff + 0x08, 4));
                            stripOff += 12;

                            if (ptrPixSrc == 0 && amt == 0)
                            {
                                break;
                            }

                            var strip = new WanImageStrip
                            {
                                Amount = amt,
                                IsZeroFill = ptrPixSrc == 0,
                                Unk14 = unk14,
                                ZSort = zSort
                            };

                            if (ptrPixSrc != 0 && amt > 0)
                            {
                                strip.Pixels = span.Slice((int)ptrPixSrc, amt).ToArray();
                            }

                            img.Strips.Add(strip);
                        }
                        wan.Images.Add(img);
                    }
                }
            }

            // AnimInfo
            if (ptrAnimInfo != 0)
            {
                int animInfoOff = (int)ptrAnimInfo;
                uint ptrMetaFramesRefTable = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(animInfoOff + 0x00, 4));
                uint ptrOffsetsTable = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(animInfoOff + 0x04, 4));
                uint ptrAnimGroupTable = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(animInfoOff + 0x08, 4));
                ushort nbAnimGroups = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(animInfoOff + 0x0C, 2));
                wan.AnimUnk6 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(animInfoOff + 0x0E, 2));
                wan.AnimUnk7 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(animInfoOff + 0x10, 2));
                wan.AnimUnk8 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(animInfoOff + 0x12, 2));
                wan.AnimUnk9 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(animInfoOff + 0x14, 2));
                wan.AnimUnk10 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(animInfoOff + 0x16, 2));

                // MetaFramesRefTable
                if (ptrMetaFramesRefTable != 0)
                {
                    uint refEnd = ptrOffsetsTable != 0 ? ptrOffsetsTable : ptrAnimGroupTable;
                    if (refEnd > ptrMetaFramesRefTable)
                    {
                        int count = (int)(refEnd - ptrMetaFramesRefTable) / 4;
                        for (int i = 0; i < count; i++)
                        {
                            uint ptrMeta = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice((int)ptrMetaFramesRefTable + i * 4, 4));
                            var pieces = new List<WanMetaFramePiece>();
                            int pOff = (int)ptrMeta;
                            while (pOff + 10 <= span.Length)
                            {
                                var piece = new WanMetaFramePiece
                                {
                                    ImgIndex = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(pOff + 0x00, 2)),
                                    Unk0 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(pOff + 0x02, 2)),
                                    Attr0 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(pOff + 0x04, 2)),
                                    Attr1 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(pOff + 0x06, 2)),
                                    Attr2 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(pOff + 0x08, 2))
                                };
                                pieces.Add(piece);
                                pOff += 10;

                                if ((piece.Attr1 & 0x0800) != 0)
                                {
                                    break;
                                }
                            }
                            wan.MetaFrames.Add(pieces);
                        }
                    }
                }

                // ParticleOffsetsTable
                if (ptrOffsetsTable != 0 && ptrAnimGroupTable > ptrOffsetsTable)
                {
                    int maxByOffset = (int)(ptrAnimGroupTable - ptrOffsetsTable) / 16;
                    int count = wan.MetaFrames.Count > 0 ? Math.Min(wan.MetaFrames.Count, maxByOffset) : maxByOffset;
                    for (int i = 0; i < count; i++)
                    {
                        int oOff = (int)ptrOffsetsTable + i * 16;
                        wan.ParticleOffsets.Add(new WanParticleOffset
                        {
                            HeadX = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(oOff + 0x00, 2)),
                            HeadY = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(oOff + 0x02, 2)),
                            LeftHandX = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(oOff + 0x04, 2)),
                            LeftHandY = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(oOff + 0x06, 2)),
                            RightHandX = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(oOff + 0x08, 2)),
                            RightHandY = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(oOff + 0x0A, 2)),
                            CenterX = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(oOff + 0x0C, 2)),
                            CenterY = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(oOff + 0x0E, 2))
                        });
                    }
                }

                // AnimGroupTable
                if (ptrAnimGroupTable != 0)
                {
                    for (int g = 0; g < nbAnimGroups; g++)
                    {
                        int gOff = (int)ptrAnimGroupTable + g * 8;
                        uint animLoc = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice(gOff + 0x00, 4));
                        ushort animLength = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(gOff + 0x04, 2));
                        ushort unk16 = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(gOff + 0x06, 2));

                        var group = new WanAnimationGroup { Unk16 = unk16 };
                        if (animLoc != 0 && animLength > 0)
                        {
                            for (int s = 0; s < animLength; s++)
                            {
                                uint seqPtr = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice((int)animLoc + s * 4, 4));
                                var seq = new List<WanSequenceFrame>();
                                int fOff = (int)seqPtr;
                                while (fOff + 12 <= span.Length)
                                {
                                    byte dur = span[fOff];
                                    if (dur == 0)
                                    {
                                        break;
                                    }

                                    seq.Add(new WanSequenceFrame
                                    {
                                        FrameDuration = dur,
                                        Flag = span[fOff + 1],
                                        FrameIndex = BinaryPrimitives.ReadUInt16LittleEndian(span.Slice(fOff + 2, 2)),
                                        SpriteOffsetX = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(fOff + 4, 2)),
                                        SpriteOffsetY = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(fOff + 6, 2)),
                                        ShadowOffsetX = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(fOff + 8, 2)),
                                        ShadowOffsetY = BinaryPrimitives.ReadInt16LittleEndian(span.Slice(fOff + 10, 2))
                                    });
                                    fOff += 12;
                                }
                                group.Sequences.Add(seq);
                            }
                        }
                        wan.AnimationGroups.Add(group);
                    }
                }
            }

            return wan;
        }

        public byte[] ToByteArray()
        {
            var sir0 = new Sir0Builder(4);

            // 1. Write MetaFrames
            var metaFramePtrs = new List<int>(MetaFrames.Count);
            foreach (var mf in MetaFrames)
            {
                metaFramePtrs.Add(sir0.Length);
                for (int i = 0; i < mf.Count; i++)
                {
                    var p = mf[i];
                    ushort attr1 = p.Attr1;
                    if (i == mf.Count - 1)
                    {
                        attr1 |= 0x0800;
                    }
                    else
                    {
                        attr1 = (ushort)(attr1 & ~0x0800);
                    }

                    sir0.WriteInt16(p.ImgIndex);
                    sir0.WriteUInt16(p.Unk0);
                    sir0.WriteUInt16(p.Attr0);
                    sir0.WriteUInt16(attr1);
                    sir0.WriteUInt16(p.Attr2);
                }
            }
            sir0.AlignTo(4);

            // 2. Write Animation Sequences and Sequence Pointer Lists
            var animGroupLocs = new List<(int Loc, ushort Count, ushort Unk16)>(AnimationGroups.Count);
            foreach (var group in AnimationGroups)
            {
                if (group.Sequences.Count == 0)
                {
                    animGroupLocs.Add((0, 0, group.Unk16));
                    continue;
                }

                var seqPtrs = new List<int>(group.Sequences.Count);
                foreach (var seq in group.Sequences)
                {
                    seqPtrs.Add(sir0.Length);
                    foreach (var f in seq)
                    {
                        sir0.WriteByte(f.FrameDuration);
                        sir0.WriteByte(f.Flag);
                        sir0.WriteUInt16(f.FrameIndex);
                        sir0.WriteInt16(f.SpriteOffsetX);
                        sir0.WriteInt16(f.SpriteOffsetY);
                        sir0.WriteInt16(f.ShadowOffsetX);
                        sir0.WriteInt16(f.ShadowOffsetY);
                    }
                    // Null terminator (12 zero bytes)
                    sir0.Write(sir0.Length, new byte[12]);
                }

                int seqListPtr = sir0.Length;
                foreach (int sPtr in seqPtrs)
                {
                    sir0.WritePointer(sir0.Length, sPtr);
                }

                animGroupLocs.Add((seqListPtr, (ushort)group.Sequences.Count, group.Unk16));
            }

            // 3. Write MetaFramesRefTable (immediately before ParticleOffsetsTable)
            int ptrMetaFramesRefTable = 0;
            if (metaFramePtrs.Count > 0)
            {
                ptrMetaFramesRefTable = sir0.Length;
                foreach (int ptr in metaFramePtrs)
                {
                    int pos = sir0.Length;
                    sir0.WritePointer(pos, ptr);
                }
            }

            // 4. Write ParticleOffsetsTable (immediately before AnimGroupTable)
            int ptrOffsetsTable = 0;
            if (ParticleOffsets.Count > 0)
            {
                ptrOffsetsTable = sir0.Length;
                foreach (var o in ParticleOffsets)
                {
                    sir0.WriteInt16(o.HeadX);
                    sir0.WriteInt16(o.HeadY);
                    sir0.WriteInt16(o.LeftHandX);
                    sir0.WriteInt16(o.LeftHandY);
                    sir0.WriteInt16(o.RightHandX);
                    sir0.WriteInt16(o.RightHandY);
                    sir0.WriteInt16(o.CenterX);
                    sir0.WriteInt16(o.CenterY);
                }
            }

            // 5. Write AnimGroupTable
            int ptrAnimGroupTable = 0;
            if (animGroupLocs.Count > 0)
            {
                ptrAnimGroupTable = sir0.Length;
                foreach (var (loc, count, unk16) in animGroupLocs)
                {
                    sir0.WriteOptionalPointer(loc);
                    sir0.WriteUInt16(count);
                    sir0.WriteUInt16(unk16);
                }
            }

            // 6. Write Image Pixel Data & Strip Tables
            var imgPtrs = new List<int>(Images.Count);
            foreach (var img in Images)
            {
                var stripPixPtrs = new List<int>(img.Strips.Count);
                foreach (var strip in img.Strips)
                {
                    if (!strip.IsZeroFill && strip.Pixels.Length > 0)
                    {
                        stripPixPtrs.Add(sir0.Length);
                        sir0.Write(sir0.Length, strip.Pixels);
                        sir0.AlignTo(4);
                    }
                    else
                    {
                        stripPixPtrs.Add(0);
                    }
                }

                imgPtrs.Add(sir0.Length);
                for (int i = 0; i < img.Strips.Count; i++)
                {
                    var strip = img.Strips[i];
                    sir0.WriteOptionalPointer(stripPixPtrs[i]);
                    sir0.WriteUInt16(strip.Amount);
                    sir0.WriteUInt16(strip.Unk14);
                    sir0.WriteUInt32(strip.ZSort);
                }
                // Strip terminator (12 zero bytes)
                sir0.Write(sir0.Length, new byte[12]);
            }

            // 7. Write ImageDataTable
            int ptrImageDataTable = 0;
            if (imgPtrs.Count > 0)
            {
                ptrImageDataTable = sir0.Length;
                foreach (int ptr in imgPtrs)
                {
                    sir0.WritePointer(sir0.Length, ptr);
                }
            }

            // 8. Write PaletteDataBlock & PaletteInfo
            int ptrPaletteDataBlock = 0;
            if (Palette.Count > 0)
            {
                ptrPaletteDataBlock = sir0.Length;
                foreach (var c in Palette)
                {
                    sir0.WriteByte(c.R);
                    sir0.WriteByte(c.G);
                    sir0.WriteByte(c.B);
                    sir0.WriteByte(c.X);
                }
            }

            int ptrPaletteInfo = sir0.Length;
            sir0.WriteOptionalPointer(ptrPaletteDataBlock);
            sir0.WriteUInt16(PaletteUnk3);
            sir0.WriteUInt16(NbColorsPerRow);
            sir0.WriteUInt16(PaletteUnk4);
            sir0.WriteUInt16(PaletteUnk5);

            // 9. Write AnimInfo
            int ptrAnimInfo = sir0.Length;
            sir0.WriteOptionalPointer(ptrMetaFramesRefTable);
            sir0.WriteOptionalPointer(ptrOffsetsTable);
            sir0.WriteOptionalPointer(ptrAnimGroupTable);
            sir0.WriteUInt16((ushort)AnimationGroups.Count);
            sir0.WriteUInt16(AnimUnk6);
            sir0.WriteUInt16(AnimUnk7);
            sir0.WriteUInt16(AnimUnk8);
            sir0.WriteUInt16(AnimUnk9);
            sir0.WriteUInt16(AnimUnk10);

            // 10. Write ImageDataInfo
            int ptrImageDataInfo = sir0.Length;
            sir0.WriteOptionalPointer(ptrImageDataTable);
            sir0.WriteOptionalPointer(ptrPaletteInfo);
            sir0.WriteUInt16(Unk13);
            sir0.WriteUInt16(Is256ColorSprite);
            sir0.WriteUInt16(Unk11);
            sir0.WriteUInt16((ushort)Images.Count);

            // 11. Write WAN Header (SIR0 SubHeader)
            sir0.SubHeaderOffset = sir0.Length;
            sir0.WriteOptionalPointer(ptrAnimInfo);
            sir0.WriteOptionalPointer(ptrImageDataInfo);
            sir0.WriteUInt16(ImgType);
            sir0.WriteUInt16(Unk12);

            return sir0.ToByteArray();
        }

        /// <summary>
        /// Computes get_max_blocks() for Sprite Checker (Section 4.6):
        /// max across all MetaFrames of sum(max(1, (twidth * theight) / 4)) over pieces with ImgIndex != -1.
        /// </summary>
        public int GetMaxBlocks()
        {
            if (MetaFrames.Count == 0)
            {
                return 0;
            }

            int maxBlocks = 0;
            foreach (var frame in MetaFrames)
            {
                int frameBlocks = 0;
                foreach (var piece in frame)
                {
                    if (piece.ImgIndex == -1)
                    {
                        continue;
                    }

                    var (tw, th) = piece.GetDimensionsInTiles();
                    frameBlocks += Math.Max(1, (tw * th) / 4);
                }
                if (frameBlocks > maxBlocks)
                {
                    maxBlocks = frameBlocks;
                }
            }
            return maxBlocks;
        }

        public (SKBitmap? Bitmap, int OriginX, int OriginY) RenderMetaFrame(int metaFrameIndex, int scale = 1)
        {
            if (metaFrameIndex < 0 || metaFrameIndex >= MetaFrames.Count)
            {
                return (null, 0, 0);
            }

            var pieces = MetaFrames[metaFrameIndex];
            if (pieces.Count == 0)
            {
                return (null, 0, 0);
            }

            int minX = int.MaxValue;
            int minY = int.MaxValue;
            int maxX = int.MinValue;
            int maxY = int.MinValue;

            var resolvedPieces = new List<(WanMetaFramePiece Piece, int ImgIndex, int X, int Y, int Width, int Height)>(pieces.Count);
            for (int i = 0; i < pieces.Count; i++)
            {
                var piece = pieces[i];
                int imgIndex = piece.ImgIndex;
                if (imgIndex == -1)
                {
                    int tileNum = piece.GetTileNum();
                    for (int prev = i - 1; prev >= 0; prev--)
                    {
                        if (pieces[prev].ImgIndex != -1 && pieces[prev].GetTileNum() == tileNum)
                        {
                            imgIndex = pieces[prev].ImgIndex;
                            break;
                        }
                    }
                }

                var (tw, th) = piece.GetDimensionsInTiles();
                int w = tw * 8;
                int h = th * 8;
                int x = piece.GetXOffset();
                int y = piece.GetYOffset();

                minX = Math.Min(minX, x);
                minY = Math.Min(minY, y);
                maxX = Math.Max(maxX, x + w);
                maxY = Math.Max(maxY, y + h);

                resolvedPieces.Add((piece, imgIndex, x, y, w, h));
            }

            int totalW = Math.Max(1, maxX - minX);
            int totalH = Math.Max(1, maxY - minY);
            var baseBitmap = new SKBitmap(totalW, totalH, SKColorType.Bgra8888, SKAlphaType.Unpremul);
            baseBitmap.Erase(SKColors.Transparent);

            int colorsPerRow = NbColorsPerRow > 0 ? NbColorsPerRow : 16;

            // Draw pieces in reverse list order
            for (int i = resolvedPieces.Count - 1; i >= 0; i--)
            {
                var (piece, imgIndex, xOff, yOff, w, h) = resolvedPieces[i];
                if (imgIndex < 0 || imgIndex >= Images.Count)
                {
                    continue;
                }

                var img = Images[imgIndex];
                var (tw, th) = piece.GetDimensionsInTiles();
                bool hFlip = piece.GetHFlip();
                bool vFlip = piece.GetVFlip();
                bool is256 = piece.GetIs256Color() || Is256ColorSprite != 0;
                int palBase = piece.GetPaletteIndex() * colorsPerRow;

                byte[] unpacked = img.UnpackBytes();
                int dstBaseX = xOff - minX;
                int dstBaseY = yOff - minY;

                for (int ty = 0; ty < th; ty++)
                {
                    for (int tx = 0; tx < tw; tx++)
                    {
                        int tileIdx = ty * tw + tx;
                        int bytesPerTile = is256 ? 64 : 32;
                        int tileByteStart = tileIdx * bytesPerTile;

                        for (int py = 0; py < 8; py++)
                        {
                            for (int px = 0; px < 8; px++)
                            {
                                int colorIdx = 0;
                                if (is256)
                                {
                                    int byteIdx = tileByteStart + py * 8 + px;
                                    if (byteIdx < unpacked.Length)
                                    {
                                        colorIdx = unpacked[byteIdx];
                                    }
                                }
                                else
                                {
                                    int byteIdx = tileByteStart + py * 4 + (px / 2);
                                    if (byteIdx < unpacked.Length)
                                    {
                                        byte b = unpacked[byteIdx];
                                        colorIdx = (px & 1) == 0 ? (b & 0x0F) : ((b >> 4) & 0x0F);
                                    }
                                }

                                if (colorIdx == 0)
                                {
                                    continue;
                                }

                                int palIndex = is256 ? colorIdx : palBase + colorIdx;
                                if (palIndex < 0 || palIndex >= Palette.Count)
                                {
                                    continue;
                                }

                                var c = Palette[palIndex];
                                var skColor = new SKColor(c.R, c.G, c.B, 255);

                                int localX = tx * 8 + px;
                                int localY = ty * 8 + py;
                                if (hFlip) localX = w - 1 - localX;
                                if (vFlip) localY = h - 1 - localY;

                                int drawX = dstBaseX + localX;
                                int drawY = dstBaseY + localY;
                                if (drawX >= 0 && drawX < totalW && drawY >= 0 && drawY < totalH)
                                {
                                    baseBitmap.SetPixel(drawX, drawY, skColor);
                                }
                            }
                        }
                    }
                }
            }

            if (scale <= 1)
            {
                return (baseBitmap, -minX, -minY);
            }

            var scaled = baseBitmap.Resize(
                new SKImageInfo(totalW * scale, totalH * scale, SKColorType.Bgra8888, SKAlphaType.Unpremul),
                new SKSamplingOptions(SKFilterMode.Nearest, SKMipmapMode.None));
            baseBitmap.Dispose();
            return (scaled, -minX * scale, -minY * scale);
        }

        public byte[]? RenderMetaFramePng(int metaFrameIndex, int scale = 1)
        {
            var (bmp, _, _) = RenderMetaFrame(metaFrameIndex, scale);
            if (bmp == null)
            {
                return null;
            }
            using (bmp)
            using (var img = SKImage.FromBitmap(bmp))
            using (var data = img.Encode(SKEncodedImageFormat.Png, 100))
            {
                return data.ToArray();
            }
        }
    }
}
