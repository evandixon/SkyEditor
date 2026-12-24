using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public static class WanRenderer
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

        public static (int WidthTiles, int HeightTiles) GetPieceDimensionsInTiles(Wan.MetaFramePiece piece)
        {
            int res = ((piece.Attr1 & 0xC000) >> 14) | ((piece.Attr0 & 0xC000) >> 12);
            return res >= 0 && res < DimTable.Length ? DimTable[res] : (1, 1);
        }

        public static int GetPieceXOffset(Wan.MetaFramePiece piece) => (piece.Attr1 & 0x01FF) - 256;
        public static int GetPieceYOffset(Wan.MetaFramePiece piece) => (piece.Attr0 & 0x03FF) - 512;
        public static bool GetPieceHFlip(Wan.MetaFramePiece piece) => (piece.Attr1 & 0x1000) != 0;
        public static bool GetPieceVFlip(Wan.MetaFramePiece piece) => (piece.Attr1 & 0x2000) != 0;
        public static int GetPieceTileNum(Wan.MetaFramePiece piece) => piece.Attr2 & 0x03FF;
        public static int GetPiecePaletteIndex(Wan.MetaFramePiece piece) => (piece.Attr2 & 0xF000) >> 12;
        public static bool GetPieceIs256Color(Wan.MetaFramePiece piece) => (piece.Attr0 & 0x2000) != 0;

        /// <summary>
        /// Computes get_max_blocks() for Sprite Checker (Section 4.6):
        /// max across all MetaFrames of sum(max(1, (twidth * theight) / 4)) over pieces with ImgIndex != -1.
        /// </summary>
        public static int GetMaxBlocks(Wan wan)
        {
            if (wan == null || wan.MetaFrames.Count == 0)
            {
                return 0;
            }

            int maxBlocks = 0;
            foreach (var frame in wan.MetaFrames)
            {
                int frameBlocks = 0;
                foreach (var piece in frame)
                {
                    if (piece.ImgIndex == -1)
                    {
                        continue;
                    }

                    var (tw, th) = GetPieceDimensionsInTiles(piece);
                    frameBlocks += Math.Max(1, (tw * th) / 4);
                }
                if (frameBlocks > maxBlocks)
                {
                    maxBlocks = frameBlocks;
                }
            }
            return maxBlocks;
        }

        public static (SKBitmap? Bitmap, int OriginX, int OriginY) RenderMetaFrame(Wan wan, int metaFrameIndex, int scale = 1)
        {
            if (wan == null || metaFrameIndex < 0 || metaFrameIndex >= wan.MetaFrames.Count)
            {
                return (null, 0, 0);
            }

            var pieces = wan.MetaFrames[metaFrameIndex];
            if (pieces.Count == 0)
            {
                return (null, 0, 0);
            }

            int minX = int.MaxValue;
            int minY = int.MaxValue;
            int maxX = int.MinValue;
            int maxY = int.MinValue;

            var resolvedPieces = new List<(Wan.MetaFramePiece Piece, int ImgIndex, int X, int Y, int Width, int Height)>(pieces.Count);
            for (int i = 0; i < pieces.Count; i++)
            {
                var piece = pieces[i];
                int imgIndex = piece.ImgIndex;
                if (imgIndex == -1)
                {
                    int tileNum = GetPieceTileNum(piece);
                    for (int prev = i - 1; prev >= 0; prev--)
                    {
                        if (pieces[prev].ImgIndex != -1 && GetPieceTileNum(pieces[prev]) == tileNum)
                        {
                            imgIndex = pieces[prev].ImgIndex;
                            break;
                        }
                    }
                }

                var (tw, th) = GetPieceDimensionsInTiles(piece);
                int w = tw * 8;
                int h = th * 8;
                int x = GetPieceXOffset(piece);
                int y = GetPieceYOffset(piece);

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

            int colorsPerRow = wan.NbColorsPerRow > 0 ? wan.NbColorsPerRow : 16;

            // Draw pieces in reverse list order
            for (int i = resolvedPieces.Count - 1; i >= 0; i--)
            {
                var (piece, imgIndex, xOff, yOff, w, h) = resolvedPieces[i];
                if (imgIndex < 0 || imgIndex >= wan.Images.Count)
                {
                    continue;
                }

                var img = wan.Images[imgIndex];
                var (tw, th) = GetPieceDimensionsInTiles(piece);
                bool hFlip = GetPieceHFlip(piece);
                bool vFlip = GetPieceVFlip(piece);
                bool is256 = GetPieceIs256Color(piece) || wan.Is256ColorSprite != 0;
                int palBase = GetPiecePaletteIndex(piece) * colorsPerRow;

                byte[] unpacked = UnpackImageBytes(img);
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
                                if (palIndex < 0 || palIndex >= wan.Palette.Count)
                                {
                                    continue;
                                }

                                var c = wan.Palette[palIndex];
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

        public static byte[]? RenderMetaFramePng(Wan wan, int metaFrameIndex, int scale = 1)
        {
            var (bmp, _, _) = RenderMetaFrame(wan, metaFrameIndex, scale);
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

        public static byte[]? RenderFirstPreviewPng(Wan wan, int scale = 4)
        {
            if (wan == null)
            {
                return null;
            }

            int metaIdx = 0;
            if (wan.AnimationGroups.Count > 0 && wan.AnimationGroups[0].Sequences.Count > 2 && wan.AnimationGroups[0].Sequences[2].Count > 0)
            {
                metaIdx = wan.AnimationGroups[0].Sequences[2][0].FrameIndex;
            }
            else if (wan.AnimationGroups.Count > 0 && wan.AnimationGroups[0].Sequences.Count > 0 && wan.AnimationGroups[0].Sequences[0].Count > 0)
            {
                metaIdx = wan.AnimationGroups[0].Sequences[0][0].FrameIndex;
            }

            return RenderMetaFramePng(wan, metaIdx, scale);
        }

        private static byte[] UnpackImageBytes(Wan.WanImage img)
        {
            int total = img.Strips.Sum(s => s.IsZeroFill ? s.Amount : s.Pixels.Length);
            var buffer = new byte[total];
            int offset = 0;
            foreach (var strip in img.Strips)
            {
                if (strip.IsZeroFill)
                {
                    offset += strip.Amount;
                }
                else
                {
                    Buffer.BlockCopy(strip.Pixels, 0, buffer, offset, strip.Pixels.Length);
                    offset += strip.Pixels.Length;
                }
            }
            return buffer;
        }
    }
}
