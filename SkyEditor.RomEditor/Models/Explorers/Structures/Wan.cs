using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.RomEditor.Models.Common.Structures;
using SkyEditor.RomEditor.Models.Explorers.Structures.Compression;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    /// <summary>
    /// Represents a SIR0-wrapped WAN sprite file (used in MONSTER/monster.bin, m_ground.bin, and m_attack.bin).
    /// </summary>
    public class Wan
    {
        public class PaletteColor
        {
            public byte R { get; set; }
            public byte G { get; set; }
            public byte B { get; set; }
            public byte X { get; set; }
        }

        public class ImageStrip
        {
            /// <summary>
            /// Pixel data (4bpp or 8bpp). If <see cref="IsZeroFill"/> is true, represents <see cref="Amount"/> zero bytes.
            /// </summary>
            public byte[] Pixels { get; set; } = Array.Empty<byte>();
            public ushort Amount { get; set; }
            public bool IsZeroFill { get; set; }
            public ushort Unk14 { get; set; }
            public uint ZSort { get; set; }
        }

        public class WanImage
        {
            public List<ImageStrip> Strips { get; set; } = new List<ImageStrip>();
        }

        public class MetaFramePiece
        {
            public short ImgIndex { get; set; }
            public ushort Unk0 { get; set; }
            public ushort Attr0 { get; set; }
            public ushort Attr1 { get; set; }
            public ushort Attr2 { get; set; }
        }

        public class ParticleOffset
        {
            public short HeadX { get; set; }
            public short HeadY { get; set; }
            public short LeftHandX { get; set; }
            public short LeftHandY { get; set; }
            public short RightHandX { get; set; }
            public short RightHandY { get; set; }
            public short CenterX { get; set; }
            public short CenterY { get; set; }
        }

        public class SequenceFrame
        {
            public byte FrameDuration { get; set; }
            public byte Flag { get; set; }
            public ushort FrameIndex { get; set; }
            public short SpriteOffsetX { get; set; }
            public short SpriteOffsetY { get; set; }
            public short ShadowOffsetX { get; set; }
            public short ShadowOffsetY { get; set; }
        }

        public class AnimationGroup
        {
            public ushort Unk16 { get; set; }
            public List<List<SequenceFrame>> Sequences { get; set; } = new List<List<SequenceFrame>>();
        }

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

        public List<PaletteColor> Palette { get; set; } = new List<PaletteColor>();
        public List<WanImage> Images { get; set; } = new List<WanImage>();
        public List<List<MetaFramePiece>> MetaFrames { get; set; } = new List<List<MetaFramePiece>>();
        public List<ParticleOffset> ParticleOffsets { get; set; } = new List<ParticleOffset>();
        public List<AnimationGroup> AnimationGroups { get; set; } = new List<AnimationGroup>();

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
                            wan.Palette.Add(new PaletteColor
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

                            var strip = new ImageStrip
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
                            var pieces = new List<MetaFramePiece>();
                            int pOff = (int)ptrMeta;
                            while (pOff + 10 <= span.Length)
                            {
                                var piece = new MetaFramePiece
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
                        wan.ParticleOffsets.Add(new ParticleOffset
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

                        var group = new AnimationGroup { Unk16 = unk16 };
                        if (animLoc != 0 && animLength > 0)
                        {
                            for (int s = 0; s < animLength; s++)
                            {
                                uint seqPtr = BinaryPrimitives.ReadUInt32LittleEndian(span.Slice((int)animLoc + s * 4, 4));
                                var seq = new List<SequenceFrame>();
                                int fOff = (int)seqPtr;
                                while (fOff + 12 <= span.Length)
                                {
                                    byte dur = span[fOff];
                                    if (dur == 0)
                                    {
                                        break;
                                    }

                                    seq.Add(new SequenceFrame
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
    }

    /// <summary>
    /// Helper for loading and saving BinPack archives of WAN sprites
    /// (MONSTER/monster.bin, MONSTER/m_ground.bin, MONSTER/m_attack.bin).
    /// </summary>
    public class WanPack
    {
        public List<Wan> Sprites { get; set; } = new List<Wan>();
        public bool IsCompressed { get; set; }
        public uint ForcedFirstFileOffset { get; set; }

        public static WanPack FromBytes(byte[] rawData, bool isCompressed)
        {
            var pack = BinPack.FromBytes(rawData);
            var result = new WanPack
            {
                IsCompressed = isCompressed,
                ForcedFirstFileOffset = pack.ForcedFirstFileOffset
            };

            foreach (var subFile in pack.SubFiles)
            {
                byte[] wanBytes = isCompressed ? Pkdpx.Decompress(subFile) : subFile;
                result.Sprites.Add(Wan.FromBytes(wanBytes));
            }

            return result;
        }

        public static async Task<WanPack> OpenFile(string filename, IFileSystem provider, bool isCompressed)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData, isCompressed);
        }

        public byte[] ToByteArray()
        {
            var pack = new BinPack
            {
                ForcedFirstFileOffset = ForcedFirstFileOffset
            };

            foreach (var sprite in Sprites)
            {
                byte[] wanBytes = sprite.ToByteArray();
                pack.SubFiles.Add(IsCompressed ? Pkdpx.Compress(wanBytes) : wanBytes);
            }

            return pack.ToByteArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
