using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Balance
{
    public class MonsterMDFileTests
    {
        [Fact]
        public void MonsterMDFile_Should_Roundtrip_All_Fields()
        {
            var md = new MonsterMDFile();
            md.Entries.Add(new MonsterMDEntry
            {
                EntityID = 25,
                DexNumber = 25,
                SpriteIndex = -1,
                Gender = MonsterMDEntry.PokemonGender.Female,
                RecruitRate = -120,
                Weight = 60,
                Size = 4,
                Unk17 = 16,
                Unk18 = 32,
                ShadowSize = MonsterMDEntry.PokemonShadowSize.Large,
                ChanceSpawnAsleep = -5,
                HpRegeneration = 150,
                SpawnThreshold = -10,
                BaseFormIndex = 25,
                ExclusiveItem1 = -1,
                Unk27 = 100,
                CanMove = true,
                CanEvolve = true
            });

            var parsed = MonsterMDFile.FromBytes(md.ToByteArray());
            parsed.Entries.Should().HaveCount(1);
            var e = parsed.Entries[0];
            e.SpriteIndex.Should().Be(-1);
            e.RecruitRate.Should().Be(-120);
            e.Unk17.Should().Be(16);
            e.Unk18.Should().Be(32);
            e.ShadowSize.Should().Be(MonsterMDEntry.PokemonShadowSize.Large);
            e.ChanceSpawnAsleep.Should().Be(-5);
            e.HpRegeneration.Should().Be(150);
            e.SpawnThreshold.Should().Be(-10);
            e.ExclusiveItem1.Should().Be(-1);
            e.CanMove.Should().BeTrue();
            e.CanEvolve.Should().BeTrue();
            e.ItemRequiredForSpawning.Should().BeFalse();
        }
    }
}
