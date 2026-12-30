using SkiaSharp;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Compression;
using SkyEditor.RomEditor.Models.Explorers.Monster;
using System.IO.Compression;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Monster
{
    public class SpriteBotZipConverterTests
    {
        [Fact]
        public void ImportZip_RoundTripsThroughWanAndPkdpxAndRendersFrames()
        {
            byte[] zipBytes;
            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
                {
                    var xmlEntry = zip.CreateEntry("AnimData.xml");
                    using (var sw = new StreamWriter(xmlEntry.Open()))
                    {
                        sw.Write("""
                            <?xml version="1.0" ?>
                            <AnimData>
                              <ShadowSize>1</ShadowSize>
                              <Anims>
                                <Anim>
                                  <Name>Walk</Name>
                                  <Index>0</Index>
                                  <FrameWidth>24</FrameWidth>
                                  <FrameHeight>32</FrameHeight>
                                  <Durations>
                                    <Duration>8</Duration>
                                    <Duration>10</Duration>
                                  </Durations>
                                </Anim>
                                <Anim>
                                  <Name>SpAttack</Name>
                                  <Index>4</Index>
                                  <CopyOf>Walk</CopyOf>
                                </Anim>
                              </Anims>
                            </AnimData>
                            """);
                    }

                    using var bmp = new SKBitmap(48, 32, SKColorType.Bgra8888, SKAlphaType.Unpremul);
                    bmp.Erase(SKColors.Transparent);
                    for (int y = 4; y < 20; y++)
                    {
                        for (int x = 4; x < 20; x++)
                        {
                            bmp.SetPixel(x, y, new SKColor(255, 80, 40, 255));
                            bmp.SetPixel(x + 24, y, new SKColor(255, 160, 40, 255));
                        }
                    }

                    using var img = SKImage.FromBitmap(bmp);
                    using var png = img.Encode(SKEncodedImageFormat.Png, 100);
                    var pngEntry = zip.CreateEntry("Walk-Anim.png");
                    using var ps = pngEntry.Open();
                    png.SaveTo(ps);
                }
                zipBytes = ms.ToArray();
            }

            var (wan, shadowSize) = SpriteBotZipConverter.ImportZip(zipBytes);
            Assert.Equal((sbyte)1, shadowSize);
            Assert.NotEmpty(wan.AnimationGroups[0].Sequences);

            byte[] sir0 = wan.ToByteArray();
            byte[] compressed = Pkdpx.Compress(sir0);
            byte[] decompressed = Pkdpx.Decompress(compressed);
            var reloaded = Wan.FromBytes(decompressed);

            Assert.NotEmpty(reloaded.AnimationGroups[0].Sequences);
            byte[]? renderedPng = WanRenderer.RenderMetaFramePng(reloaded, reloaded.AnimationGroups[0].Sequences[0][0].FrameIndex, 3);
            Assert.NotNull(renderedPng);
            Assert.NotEmpty(renderedPng);
        }

        [Fact]
        public void ExportZip_IncludesAnimationsFromGroundAndAttackWans()
        {
            static Wan CreateSingleAnimWan(int targetAnimIndex, byte duration)
            {
                var w = new Wan();
                w.Palette.Add(new Wan.PaletteColor { R = 0, G = 0, B = 0, X = 0 });
                w.Palette.Add(new Wan.PaletteColor { R = 255, G = 0, B = 0, X = 0 });
                byte[] pixels = Enumerable.Repeat((byte)0x11, 32).ToArray();
                w.Images.Add(new Wan.WanImage { Strips = [new Wan.ImageStrip { Pixels = pixels, Amount = 32 }] });
                w.MetaFrames.Add([new Wan.MetaFramePiece { ImgIndex = 0, Attr0 = 512, Attr1 = 256 | 0x0800 }]);
                for (int i = 0; i <= targetAnimIndex; i++)
                {
                    w.AnimationGroups.Add(new Wan.AnimationGroup());
                }
                w.AnimationGroups[targetAnimIndex].Sequences.Add([new Wan.SequenceFrame { FrameDuration = duration, FrameIndex = 0 }]);
                return w;
            }

            var dungeon = CreateSingleAnimWan(0, 4);
            var ground = CreateSingleAnimWan(7, 6);
            var attack = CreateSingleAnimWan(2, 8);

            byte[] zipBytes = SpriteBotZipConverter.ExportZip(dungeon, ground, attack, 1, null);
            using var ms = new MemoryStream(zipBytes);
            using var zip = new ZipArchive(ms, ZipArchiveMode.Read);

            Assert.NotNull(zip.GetEntry("Walk-Anim.png"));
            Assert.NotNull(zip.GetEntry("Idle-Anim.png"));
            Assert.NotNull(zip.GetEntry("Strike-Anim.png"));
            Assert.NotNull(zip.GetEntry("Walk-Offsets.png"));
            Assert.NotNull(zip.GetEntry("Walk-Shadow.png"));
        }

        [Fact]
        public void GetDefaultAnimationName_ReturnsExpectedNamesFromDefaultSpriteAnims()
        {
            Assert.Equal("EventSleep", SpriteBotZipConverter.GetDefaultAnimationName(4, 13));
            Assert.Equal("Kick", SpriteBotZipConverter.GetDefaultAnimationName(4, 2));
            Assert.Equal("Walk", SpriteBotZipConverter.GetDefaultAnimationName(0, 0));
            Assert.Equal("Shake", SpriteBotZipConverter.GetDefaultAnimationName(0, 4));
            Assert.Equal("Anim37", SpriteBotZipConverter.GetDefaultAnimationName(4, 37));
        }

        [Fact]
        public void ReadAnimNamesFromZip_ResolvesByIndexAndByDefaultNameFallback()
        {
            byte[] zipBytes;
            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
                {
                    var xmlEntry = zip.CreateEntry("AnimData.xml");
                    using var sw = new StreamWriter(xmlEntry.Open());
                    sw.Write("""
                        <?xml version="1.0" ?>
                        <AnimData>
                          <Anims>
                            <Anim>
                              <Name>CustomWalk</Name>
                              <Index>0</Index>
                            </Anim>
                            <Anim>
                              <Name>EventSleep</Name>
                            </Anim>
                          </Anims>
                        </AnimData>
                        """);
                }
                zipBytes = ms.ToArray();
            }

            var names = SpriteBotZipConverter.ReadAnimNamesFromZip(zipBytes, spriteIndex: 4);
            Assert.Equal(["CustomWalk"], names[0]);
            Assert.Equal(["EventSleep"], names[13]);
        }
    }
}
