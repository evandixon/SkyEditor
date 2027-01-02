using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Balance
{
    public class MLevelTests
    {
        [Fact]
        public void MLevel_Should_Roundtrip()
        {
            var mlevel = new MLevel();
            var growth = new MLevel.PokemonStatGrowth();
            for (int lvl = 0; lvl < MLevel.LevelsPerPokemon; lvl++)
            {
                growth.Levels.Add(new MLevel.LevelEntry
                {
                    ExperienceRequired = lvl * 100,
                    HpGrowth = (ushort)(lvl % 5 + 1),
                    AttackGrowth = (byte)(lvl % 3),
                    SpecialAttackGrowth = (byte)(lvl % 4),
                    DefenseGrowth = 1,
                    SpecialDefenseGrowth = 2,
                    Null = 0
                });
            }
            mlevel.Entries.Add(growth);

            byte[] bytes = mlevel.ToByteArray();
            var parsed = MLevel.FromBytes(bytes);

            parsed.Entries.Should().HaveCount(1);
            parsed.Entries[0].Levels.Should().HaveCount(MLevel.LevelsPerPokemon);
            parsed.Entries[0].Levels[42].ExperienceRequired.Should().Be(4200);
            parsed.Entries[0].Levels[42].HpGrowth.Should().Be((ushort)(42 % 5 + 1));
            parsed.Entries[0].Levels[42].SpecialDefenseGrowth.Should().Be(2);
        }
    }
}
