using System.Collections.Generic;
using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Balance
{
    public class MdEvoTests
    {
        [Fact]
        public void MdEvo_Should_Roundtrip()
        {
            var evo = new MdEvo();
            evo.Entries.Add(new MdEvo.MdEvoEntry
            {
                Evos = new List<ushort> { 2, 3 },
                Eggs = new List<ushort> { 1 }
            });
            evo.Stats.Add(new MdEvo.MdEvoStats
            {
                HpBonus = 10,
                AttackBonus = -2,
                SpecialAttackBonus = 5,
                DefenseBonus = 3,
                SpecialDefenseBonus = 4
            });

            var parsed = MdEvo.FromBytes(evo.ToByteArray());
            parsed.Entries.Should().HaveCount(1);
            parsed.Entries[0].Evos.Should().Equal(2, 3);
            parsed.Entries[0].Eggs.Should().Equal(1);
            parsed.Stats.Should().HaveCount(1);
            parsed.Stats[0].HpBonus.Should().Be(10);
            parsed.Stats[0].AttackBonus.Should().Be(-2);
        }
    }
}
