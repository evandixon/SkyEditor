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
        public static string GetDefaultAnimationName(int index) => index switch
        {
            0 => "Walk",
            1 => "Attack",
            2 => "Alternate Attack 1",
            3 => "Alternate Attack 2",
            4 => "Alternate Attack 3",
            5 => "Sleep",
            6 => "Hurt",
            7 => "Idle",
            8 => "Swing",
            9 => "Double",
            10 => "Hop",
            11 => "Charge",
            12 => "Rotate",
            _ => $"Anim{index}"
        };

        public static byte[] ExportZip(
            Wan? dungeon,
            Wan? ground,
            Wan? attack,
            sbyte shadowSize,
            IReadOnlyDictionary<string, List<string>>? sprConf)
        {
            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                ExportCore(dungeon, ground, attack, shadowSize, sprConf, (name, data) => AddZipEntry(zip, name, data));
            }
            return ms.ToArray();
        }

        public static void ExportToDirectory(
            string directoryPath,
            Wan? dungeon,
            Wan? ground,
            Wan? attack,
            sbyte shadowSize,
            IReadOnlyDictionary<string, List<string>>? sprConf)
        {
            Directory.CreateDirectory(directoryPath);
            ExportCore(dungeon, ground, attack, shadowSize, sprConf,
                (name, data) => File.WriteAllBytes(Path.Combine(directoryPath, name), data));
        }

        private static void ExportCore(
            Wan? dungeon,
            Wan? ground,
            Wan? attack,
            sbyte shadowSize,
            IReadOnlyDictionary<string, List<string>>? sprConf,
            Action<string, byte[]> writeEntry)
        {
            var animDataXml = new SpriteBotAnimDataXml { ShadowSize = shadowSize };
            var sources = new[] { dungeon, ground, attack }.Where(w => w != null).Cast<Wan>().ToArray();
            int maxAnimCount = sources.Length > 0 ? sources.Max(w => w.AnimationGroups.Count) : 0;

            for (int animIdx = 0; animIdx < maxAnimCount; animIdx++)
            {
                Wan? sourceWan = null;
                Wan.AnimationGroup? group = null;
                foreach (var w in sources)
                {
                    if (animIdx < w.AnimationGroups.Count &&
                        w.AnimationGroups[animIdx].Sequences.Count > 0 &&
                        w.AnimationGroups[animIdx].Sequences[0].Count > 0)
                    {
                        sourceWan = w;
                        group = w.AnimationGroups[animIdx];
                        break;
                    }
                }

                if (sourceWan == null || group == null)
                {
                    continue;
                }

                string animName = sprConf != null && sprConf.TryGetValue(animIdx.ToString(), out var names) && names.Count > 0
                    ? names[0]
                    : GetDefaultAnimationName(animIdx);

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
                            var (bmp, _, _) = WanRenderer.RenderMetaFrame(sourceWan, seq[f].FrameIndex, 1);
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
                    writeEntry($"{animName}-Anim.png", pngData.ToArray());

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

            var serializer = new XmlSerializer(typeof(SpriteBotAnimDataXml));
            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add(string.Empty, string.Empty);
            using var sw = new StringWriter();
            using (var xw = XmlWriter.Create(sw, new XmlWriterSettings { Indent = true }))
            {
                serializer.Serialize(xw, animDataXml, namespaces);
            }
            writeEntry("AnimData.xml", System.Text.Encoding.UTF8.GetBytes(sw.ToString()));
        }

        public static (Wan Wan, sbyte? ShadowSize) ImportZip(byte[] zipBytes)
        {
            using var ms = new MemoryStream(zipBytes);
            using var zip = new ZipArchive(ms, ZipArchiveMode.Read);

            return ImportCore(fileName =>
            {
                var entry = zip.Entries.FirstOrDefault(e =>
                    string.Equals(Path.GetFileName(e.FullName), fileName, StringComparison.OrdinalIgnoreCase));
                if (entry == null) return null;
                using var s = entry.Open();
                using var buf = new MemoryStream();
                s.CopyTo(buf);
                return buf.ToArray();
            });
        }

        public static (Wan Wan, sbyte? ShadowSize) ImportFromDirectory(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
            {
                throw new DirectoryNotFoundException($"Directory not found: {directoryPath}");
            }

            return ImportCore(fileName =>
            {
                string fullPath = Path.Combine(directoryPath, fileName);
                return File.Exists(fullPath) ? File.ReadAllBytes(fullPath) : null;
            });
        }

        private static (Wan Wan, sbyte? ShadowSize) ImportCore(Func<string, byte[]?> readEntry)
        {
            byte[] animDataBytes = readEntry("AnimData.xml")
                ?? throw new InvalidDataException("AnimData.xml was not found.");

            SpriteBotAnimDataXml animData;
            using (var s = new MemoryStream(animDataBytes))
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

            var imageDedupe = new Dictionary<string, int>(StringComparer.Ordinal);
            var animGroupsByName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var animNode in animData.Anims)
            {
                if (animNode.Index >= 0 && !string.IsNullOrEmpty(animNode.Name))
                {
                    animGroupsByName[animNode.Name] = animNode.Index;
                }
            }

            foreach (var animNode in animData.Anims)
            {
                string name = animNode.Name;
                int animIdx = animNode.Index;
                if (animIdx < 0)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(animNode.CopyOf))
                {
                    continue;
                }

                int frameW = animNode.FrameWidth;
                int frameH = animNode.FrameHeight;
                if (frameW <= 0 || frameH <= 0)
                {
                    continue;
                }

                var durations = animNode.Durations;

                byte[]? pngBytes = readEntry($"{name}-Anim.png");
                if (pngBytes == null) continue;

                using var sheet = SKBitmap.Decode(pngBytes);
                if (sheet == null) continue;

                int cols = Math.Max(1, sheet.Width / frameW);
                int rows = Math.Max(1, sheet.Height / frameH);
                var group = wan.AnimationGroups[animIdx];

                for (int r = 0; r < rows; r++)
                {
                    var seq = new List<Wan.SequenceFrame>(cols);
                    for (int c = 0; c < cols; c++)
                    {
                        int metaFrameIndex = AddFrameFromSheet(wan, sheet, c * frameW, r * frameH, frameW, frameH, palette, colorMap, imageDedupe);
                        byte dur = c < durations.Count ? Math.Max((byte)1, durations[c]) : (byte)1;
                        seq.Add(new Wan.SequenceFrame
                        {
                            FrameDuration = dur,
                            FrameIndex = (ushort)metaFrameIndex
                        });
                    }
                    group.Sequences.Add(seq);
                }
            }

            foreach (var animNode in animData.Anims)
            {
                if (animNode.Index < 0 || string.IsNullOrWhiteSpace(animNode.CopyOf))
                {
                    continue;
                }

                if (animGroupsByName.TryGetValue(animNode.CopyOf, out int sourceIdx) &&
                    sourceIdx >= 0 && sourceIdx < wan.AnimationGroups.Count)
                {
                    var srcGroup = wan.AnimationGroups[sourceIdx];
                    var dstGroup = wan.AnimationGroups[animNode.Index];
                    foreach (var seq in srcGroup.Sequences)
                    {
                        dstGroup.Sequences.Add(seq.Select(f => new Wan.SequenceFrame
                        {
                            FrameDuration = f.FrameDuration,
                            Flag = f.Flag,
                            FrameIndex = f.FrameIndex,
                            SpriteOffsetX = f.SpriteOffsetX,
                            SpriteOffsetY = f.SpriteOffsetY,
                            ShadowOffsetX = f.ShadowOffsetX,
                            ShadowOffsetY = f.ShadowOffsetY
                        }).ToList());
                    }
                }
            }

            while (wan.Palette.Count < palette.Count)
            {
                var c = palette[wan.Palette.Count];
                wan.Palette.Add(new Wan.PaletteColor { R = c.Red, G = c.Green, B = c.Blue, X = 0 });
            }

            return (wan, shadowSize);
        }

        private static readonly (int Res, int WidthTiles, int HeightTiles)[] OamPieceSizes =
        [
            (3, 8, 8),
            (11, 4, 8),
            (7, 8, 4),
            (2, 4, 4),
            (10, 2, 4),
            (6, 4, 2),
            (1, 2, 2),
            (9, 1, 4),
            (5, 4, 1),
            (8, 1, 2),
            (4, 2, 1),
            (0, 1, 1)
        ];

        private static int AddFrameFromSheet(
            Wan wan,
            SKBitmap sheet,
            int srcX,
            int srcY,
            int frameW,
            int frameH,
            List<SKColor> palette,
            Dictionary<uint, byte> colorMap,
            Dictionary<string, int> imageDedupe)
        {
            int tw = Math.Max(1, (frameW + 7) / 8);
            int th = Math.Max(1, (frameH + 7) / 8);

            var nonEmptyTile = new bool[tw, th];
            for (int ty = 0; ty < th; ty++)
            {
                for (int tx = 0; tx < tw; tx++)
                {
                    bool hasPixels = false;
                    for (int py = 0; py < 8 && !hasPixels; py++)
                    {
                        for (int px = 0; px < 8; px++)
                        {
                            if (QuantizePixel(sheet, srcX + tx * 8 + px, srcY + ty * 8 + py, palette, colorMap) != 0)
                            {
                                hasPixels = true;
                                break;
                            }
                        }
                    }
                    nonEmptyTile[tx, ty] = hasPixels;
                }
            }

            var covered = new bool[tw, th];
            var pieces = new List<Wan.MetaFramePiece>();

            for (int ty = 0; ty < th; ty++)
            {
                for (int tx = 0; tx < tw; tx++)
                {
                    if (!nonEmptyTile[tx, ty] || covered[tx, ty])
                    {
                        continue;
                    }

                    int chosenRes = 0;
                    int chosenW = 1;
                    int chosenH = 1;

                    foreach (var (res, pw, ph) in OamPieceSizes)
                    {
                        if (tx + pw > tw || ty + ph > th)
                        {
                            continue;
                        }

                        bool allFreeAndUseful = true;
                        for (int dy = 0; dy < ph && allFreeAndUseful; dy++)
                        {
                            for (int dx = 0; dx < pw; dx++)
                            {
                                if (covered[tx + dx, ty + dy])
                                {
                                    allFreeAndUseful = false;
                                    break;
                                }
                            }
                        }

                        if (!allFreeAndUseful)
                        {
                            continue;
                        }

                        // Only pick a larger block if at least half of its tiles are non-empty
                        int nonEmptyCount = 0;
                        for (int dy = 0; dy < ph; dy++)
                        {
                            for (int dx = 0; dx < pw; dx++)
                            {
                                if (nonEmptyTile[tx + dx, ty + dy])
                                {
                                    nonEmptyCount++;
                                }
                            }
                        }

                        if (nonEmptyCount * 2 >= pw * ph)
                        {
                            chosenRes = res;
                            chosenW = pw;
                            chosenH = ph;
                            break;
                        }
                    }

                    byte[] pieceBytes = new byte[chosenW * chosenH * 32];
                    int offset = 0;
                    for (int dy = 0; dy < chosenH; dy++)
                    {
                        for (int dx = 0; dx < chosenW; dx++)
                        {
                            covered[tx + dx, ty + dy] = true;
                            for (int py = 0; py < 8; py++)
                            {
                                for (int px = 0; px < 8; px += 2)
                                {
                                    byte low = QuantizePixel(sheet, srcX + (tx + dx) * 8 + px, srcY + (ty + dy) * 8 + py, palette, colorMap);
                                    byte high = QuantizePixel(sheet, srcX + (tx + dx) * 8 + px + 1, srcY + (ty + dy) * 8 + py, palette, colorMap);
                                    pieceBytes[offset++] = (byte)(low | (high << 4));
                                }
                            }
                        }
                    }

                    string key = Convert.ToBase64String(pieceBytes);
                    if (!imageDedupe.TryGetValue(key, out int imgIdx))
                    {
                        imgIdx = wan.Images.Count;
                        imageDedupe[key] = imgIdx;
                        wan.Images.Add(new Wan.WanImage
                        {
                            Strips = [new Wan.ImageStrip { Pixels = pieceBytes, Amount = (ushort)pieceBytes.Length }]
                        });
                    }

                    int xOff = tx * 8 - (frameW / 2);
                    int yOff = ty * 8 - (frameH / 2);
                    ushort attr0 = (ushort)(((yOff + 512) & 0x03FF) | ((chosenRes & 0x0C) << 12));
                    ushort attr1 = (ushort)(((xOff + 256) & 0x01FF) | ((chosenRes & 0x03) << 14));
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
