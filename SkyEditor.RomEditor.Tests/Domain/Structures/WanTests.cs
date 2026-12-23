using System.Collections.Generic;
using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Domain.Structures
{
    public class WanTests
    {
        [Fact]
        public void WanPack_Should_Roundtrip_Compressed_And_Uncompressed()
        {
            var wan = new Wan();
            wan.Palette.Add(new Wan.PaletteColor { R = 10, G = 20, B = 30, X = 0 });
            wan.Images.Add(new Wan.WanImage
            {
                Strips =
                {
                    new Wan.ImageStrip { Pixels = new byte[] { 0x12, 0x34, 0x56, 0x78 }, Amount = 4, ZSort = 1 },
                    new Wan.ImageStrip { IsZeroFill = true, Amount = 8, ZSort = 2 }
                }
            });
            wan.MetaFrames.Add(new List<Wan.MetaFramePiece>
            {
                new Wan.MetaFramePiece { ImgIndex = 0, Attr0 = 0x100, Attr1 = 0x800, Attr2 = 0x200 }
            });
            wan.ParticleOffsets.Add(new Wan.ParticleOffset { HeadX = -4, HeadY = -12, CenterX = 1, CenterY = 2 });
            wan.AnimationGroups.Add(new Wan.AnimationGroup
            {
                Sequences =
                {
                    new List<Wan.SequenceFrame>
                    {
                        new Wan.SequenceFrame { FrameDuration = 4, Flag = 1, FrameIndex = 0, SpriteOffsetX = -2, SpriteOffsetY = 3 }
                    }
                }
            });

            foreach (bool compressed in new[] { false, true })
            {
                var pack = new WanPack { IsCompressed = compressed, Sprites = { wan } };
                var parsed = WanPack.FromBytes(pack.ToByteArray(), compressed);
                parsed.Sprites.Should().HaveCount(1);
                var s = parsed.Sprites[0];
                s.Palette.Should().HaveCount(1);
                s.Palette[0].G.Should().Be(20);
                s.Images.Should().HaveCount(1);
                s.Images[0].Strips.Should().HaveCount(2);
                s.Images[0].Strips[0].Pixels.Should().Equal(0x12, 0x34, 0x56, 0x78);
                s.Images[0].Strips[1].IsZeroFill.Should().BeTrue();
                s.Images[0].Strips[1].Amount.Should().Be(8);
                s.MetaFrames.Should().HaveCount(1);
                s.ParticleOffsets.Should().HaveCount(1);
                s.ParticleOffsets[0].HeadY.Should().Be(-12);
                s.AnimationGroups.Should().HaveCount(1);
                s.AnimationGroups[0].Sequences[0][0].FrameDuration.Should().Be(4);
            }
        }
    }
}
