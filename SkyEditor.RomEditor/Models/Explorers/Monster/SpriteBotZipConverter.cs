using SkiaSharp;
using SkyEditor.RomEditor.Models.Explorers.Monster.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Xml;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Monster
{
    public static class SpriteBotZipConverter
    {
        public const int MaxAnims = 44;

        public static readonly int[] MonsterAnimPresence = [0, 5, 6, 7, 11];
        public static readonly int[] GroundAnimPresence = Enumerable.Range(0, MaxAnims).ToArray();
        public static readonly int[] AttackAnimPresence = [1, 2, 3, 4, 8, 9, 10, 11, 12];

        private static readonly int[] AnimExportOrder = BuildAnimExportOrder();

        private static int[] BuildAnimExportOrder()
        {
            var order = new List<int>(MaxAnims) { 0, 5, 6, 7, 8, 9, 10, 11, 12, 1, 2, 3, 4 };
            for (int i = 13; i < MaxAnims; i++)
            {
                order.Add(i);
            }
            return order.ToArray();
        }

        private readonly record struct Bounds(int X1, int Y1, int X2, int Y2)
        {
            public int Width => X2 - X1;
            public int Height => Y2 - Y1;

            public Bounds Union(Bounds other) => new(
                Math.Min(X1, other.X1),
                Math.Min(Y1, other.Y1),
                Math.Max(X2, other.X2),
                Math.Max(Y2, other.Y2));

            public Bounds Shift(int dx, int dy) => new(X1 + dx, Y1 + dy, X2 + dx, Y2 + dy);
        }

        private sealed class DefaultSpriteAnimsEntry
        {
            public int Index { get; set; }
            public string Name { get; set; } = string.Empty;
            public List<string?> Animations { get; set; } = [];
        }

        private static readonly Lazy<IReadOnlyList<DefaultSpriteAnimsEntry?>> DefaultSpriteAnims = new(LoadDefaultSpriteAnims);

        private static readonly JsonSerializerOptions DefaultSpriteAnimsJsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static IReadOnlyList<DefaultSpriteAnimsEntry?> LoadDefaultSpriteAnims()
        {
            var assembly = Assembly.GetExecutingAssembly();
            const string resourceName = "SkyEditor.RomEditor.Models.Explorers.Monster.DefaultSpriteAnims.json";
            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
            {
                return [];
            }

            return JsonSerializer.Deserialize<List<DefaultSpriteAnimsEntry?>>(stream, DefaultSpriteAnimsJsonOptions) ?? [];
        }

        public static string GetDefaultAnimationName(int spriteIndex, int animIndex)
        {
            var entries = DefaultSpriteAnims.Value;
            if (spriteIndex >= 0 && spriteIndex < entries.Count)
            {
                var sprite = entries[spriteIndex];
                if (sprite != null && animIndex >= 0 && animIndex < sprite.Animations.Count)
                {
                    string? raw = sprite.Animations[animIndex];
                    if (!string.IsNullOrWhiteSpace(raw))
                    {
                        int slashIdx = raw.IndexOf('/');
                        return slashIdx > 0 ? raw[..slashIdx] : raw;
                    }
                }
            }

            return GetDefaultAnimationName(animIndex);
        }

        public static string GetDefaultAnimationName(int index) => index switch
        {
            0 => "Walk",
            1 => "Attack",
            2 => "Strike",
            3 => "Shoot",
            4 => "SpAttack",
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

        /// <summary>
        /// Merges monster.bin, m_ground.bin, and m_attack.bin WANs preserving animation group indices (Spec Section 1.2).
        /// </summary>
        public static Wan MergeWan(Wan? dungeon, Wan? ground, Wan? attack)
        {
            var sources = new[] { dungeon, ground, attack }.Where(w => w != null).Cast<Wan>().ToArray();
            var merged = new Wan();
            if (sources.Length == 0)
            {
                return merged;
            }

            var first = sources[0];
            merged.ImgType = first.ImgType;
            merged.Is256ColorSprite = first.Is256ColorSprite;
            merged.NbColorsPerRow = first.NbColorsPerRow;
            merged.Palette = first.Palette
                .Select(c => new Wan.PaletteColor { R = c.R, G = c.G, B = c.B, X = c.X })
                .ToList();

            var imgDedupe = new Dictionary<string, int>(StringComparer.Ordinal);
            var frameDedupe = new Dictionary<string, int>(StringComparer.Ordinal);
            int maxGroups = sources.Max(w => w.AnimationGroups.Count);
            for (int i = 0; i < maxGroups; i++)
            {
                merged.AnimationGroups.Add(new Wan.AnimationGroup());
            }

            foreach (var w in sources)
            {
                var imgMap = new int[w.Images.Count];
                for (int i = 0; i < w.Images.Count; i++)
                {
                    string imgKey = BuildImageKey(w.Images[i]);
                    if (!imgDedupe.TryGetValue(imgKey, out int newIdx))
                    {
                        newIdx = merged.Images.Count;
                        imgDedupe[imgKey] = newIdx;
                        merged.Images.Add(CloneImage(w.Images[i]));
                    }
                    imgMap[i] = newIdx;
                }

                var frameMap = new int[w.MetaFrames.Count];
                for (int f = 0; f < w.MetaFrames.Count; f++)
                {
                    var remappedPieces = w.MetaFrames[f].Select(p => new Wan.MetaFramePiece
                    {
                        ImgIndex = p.ImgIndex >= 0 && p.ImgIndex < imgMap.Length ? (short)imgMap[p.ImgIndex] : p.ImgIndex,
                        Unk0 = p.Unk0,
                        Attr0 = p.Attr0,
                        Attr1 = p.Attr1,
                        Attr2 = p.Attr2
                    }).ToList();

                    string frameKey = BuildFrameKey(remappedPieces);
                    if (!frameDedupe.TryGetValue(frameKey, out int newFrameIdx))
                    {
                        newFrameIdx = merged.MetaFrames.Count;
                        frameDedupe[frameKey] = newFrameIdx;
                        merged.MetaFrames.Add(remappedPieces);
                        merged.ParticleOffsets.Add(f < w.ParticleOffsets.Count
                            ? CloneOffset(w.ParticleOffsets[f])
                            : new Wan.ParticleOffset());
                    }
                    frameMap[f] = newFrameIdx;
                }

                for (int g = 0; g < w.AnimationGroups.Count; g++)
                {
                    var srcGroup = w.AnimationGroups[g];
                    if (srcGroup.Sequences.Count == 0 || srcGroup.Sequences.All(s => s.Count == 0))
                    {
                        continue;
                    }

                    var dstGroup = new Wan.AnimationGroup { Unk16 = srcGroup.Unk16 };
                    foreach (var seq in srcGroup.Sequences)
                    {
                        dstGroup.Sequences.Add(seq.Select(sf => new Wan.SequenceFrame
                        {
                            FrameDuration = sf.FrameDuration,
                            Flag = sf.Flag,
                            FrameIndex = sf.FrameIndex < frameMap.Length ? (ushort)frameMap[sf.FrameIndex] : sf.FrameIndex,
                            SpriteOffsetX = sf.SpriteOffsetX,
                            SpriteOffsetY = sf.SpriteOffsetY,
                            ShadowOffsetX = sf.ShadowOffsetX,
                            ShadowOffsetY = sf.ShadowOffsetY
                        }).ToList());
                    }
                    merged.AnimationGroups[g] = dstGroup;
                }
            }

            return merged;
        }

        /// <summary>
        /// Splits a merged WAN into a subset of animation indices, stripping unreferenced frames/images (Spec Section 1.2).
        /// </summary>
        public static Wan SplitWan(Wan merged, IReadOnlyList<int> animPresence)
        {
            var split = new Wan
            {
                ImgType = merged.ImgType,
                Unk12 = merged.Unk12,
                Unk13 = merged.Unk13,
                Is256ColorSprite = merged.Is256ColorSprite,
                Unk11 = merged.Unk11,
                PaletteUnk3 = merged.PaletteUnk3,
                NbColorsPerRow = merged.NbColorsPerRow,
                PaletteUnk4 = merged.PaletteUnk4,
                PaletteUnk5 = merged.PaletteUnk5,
                AnimUnk6 = merged.AnimUnk6,
                AnimUnk7 = merged.AnimUnk7,
                AnimUnk8 = merged.AnimUnk8,
                AnimUnk9 = merged.AnimUnk9,
                AnimUnk10 = merged.AnimUnk10,
                Palette = merged.Palette.Select(c => new Wan.PaletteColor { R = c.R, G = c.G, B = c.B, X = c.X }).ToList()
            };

            var allowed = new HashSet<int>(animPresence);
            int maxSlot = animPresence.Count > 0 ? animPresence.Max() : -1;
            int groupCount = Math.Min(merged.AnimationGroups.Count, maxSlot + 1);

            var frameMap = new Dictionary<int, ushort>();
            var imgMap = new Dictionary<int, short>();

            for (int g = 0; g < groupCount; g++)
            {
                var srcGroup = merged.AnimationGroups[g];
                if (!allowed.Contains(g) || srcGroup.Sequences.Count == 0)
                {
                    split.AnimationGroups.Add(new Wan.AnimationGroup { Unk16 = srcGroup.Unk16 });
                    continue;
                }

                var dstGroup = new Wan.AnimationGroup { Unk16 = srcGroup.Unk16 };
                foreach (var srcSeq in srcGroup.Sequences)
                {
                    var dstSeq = new List<Wan.SequenceFrame>(srcSeq.Count);
                    foreach (var sf in srcSeq)
                    {
                        if (!frameMap.TryGetValue(sf.FrameIndex, out ushort newFrameIdx))
                        {
                            newFrameIdx = (ushort)split.MetaFrames.Count;
                            frameMap[sf.FrameIndex] = newFrameIdx;

                            var srcPieces = sf.FrameIndex < merged.MetaFrames.Count
                                ? merged.MetaFrames[sf.FrameIndex]
                                : [];
                            var dstPieces = new List<Wan.MetaFramePiece>(srcPieces.Count);
                            foreach (var p in srcPieces)
                            {
                                short newImgIdx = p.ImgIndex;
                                if (p.ImgIndex >= 0 && p.ImgIndex < merged.Images.Count)
                                {
                                    if (!imgMap.TryGetValue(p.ImgIndex, out newImgIdx))
                                    {
                                        newImgIdx = (short)split.Images.Count;
                                        imgMap[p.ImgIndex] = newImgIdx;
                                        split.Images.Add(CloneImage(merged.Images[p.ImgIndex]));
                                    }
                                }
                                dstPieces.Add(new Wan.MetaFramePiece
                                {
                                    ImgIndex = newImgIdx,
                                    Unk0 = p.Unk0,
                                    Attr0 = p.Attr0,
                                    Attr1 = p.Attr1,
                                    Attr2 = p.Attr2
                                });
                            }

                            split.MetaFrames.Add(dstPieces);
                            split.ParticleOffsets.Add(sf.FrameIndex < merged.ParticleOffsets.Count
                                ? CloneOffset(merged.ParticleOffsets[sf.FrameIndex])
                                : new Wan.ParticleOffset());
                        }

                        dstSeq.Add(new Wan.SequenceFrame
                        {
                            FrameDuration = sf.FrameDuration,
                            Flag = sf.Flag,
                            FrameIndex = newFrameIdx,
                            SpriteOffsetX = sf.SpriteOffsetX,
                            SpriteOffsetY = sf.SpriteOffsetY,
                            ShadowOffsetX = sf.ShadowOffsetX,
                            ShadowOffsetY = sf.ShadowOffsetY
                        });
                    }
                    dstGroup.Sequences.Add(dstSeq);
                }
                split.AnimationGroups.Add(dstGroup);
            }

            return split;
        }

        public static byte[] ExportZip(
            Wan? dungeon,
            Wan? ground,
            Wan? attack,
            sbyte shadowSize,
            IReadOnlyDictionary<string, List<string>>? sprConf,
            int spriteIndex = -1)
        {
            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                ExportCore(dungeon, ground, attack, shadowSize, sprConf, spriteIndex, (name, data) => AddZipEntry(zip, name, data));
            }
            return ms.ToArray();
        }

        public static void ExportToDirectory(
            string directoryPath,
            Wan? dungeon,
            Wan? ground,
            Wan? attack,
            sbyte shadowSize,
            IReadOnlyDictionary<string, List<string>>? sprConf,
            int spriteIndex = -1)
        {
            Directory.CreateDirectory(directoryPath);
            ExportCore(dungeon, ground, attack, shadowSize, sprConf, spriteIndex,
                (name, data) => File.WriteAllBytes(Path.Combine(directoryPath, name), data));
        }

        private static void ExportCore(
            Wan? dungeon,
            Wan? ground,
            Wan? attack,
            sbyte shadowSize,
            IReadOnlyDictionary<string, List<string>>? sprConf,
            int spriteIndex,
            Action<string, byte[]> writeEntry)
        {
            var merged = MergeWan(dungeon, ground, attack);
            var animDataXml = new SpriteBotAnimDataXml { ShadowSize = shadowSize };

            var renderedCache = new Dictionary<int, (SKBitmap? Bitmap, Bounds TightBounds, int MinX, int MinY)>();
            try
            {
                var exportedGroups = new List<(string Name, Wan.AnimationGroup Group)>();

                foreach (int animIdx in AnimExportOrder)
                {
                    if (animIdx >= merged.AnimationGroups.Count)
                    {
                        continue;
                    }

                    var group = merged.AnimationGroups[animIdx];
                    if (group.Sequences.Count == 0 || group.Sequences[0].Count == 0)
                    {
                        continue;
                    }

                    List<string>? confNames = null;
                    sprConf?.TryGetValue(animIdx.ToString(), out confNames);
                    string primaryName = confNames != null && confNames.Count > 0
                        ? SanitizeAnimName(confNames[0], animIdx)
                        : GetDefaultAnimationName(spriteIndex, animIdx);

                    var duplicate = exportedGroups.FirstOrDefault(eg => AreAnimGroupsEqual(eg.Group, group));
                    if (duplicate.Group != null)
                    {
                        animDataXml.Anims.Add(new SpriteBotAnimXml
                        {
                            Name = primaryName,
                            Index = animIdx,
                            CopyOf = duplicate.Name
                        });
                    }
                    else
                    {
                        ExportAnimationTriplet(merged, group, animIdx, primaryName, renderedCache, writeEntry, animDataXml);
                        exportedGroups.Add((primaryName, group));
                    }

                    if (confNames != null && confNames.Count > 1)
                    {
                        for (int a = 1; a < confNames.Count; a++)
                        {
                            string alias = SanitizeAnimName(confNames[a], animIdx);
                            if (!string.Equals(alias, primaryName, StringComparison.OrdinalIgnoreCase))
                            {
                                animDataXml.Anims.Add(new SpriteBotAnimXml
                                {
                                    Name = alias,
                                    CopyOf = primaryName
                                });
                            }
                        }
                    }
                }
            }
            finally
            {
                foreach (var entry in renderedCache.Values)
                {
                    entry.Bitmap?.Dispose();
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

        private static void ExportAnimationTriplet(
            Wan merged,
            Wan.AnimationGroup group,
            int animIdx,
            string animName,
            Dictionary<int, (SKBitmap? Bitmap, Bounds TightBounds, int MinX, int MinY)> renderedCache,
            Action<string, byte[]> writeEntry,
            SpriteBotAnimDataXml animDataXml)
        {
            int dirCount = group.Sequences.Count;
            int frameCount = group.Sequences.Max(s => s.Count);
            if (frameCount == 0)
            {
                return;
            }

            Bounds? maxBounds = null;
            var shadowTight = new Bounds(-11, -4, 11, 4);

            foreach (var seq in group.Sequences)
            {
                foreach (var sf in seq)
                {
                    if (!renderedCache.TryGetValue(sf.FrameIndex, out var cached))
                    {
                        var (bmp, originX, originY) = WanRenderer.RenderMetaFrame(merged, sf.FrameIndex, 1);
                        int minX = -originX;
                        int minY = -originY;
                        var tight = bmp != null
                            ? GetTightBounds(bmp).Shift(minX, minY)
                            : new Bounds(0, 0, 1, 1);
                        cached = (bmp, tight, minX, minY);
                        renderedCache[sf.FrameIndex] = cached;
                    }

                    var frameShifted = cached.TightBounds.Shift(sf.SpriteOffsetX, sf.SpriteOffsetY);
                    var shadowShifted = shadowTight.Shift(sf.ShadowOffsetX, sf.ShadowOffsetY);
                    var combined = frameShifted.Union(shadowShifted);

                    if (sf.FrameIndex < merged.ParticleOffsets.Count)
                    {
                        var po = merged.ParticleOffsets[sf.FrameIndex];
                        combined = combined
                            .Union(new Bounds(po.HeadX, po.HeadY, po.HeadX + 1, po.HeadY + 1))
                            .Union(new Bounds(po.LeftHandX, po.LeftHandY, po.LeftHandX + 1, po.LeftHandY + 1))
                            .Union(new Bounds(po.RightHandX, po.RightHandY, po.RightHandX + 1, po.RightHandY + 1))
                            .Union(new Bounds(po.CenterX, po.CenterY, po.CenterX + 1, po.CenterY + 1));
                    }

                    maxBounds = maxBounds.HasValue ? maxBounds.Value.Union(combined) : combined;
                }
            }

            var bounds = RoundUpBox(CenterBounds(maxBounds ?? new Bounds(-4, -8, 4, 0), 0, -4));
            int cellW = Math.Max(8, bounds.Width);
            int cellH = Math.Max(8, bounds.Height);

            using var animSheet = new SKBitmap(cellW * frameCount, cellH * dirCount, SKColorType.Bgra8888, SKAlphaType.Unpremul);
            using var offsetsSheet = new SKBitmap(cellW * frameCount, cellH * dirCount, SKColorType.Bgra8888, SKAlphaType.Unpremul);
            using var shadowSheet = new SKBitmap(cellW * frameCount, cellH * dirCount, SKColorType.Bgra8888, SKAlphaType.Unpremul);

            using var animCanvas = new SKCanvas(animSheet);
            using var offsetsCanvas = new SKCanvas(offsetsSheet);
            using var shadowCanvas = new SKCanvas(shadowSheet);
            animCanvas.Clear(SKColors.Transparent);
            offsetsCanvas.Clear(SKColors.Transparent);
            shadowCanvas.Clear(SKColors.Transparent);

            for (int d = 0; d < dirCount; d++)
            {
                var seq = group.Sequences[d];
                for (int f = 0; f < seq.Count; f++)
                {
                    var sf = seq[f];
                    int tileX = f * cellW;
                    int tileY = d * cellH;

                    if (renderedCache.TryGetValue(sf.FrameIndex, out var cached) && cached.Bitmap != null)
                    {
                        int pasteX = tileX - bounds.X1 + cached.MinX + sf.SpriteOffsetX;
                        int pasteY = tileY - bounds.Y1 + cached.MinY + sf.SpriteOffsetY;
                        animCanvas.Save();
                        animCanvas.ClipRect(SKRect.Create(tileX, tileY, cellW, cellH));
                        using var img = SKImage.FromBitmap(cached.Bitmap);
                        animCanvas.DrawImage(img, pasteX, pasteY, SKSamplingOptions.Default);
                        animCanvas.Restore();
                    }

                    int sdwX = tileX - bounds.X1 + sf.ShadowOffsetX;
                    int sdwY = tileY - bounds.Y1 + sf.ShadowOffsetY;
                    DrawShadowMarker(shadowSheet, sdwX, sdwY, tileX, tileY, cellW, cellH);

                    if (sf.FrameIndex < merged.ParticleOffsets.Count)
                    {
                        var po = merged.ParticleOffsets[sf.FrameIndex];
                        SetOffsetPixelMax(offsetsSheet, tileX - bounds.X1 + po.CenterX, tileY - bounds.Y1 + po.CenterY, 0, 255, 0, tileX, tileY, cellW, cellH);
                        SetOffsetPixelMax(offsetsSheet, tileX - bounds.X1 + po.LeftHandX, tileY - bounds.Y1 + po.LeftHandY, 255, 0, 0, tileX, tileY, cellW, cellH);
                        SetOffsetPixelMax(offsetsSheet, tileX - bounds.X1 + po.RightHandX, tileY - bounds.Y1 + po.RightHandY, 0, 0, 255, tileX, tileY, cellW, cellH);
                        SetOffsetPixelMax(offsetsSheet, tileX - bounds.X1 + po.HeadX, tileY - bounds.Y1 + po.HeadY, 0, 0, 0, tileX, tileY, cellW, cellH);
                    }
                }
            }

            writeEntry($"{animName}-Anim.png", EncodePng(animSheet));
            writeEntry($"{animName}-Offsets.png", EncodePng(offsetsSheet));
            writeEntry($"{animName}-Shadow.png", EncodePng(shadowSheet));

            var firstSeq = group.Sequences[0];
            int rushFrame = firstSeq.FindIndex(sf => (sf.Flag & 0x01) != 0);
            int hitFrame = firstSeq.FindIndex(sf => (sf.Flag & 0x02) != 0);
            int returnFrame = firstSeq.FindLastIndex(sf => (sf.Flag & 0x01) != 0);
            if (returnFrame == rushFrame)
            {
                returnFrame = -1;
            }

            animDataXml.Anims.Add(new SpriteBotAnimXml
            {
                Name = animName,
                Index = animIdx,
                FrameWidth = cellW,
                FrameHeight = cellH,
                RushFrame = rushFrame,
                HitFrame = hitFrame,
                ReturnFrame = returnFrame,
                Durations = firstSeq.Select(sf => (byte)Math.Max(1, (int)sf.FrameDuration)).ToList()
            });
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

        public static IReadOnlyDictionary<int, List<string>> ReadAnimNamesFromZip(byte[] zipBytes, int spriteIndex = -1)
        {
            using var ms = new MemoryStream(zipBytes);
            using var zip = new ZipArchive(ms, ZipArchiveMode.Read);
            var entry = zip.Entries.FirstOrDefault(e =>
                string.Equals(Path.GetFileName(e.FullName), "AnimData.xml", StringComparison.OrdinalIgnoreCase));
            if (entry == null) return new Dictionary<int, List<string>>();
            using var s = entry.Open();
            return DeserializeAnimNames(s, spriteIndex);
        }

        public static IReadOnlyDictionary<int, List<string>> ReadAnimNamesFromDirectory(string directoryPath, int spriteIndex = -1)
        {
            string xmlPath = Path.Combine(directoryPath, "AnimData.xml");
            if (!File.Exists(xmlPath)) return new Dictionary<int, List<string>>();
            using var s = File.OpenRead(xmlPath);
            return DeserializeAnimNames(s, spriteIndex);
        }

        private static IReadOnlyDictionary<int, List<string>> DeserializeAnimNames(Stream xmlStream, int spriteIndex = -1)
        {
            var serializer = new XmlSerializer(typeof(SpriteBotAnimDataXml));
            if (serializer.Deserialize(xmlStream) is not SpriteBotAnimDataXml animData)
            {
                return new Dictionary<int, List<string>>();
            }

            var map = new Dictionary<int, List<string>>();
            var nameToIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var anim in animData.Anims)
            {
                if (string.IsNullOrWhiteSpace(anim.Name))
                {
                    continue;
                }

                int idx = anim.Index >= 0
                    ? anim.Index
                    : (string.IsNullOrWhiteSpace(anim.CopyOf) ? ResolveAnimationIndexByName(anim.Name, spriteIndex) : -1);

                if (idx >= 0)
                {
                    nameToIndex[anim.Name] = idx;
                    if (!map.TryGetValue(idx, out var list))
                    {
                        list = [];
                        map[idx] = list;
                    }
                    if (!list.Contains(anim.Name, StringComparer.OrdinalIgnoreCase))
                    {
                        list.Add(anim.Name);
                    }
                }
            }

            foreach (var anim in animData.Anims)
            {
                if (anim.Index < 0 && !string.IsNullOrWhiteSpace(anim.CopyOf) && !string.IsNullOrWhiteSpace(anim.Name) &&
                    nameToIndex.TryGetValue(anim.CopyOf, out int idx) && map.TryGetValue(idx, out var list))
                {
                    if (!list.Contains(anim.Name, StringComparer.OrdinalIgnoreCase))
                    {
                        list.Add(anim.Name);
                    }
                }
            }

            return map;
        }

        private static int ResolveAnimationIndexByName(string animName, int spriteIndex)
        {
            var entries = DefaultSpriteAnims.Value;
            if (spriteIndex >= 0 && spriteIndex < entries.Count && entries[spriteIndex] is { } sprite)
            {
                for (int i = 0; i < sprite.Animations.Count; i++)
                {
                    string? raw = sprite.Animations[i];
                    if (string.IsNullOrWhiteSpace(raw)) continue;
                    foreach (string part in raw.Split('/'))
                    {
                        if (string.Equals(part.Trim(), animName, StringComparison.OrdinalIgnoreCase))
                        {
                            return i;
                        }
                    }
                }
            }

            for (int i = 0; i < MaxAnims; i++)
            {
                if (string.Equals(GetDefaultAnimationName(i), animName, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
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
            var frameDedupe = new Dictionary<string, (int MetaFrameIdx, int BaseX, int BaseY, List<Wan.MetaFramePiece> Pieces)>(StringComparer.Ordinal);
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
                if (animIdx < 0 || !string.IsNullOrWhiteSpace(animNode.CopyOf))
                {
                    continue;
                }

                int frameW = animNode.FrameWidth;
                int frameH = animNode.FrameHeight;
                if (frameW <= 0 || frameH <= 0)
                {
                    continue;
                }

                byte[]? pngBytes = readEntry($"{name}-Anim.png");
                if (pngBytes == null) continue;

                using var sheet = SKBitmap.Decode(pngBytes);
                if (sheet == null) continue;

                byte[]? shadowBytes = readEntry($"{name}-Shadow.png");
                using var shadowSheet = shadowBytes != null ? SKBitmap.Decode(shadowBytes) : null;

                byte[]? offsetsBytes = readEntry($"{name}-Offsets.png");
                using var offsetsSheet = offsetsBytes != null ? SKBitmap.Decode(offsetsBytes) : null;

                int cols = Math.Max(1, sheet.Width / frameW);
                int rows = Math.Max(1, sheet.Height / frameH);
                int relCenterX = frameW / 2;
                int relCenterY = frameH / 2 + 4;

                var durations = animNode.Durations;
                var group = wan.AnimationGroups[animIdx];

                for (int r = 0; r < rows; r++)
                {
                    var seq = new List<Wan.SequenceFrame>(cols);
                    for (int c = 0; c < cols; c++)
                    {
                        int cellX = c * frameW;
                        int cellY = r * frameH;

                        var (shadowX, shadowY, hasShadow) = FindShadowMarker(shadowSheet, cellX, cellY, frameW, frameH, relCenterX, relCenterY);
                        var (particleOffset, hasCenterOffset) = FindOffsets(offsetsSheet, cellX, cellY, frameW, frameH, relCenterX, relCenterY);
                        bool hasSpritePixels = HasNonTransparentPixels(sheet, cellX, cellY, frameW, frameH);

                        if (!hasSpritePixels && !hasShadow && !hasCenterOffset)
                        {
                            continue;
                        }

                        var (metaFrameIndex, sprOffX, sprOffY) = AddFrameFromSheet(
                            wan, sheet, cellX, cellY, frameW, frameH, relCenterX, relCenterY,
                            particleOffset, palette, colorMap, imageDedupe, frameDedupe);

                        byte dur = c < durations.Count ? Math.Max((byte)1, durations[c]) : (byte)1;
                        byte flag = 0;
                        if (c == animNode.RushFrame || c == animNode.ReturnFrame) flag |= 0x01;
                        if (c == animNode.HitFrame) flag |= 0x02;

                        seq.Add(new Wan.SequenceFrame
                        {
                            FrameDuration = dur,
                            Flag = flag,
                            FrameIndex = (ushort)metaFrameIndex,
                            SpriteOffsetX = (short)sprOffX,
                            SpriteOffsetY = (short)sprOffY,
                            ShadowOffsetX = (short)(shadowX - relCenterX),
                            ShadowOffsetY = (short)(shadowY - relCenterY)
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

        private static (int MetaFrameIdx, int SpriteOffX, int SpriteOffY) AddFrameFromSheet(
            Wan wan,
            SKBitmap sheet,
            int srcX,
            int srcY,
            int frameW,
            int frameH,
            int relCenterX,
            int relCenterY,
            Wan.ParticleOffset particleOffset,
            List<SKColor> palette,
            Dictionary<uint, byte> colorMap,
            Dictionary<string, int> imageDedupe,
            Dictionary<string, (int MetaFrameIdx, int BaseX, int BaseY, List<Wan.MetaFramePiece> Pieces)> frameDedupe)
        {
            // Find tight non-transparent bounding box within the cell
            int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
            for (int py = 0; py < frameH && srcY + py < sheet.Height; py++)
            {
                for (int px = 0; px < frameW && srcX + px < sheet.Width; px++)
                {
                    if (sheet.GetPixel(srcX + px, srcY + py).Alpha >= 128)
                    {
                        if (px < minX) minX = px;
                        if (py < minY) minY = py;
                        if (px + 1 > maxX) maxX = px + 1;
                        if (py + 1 > maxY) maxY = py + 1;
                    }
                }
            }

            if (minX == int.MaxValue)
            {
                int emptyIdx = wan.MetaFrames.Count;
                wan.MetaFrames.Add([new Wan.MetaFramePiece { ImgIndex = -1, Attr1 = 0x0800 }]);
                wan.ParticleOffsets.Add(particleOffset);
                return (emptyIdx, 0, 0);
            }

            int cw = maxX - minX;
            int ch = maxY - minY;
            int baseX = minX - relCenterX;
            int baseY = minY - relCenterY;

            byte[] cropped = new byte[cw * ch];
            for (int y = 0; y < ch; y++)
            {
                for (int x = 0; x < cw; x++)
                {
                    cropped[y * cw + x] = QuantizePixel(sheet, srcX + minX + x, srcY + minY + y, palette, colorMap);
                }
            }

            string normalKey = $"{cw}x{ch}:{Convert.ToBase64String(cropped)}";
            if (frameDedupe.TryGetValue(normalKey, out var existing))
            {
                return (existing.MetaFrameIdx, baseX - existing.BaseX, baseY - existing.BaseY);
            }

            // Check if this frame is a horizontal mirror of an existing frame
            byte[] mirrored = new byte[cw * ch];
            for (int y = 0; y < ch; y++)
            {
                int rowOff = y * cw;
                for (int x = 0; x < cw; x++)
                {
                    mirrored[rowOff + x] = cropped[rowOff + (cw - 1 - x)];
                }
            }

            string mirrorKey = $"{cw}x{ch}:{Convert.ToBase64String(mirrored)}";
            if (frameDedupe.TryGetValue(mirrorKey, out var mirrorSrc))
            {
                var mirroredPieces = new List<Wan.MetaFramePiece>(mirrorSrc.Pieces.Count);
                foreach (var sp in mirrorSrc.Pieces)
                {
                    var (pw, _) = WanRenderer.GetPieceDimensionsInTiles(sp);
                    int oldX = WanRenderer.GetPieceXOffset(sp);
                    int newX = -(oldX + pw * 8) + mirrorSrc.BaseX * 2 + cw;
                    ushort newAttr1 = (ushort)((sp.Attr1 ^ 0x1000) & ~0x01FF | ((newX + 256) & 0x01FF));
                    mirroredPieces.Add(new Wan.MetaFramePiece
                    {
                        ImgIndex = sp.ImgIndex,
                        Unk0 = sp.Unk0,
                        Attr0 = sp.Attr0,
                        Attr1 = newAttr1,
                        Attr2 = sp.Attr2
                    });
                }

                int mirrorFrameIdx = wan.MetaFrames.Count;
                wan.MetaFrames.Add(mirroredPieces);
                wan.ParticleOffsets.Add(particleOffset);
                frameDedupe[normalKey] = (mirrorFrameIdx, mirrorSrc.BaseX, mirrorSrc.BaseY, mirroredPieces);
                return (mirrorFrameIdx, baseX - mirrorSrc.BaseX, baseY - mirrorSrc.BaseY);
            }

            int tw = Math.Max(1, (cw + 7) / 8);
            int th = Math.Max(1, (ch + 7) / 8);

            var nonEmptyTile = new bool[tw, th];
            for (int ty = 0; ty < th; ty++)
            {
                for (int tx = 0; tx < tw; tx++)
                {
                    bool hasPixels = false;
                    for (int py = 0; py < 8 && !hasPixels; py++)
                    {
                        int sy = ty * 8 + py;
                        if (sy >= ch) break;
                        for (int px = 0; px < 8; px++)
                        {
                            int sx = tx * 8 + px;
                            if (sx >= cw) break;
                            if (cropped[sy * cw + sx] != 0)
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

                        bool allFree = true;
                        for (int dy = 0; dy < ph && allFree; dy++)
                        {
                            for (int dx = 0; dx < pw; dx++)
                            {
                                if (covered[tx + dx, ty + dy])
                                {
                                    allFree = false;
                                    break;
                                }
                            }
                        }

                        if (!allFree)
                        {
                            continue;
                        }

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
                                int sy = (ty + dy) * 8 + py;
                                for (int px = 0; px < 8; px += 2)
                                {
                                    int sx0 = (tx + dx) * 8 + px;
                                    int sx1 = sx0 + 1;
                                    byte low = sy < ch && sx0 < cw ? cropped[sy * cw + sx0] : (byte)0;
                                    byte high = sy < ch && sx1 < cw ? cropped[sy * cw + sx1] : (byte)0;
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

                    int xOff = baseX + tx * 8;
                    int yOff = baseY + ty * 8;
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
            wan.ParticleOffsets.Add(particleOffset);
            frameDedupe[normalKey] = (metaIdx, baseX, baseY, pieces);
            return (metaIdx, 0, 0);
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

        private static bool HasNonTransparentPixels(SKBitmap sheet, int x, int y, int w, int h)
        {
            for (int py = 0; py < h && y + py < sheet.Height; py++)
            {
                for (int px = 0; px < w && x + px < sheet.Width; px++)
                {
                    if (sheet.GetPixel(x + px, y + py).Alpha >= 128)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static (int X, int Y, bool Found) FindShadowMarker(SKBitmap? shadowSheet, int cellX, int cellY, int w, int h, int defX, int defY)
        {
            if (shadowSheet == null) return (defX, defY, false);
            for (int py = 0; py < h && cellY + py < shadowSheet.Height; py++)
            {
                for (int px = 0; px < w && cellX + px < shadowSheet.Width; px++)
                {
                    var c = shadowSheet.GetPixel(cellX + px, cellY + py);
                    if (c.Alpha == 255 && c.Red == 255 && c.Green == 255 && c.Blue == 255)
                    {
                        return (px, py, true);
                    }
                }
            }
            return (defX, defY, false);
        }

        private static (Wan.ParticleOffset Offset, bool HasCenter) FindOffsets(SKBitmap? offsetsSheet, int cellX, int cellY, int w, int h, int relCenterX, int relCenterY)
        {
            var po = new Wan.ParticleOffset();
            if (offsetsSheet == null) return (po, false);

            bool hasCenter = false;
            bool hasHead = false;
            for (int py = 0; py < h && cellY + py < offsetsSheet.Height; py++)
            {
                for (int px = 0; px < w && cellX + px < offsetsSheet.Width; px++)
                {
                    var c = offsetsSheet.GetPixel(cellX + px, cellY + py);
                    if (c.Alpha != 255) continue;
                    short ox = (short)(px - relCenterX);
                    short oy = (short)(py - relCenterY);

                    if (c.Green == 255)
                    {
                        po.CenterX = ox;
                        po.CenterY = oy;
                        hasCenter = true;
                    }
                    if (c.Red == 255)
                    {
                        po.LeftHandX = ox;
                        po.LeftHandY = oy;
                    }
                    if (c.Blue == 255)
                    {
                        po.RightHandX = ox;
                        po.RightHandY = oy;
                    }
                    if (c.Red == 0 && c.Green == 0 && c.Blue == 0)
                    {
                        po.HeadX = ox;
                        po.HeadY = oy;
                        hasHead = true;
                    }
                }
            }

            if (hasCenter && !hasHead)
            {
                po.HeadX = po.CenterX;
                po.HeadY = po.CenterY;
            }
            return (po, hasCenter);
        }

        private static Bounds GetTightBounds(SKBitmap bmp)
        {
            int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    if (bmp.GetPixel(x, y).Alpha > 0)
                    {
                        if (x < minX) minX = x;
                        if (y < minY) minY = y;
                        if (x + 1 > maxX) maxX = x + 1;
                        if (y + 1 > maxY) maxY = y + 1;
                    }
                }
            }
            return minX == int.MaxValue ? new Bounds(0, 0, 1, 1) : new Bounds(minX, minY, maxX, maxY);
        }

        private static Bounds CenterBounds(Bounds b, int cx, int cy)
        {
            int halfW = Math.Max(Math.Abs(b.X1 - cx), Math.Abs(b.X2 - cx));
            int halfH = Math.Max(Math.Abs(b.Y1 - cy), Math.Abs(b.Y2 - cy));
            return new Bounds(cx - halfW, cy - halfH, cx + halfW, cy + halfH);
        }

        private static Bounds RoundUpBox(Bounds b)
        {
            int wRem = b.Width % 8;
            int wAdd = wRem == 0 ? 0 : 8 - wRem;
            int hRem = b.Height % 8;
            int hAdd = hRem == 0 ? 0 : 8 - hRem;
            return new Bounds(b.X1 - wAdd / 2, b.Y1 - hAdd / 2, b.X2 + (wAdd - wAdd / 2), b.Y2 + (hAdd - hAdd / 2));
        }

        private static readonly string[] ShadowPatternRows =
        [
            ".......BBBBBBBB.......",
            "...BBBBBRRRRRRBBBBB...",
            ".BBBBRRRGGGGGGRRRBBBB.",
            "BBBBRRRGGGGGGGGRRRBBBB",
            "BBBBRRRGGGGWGGGRRRBBBB",
            ".BBBBRRRGGGGGGRRRBBBB.",
            "...BBBBBRRRRRRBBBBB...",
            ".......BBBBBBBB......."
        ];

        private static void DrawShadowMarker(SKBitmap bmp, int cx, int cy, int tileX, int tileY, int cellW, int cellH)
        {
            // SpriteBot/SpriteCollab *-Shadow.png 22x8 concentric marker centered on (cx, cy) with white center pixel
            for (int row = 0; row < ShadowPatternRows.Length; row++)
            {
                string line = ShadowPatternRows[row];
                int py = cy + (row - 4);
                if (py < tileY || py >= tileY + cellH) continue;

                for (int col = 0; col < line.Length; col++)
                {
                    char ch = line[col];
                    if (ch == '.') continue;

                    int px = cx + (col - 11);
                    if (px < tileX || px >= tileX + cellW) continue;

                    SKColor color = ch switch
                    {
                        'B' => new SKColor(0, 0, 255, 255),
                        'R' => new SKColor(255, 0, 0, 255),
                        'G' => new SKColor(0, 255, 0, 255),
                        'W' => new SKColor(255, 255, 255, 255),
                        _ => SKColors.Transparent
                    };
                    bmp.SetPixel(px, py, color);
                }
            }
        }

        private static void SetOffsetPixelMax(SKBitmap bmp, int x, int y, byte r, byte g, byte b, int tileX, int tileY, int cellW, int cellH)
        {
            if (x < tileX || y < tileY || x >= tileX + cellW || y >= tileY + cellH) return;
            var cur = bmp.GetPixel(x, y);
            bmp.SetPixel(x, y, new SKColor(
                cur.Alpha == 255 ? Math.Max(cur.Red, r) : r,
                cur.Alpha == 255 ? Math.Max(cur.Green, g) : g,
                cur.Alpha == 255 ? Math.Max(cur.Blue, b) : b,
                255));
        }

        private static byte[] EncodePng(SKBitmap bmp)
        {
            using var img = SKImage.FromBitmap(bmp);
            using var data = img.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }

        private static string SanitizeAnimName(string name, int fallbackIndex)
        {
            string cleaned = name.Replace("-", string.Empty).Trim();
            return string.IsNullOrEmpty(cleaned) ? $"Anim{fallbackIndex}" : cleaned;
        }

        private static bool AreAnimGroupsEqual(Wan.AnimationGroup a, Wan.AnimationGroup b)
        {
            if (a.Sequences.Count != b.Sequences.Count) return false;
            for (int i = 0; i < a.Sequences.Count; i++)
            {
                var sa = a.Sequences[i];
                var sb = b.Sequences[i];
                if (sa.Count != sb.Count) return false;
                for (int j = 0; j < sa.Count; j++)
                {
                    if (sa[j].FrameDuration != sb[j].FrameDuration ||
                        sa[j].Flag != sb[j].Flag ||
                        sa[j].FrameIndex != sb[j].FrameIndex ||
                        sa[j].SpriteOffsetX != sb[j].SpriteOffsetX ||
                        sa[j].SpriteOffsetY != sb[j].SpriteOffsetY ||
                        sa[j].ShadowOffsetX != sb[j].ShadowOffsetX ||
                        sa[j].ShadowOffsetY != sb[j].ShadowOffsetY)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private static string BuildImageKey(Wan.WanImage img)
            => string.Join("|", img.Strips.Select(s => $"{s.IsZeroFill}:{s.Amount}:{Convert.ToBase64String(s.Pixels)}"));

        private static string BuildFrameKey(List<Wan.MetaFramePiece> pieces)
            => string.Join(";", pieces.Select(p => $"{p.ImgIndex},{p.Attr0},{p.Attr1},{p.Attr2}"));

        private static Wan.WanImage CloneImage(Wan.WanImage src) => new()
        {
            Strips = src.Strips.Select(s => new Wan.ImageStrip
            {
                Pixels = s.Pixels.ToArray(),
                IsZeroFill = s.IsZeroFill,
                Amount = s.Amount,
                Unk14 = s.Unk14,
                ZSort = s.ZSort
            }).ToList()
        };

        private static Wan.ParticleOffset CloneOffset(Wan.ParticleOffset o) => new()
        {
            HeadX = o.HeadX,
            HeadY = o.HeadY,
            LeftHandX = o.LeftHandX,
            LeftHandY = o.LeftHandY,
            RightHandX = o.RightHandX,
            RightHandY = o.RightHandY,
            CenterX = o.CenterX,
            CenterY = o.CenterY
        };

        private static void AddZipEntry(ZipArchive zip, string name, byte[] data)
        {
            var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
            using var s = entry.Open();
            s.Write(data, 0, data.Length);
        }
    }
}
