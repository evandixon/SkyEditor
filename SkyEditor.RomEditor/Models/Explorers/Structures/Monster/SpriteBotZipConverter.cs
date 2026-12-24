using SkiaSharp;
using SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster
{
    public static class SpriteBotZipConverter
    {
        public static byte[] ExportZip(
            Wan? dungeon,
            Wan? ground,
            Wan? attack,
            sbyte shadowSize,
            IReadOnlyDictionary<string, List<string>>? sprConf)
        {
            var animDataXml = new SpriteBotAnimDataXml { ShadowSize = shadowSize };
            var primary = dungeon ?? ground ?? attack;

            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                if (primary != null)
                {
                    for (int animIdx = 0; animIdx < primary.AnimationGroups.Count; animIdx++)
                    {
                        var group = primary.AnimationGroups[animIdx];
                        if (group.Sequences.Count == 0 || group.Sequences[0].Count == 0)
                        {
                            continue;
                        }

                        string animName = sprConf != null && sprConf.TryGetValue(animIdx.ToString(), out var names) && names.Count > 0
                            ? names[0]
                            : $"Anim{animIdx}";

                        int dirCount = group.Sequences.Count;
                        int frameCount = group.Sequences.Max(s => s.Count);
                        if (frameCount == 0)
                        {
                            continue;
                        }

                        var rendered = new SKBitmap?[dirCount, frameCount];
                        int maxW = 8;
                        int maxH = 8;

                        try
                        {
                            for (int d = 0; d < dirCount; d++)
                            {
                                var seq = group.Sequences[d];
                                for (int f = 0; f < seq.Count; f++)
                                {
                                    var (bmp, _, _) = WanRenderer.RenderMetaFrame(primary, seq[f].FrameIndex, 1);
                                    rendered[d, f] = bmp;
                                    if (bmp != null)
                                    {
                                        maxW = Math.Max(maxW, bmp.Width);
                                        maxH = Math.Max(maxH, bmp.Height);
                                    }
                                }
                            }

                            int cellW = ((maxW + 7) / 8) * 8;
                            int cellH = ((maxH + 7) / 8) * 8;

                            using var sheet = new SKBitmap(cellW * frameCount, cellH * dirCount, SKColorType.Bgra8888, SKAlphaType.Unpremul);
                            using (var canvas = new SKCanvas(sheet))
                            {
                                canvas.Clear(SKColors.Transparent);
                                for (int d = 0; d < dirCount; d++)
                                {
                                    for (int f = 0; f < frameCount; f++)
                                    {
                                        var bmp = rendered[d, f];
                                        if (bmp == null) continue;
                                        int drawX = f * cellW + (cellW - bmp.Width) / 2;
                                        int drawY = d * cellH + (cellH - bmp.Height) / 2;
                                        using var img = SKImage.FromBitmap(bmp);
                                        canvas.DrawImage(img, drawX, drawY, SKSamplingOptions.Default);
                                    }
                                }
                            }

                            using var sheetImg = SKImage.FromBitmap(sheet);
                            using var pngData = sheetImg.Encode(SKEncodedImageFormat.Png, 100);
                            AddZipEntry(zip, $"{animName}-Anim.png", pngData.ToArray());

                            animDataXml.Anims.Add(new SpriteBotAnimXml
                            {
                                Name = animName,
                                Index = animIdx,
                                FrameWidth = cellW,
                                FrameHeight = cellH,
                                Durations = group.Sequences[0]
                                    .Select(sf => (byte)Math.Max(1, (int)sf.FrameDuration))
                                    .ToList()
                            });
                        }
                        finally
                        {
                            for (int d = 0; d < dirCount; d++)
                            {
                                for (int f = 0; f < frameCount; f++)
                                {
                                    rendered[d, f]?.Dispose();
                                }
                            }
                        }
                    }
                }

                var serializer = new XmlSerializer(typeof(SpriteBotAnimDataXml));
                var namespaces = new XmlSerializerNamespaces();
                namespaces.Add(string.Empty, string.Empty);
                using var sw = new StringWriter();
                using (var xw = XmlWriter.Create(sw, new XmlWriterSettings { Indent = true }))
                {
                    serializer.Serialize(xw, animDataXml, namespaces);
                }
                AddZipEntry(zip, "AnimData.xml", System.Text.Encoding.UTF8.GetBytes(sw.ToString()));
            }

            return ms.ToArray();
        }

        public static (Wan Wan, sbyte? ShadowSize) ImportZip(byte[] zipBytes)
        {
            using var ms = new MemoryStream(zipBytes);
            using var zip = new ZipArchive(ms, ZipArchiveMode.Read);

            var animDataEntry = zip.Entries.FirstOrDefault(e =>
                string.Equals(Path.GetFileName(e.FullName), "AnimData.xml", StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidDataException("AnimData.xml was not found in the ZIP archive.");

            SpriteBotAnimDataXml animData;
            using (var s = animDataEntry.Open())
            {
                var serializer = new XmlSerializer(typeof(SpriteBotAnimDataXml));
                animData = serializer.Deserialize(s) as SpriteBotAnimDataXml
                    ?? throw new InvalidDataException("Failed to deserialize AnimData.xml.");
            }

            sbyte? shadowSize = animData.ShadowSize;
            var wan = new Wan();
            var palette = new List<SKColor> { SKColors.Transparent };
            var colorMap = new Dictionary<uint, byte>();

            int maxIndex = animData.Anims.Select(a => a.Index).DefaultIfEmpty(-1).Max();
            for (int i = 0; i <= maxIndex; i++)
            {
                wan.AnimationGroups.Add(new Wan.AnimationGroup());
            }

            foreach (var animNode in animData.Anims)
            {
                string name = animNode.Name;
                int animIdx = animNode.Index;
                int frameW = animNode.FrameWidth;
                int frameH = animNode.FrameHeight;
                if (animIdx < 0 || frameW <= 0 || frameH <= 0)
                {
                    continue;
                }

                var durations = animNode.Durations;

                var pngEntry = zip.Entries.FirstOrDefault(e =>
                    string.Equals(Path.GetFileName(e.FullName), $"{name}-Anim.png", StringComparison.OrdinalIgnoreCase));
                if (pngEntry == null) continue;

                using var pngStream = pngEntry.Open();
                using var sheet = SKBitmap.Decode(pngStream);
                if (sheet == null) continue;

                int cols = Math.Max(1, sheet.Width / frameW);
                int rows = Math.Max(1, sheet.Height / frameH);
                var group = wan.AnimationGroups[animIdx];

                for (int r = 0; r < rows; r++)
                {
                    var seq = new List<Wan.SequenceFrame>(cols);
                    for (int c = 0; c < cols; c++)
                    {
                        int metaFrameIndex = AddFrameFromSheet(wan, sheet, c * frameW, r * frameH, frameW, frameH, palette, colorMap);
                        byte dur = c < durations.Count ? durations[c] : (byte)1;
                        seq.Add(new Wan.SequenceFrame
                        {
                            FrameDuration = dur,
                            FrameIndex = (ushort)metaFrameIndex
                        });
                    }
                    group.Sequences.Add(seq);
                }
            }

            while (wan.Palette.Count < palette.Count)
            {
                var c = palette[wan.Palette.Count];
                wan.Palette.Add(new Wan.PaletteColor { R = c.Red, G = c.Green, B = c.Blue, X = 0 });
            }

            return (wan, shadowSize);
        }

        private static int AddFrameFromSheet(
            Wan wan,
            SKBitmap sheet,
            int srcX,
            int srcY,
            int frameW,
            int frameH,
            List<SKColor> palette,
            Dictionary<uint, byte> colorMap)
        {
            int tw = Math.Max(1, Math.Min(8, (frameW + 7) / 8));
            int th = Math.Max(1, Math.Min(8, (frameH + 7) / 8));
            // Pick valid 4x4/8x8/etc. or 1x1..8x8 OAM size; use 8x8 tiles (res=3) or exact 1-tile pieces
            var pieces = new List<Wan.MetaFramePiece>();
            var tileBytes = new byte[32];

            for (int ty = 0; ty < th; ty++)
            {
                for (int tx = 0; tx < tw; tx++)
                {
                    Array.Clear(tileBytes, 0, tileBytes.Length);
                    bool hasPixels = false;

                    for (int py = 0; py < 8; py++)
                    {
                        for (int px = 0; px < 8; px += 2)
                        {
                            byte low = QuantizePixel(sheet, srcX + tx * 8 + px, srcY + ty * 8 + py, palette, colorMap);
                            byte high = QuantizePixel(sheet, srcX + tx * 8 + px + 1, srcY + ty * 8 + py, palette, colorMap);
                            if (low != 0 || high != 0) hasPixels = true;
                            tileBytes[py * 4 + (px / 2)] = (byte)(low | (high << 4));
                        }
                    }

                    if (!hasPixels) continue;

                    int imgIdx = wan.Images.Count;
                    wan.Images.Add(new Wan.WanImage
                    {
                        Strips = [new Wan.ImageStrip { Pixels = tileBytes.ToArray(), Amount = 32 }]
                    });

                    int xOff = tx * 8 - (frameW / 2);
                    int yOff = ty * 8 - (frameH / 2);
                    ushort attr0 = (ushort)((yOff + 512) & 0x03FF);
                    ushort attr1 = (ushort)((xOff + 256) & 0x01FF);
                    pieces.Add(new Wan.MetaFramePiece
                    {
                        ImgIndex = (short)imgIdx,
                        Attr0 = attr0,
                        Attr1 = attr1,
                        Attr2 = 0
                    });
                }
            }

            if (pieces.Count == 0)
            {
                pieces.Add(new Wan.MetaFramePiece { ImgIndex = -1, Attr1 = 0x0800 });
            }
            else
            {
                pieces[^1].Attr1 |= 0x0800;
            }

            int metaIdx = wan.MetaFrames.Count;
            wan.MetaFrames.Add(pieces);
            return metaIdx;
        }

        private static byte QuantizePixel(SKBitmap sheet, int x, int y, List<SKColor> palette, Dictionary<uint, byte> colorMap)
        {
            if (x < 0 || y < 0 || x >= sheet.Width || y >= sheet.Height) return 0;
            var c = sheet.GetPixel(x, y);
            if (c.Alpha < 128) return 0;

            uint key = ((uint)c.Red << 16) | ((uint)c.Green << 8) | c.Blue;
            if (colorMap.TryGetValue(key, out byte idx)) return idx;

            if (palette.Count < 16)
            {
                idx = (byte)palette.Count;
                palette.Add(new SKColor(c.Red, c.Green, c.Blue, 255));
                colorMap[key] = idx;
                return idx;
            }

            int bestIdx = 1;
            int bestDist = int.MaxValue;
            for (int p = 1; p < palette.Count; p++)
            {
                int dr = c.Red - palette[p].Red;
                int dg = c.Green - palette[p].Green;
                int db = c.Blue - palette[p].Blue;
                int dist = dr * dr + dg * dg + db * db;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestIdx = p;
                }
            }
            return (byte)bestIdx;
        }

        private static void AddZipEntry(ZipArchive zip, string name, byte[] data)
        {
            var entry = zip.CreateEntry(name);
            using var s = entry.Open();
            s.Write(data, 0, data.Length);
        }
    }
}
