using System;
using System.Threading.Tasks;
using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Balance;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Balance
{
    public class WazaPTests
    {
        [Fact]
        public async Task WazaP_Should_Roundtrip_Moves_And_Multibyte_Vlq_Learnsets()
        {
            var waza = new WazaP();
            waza.Moves.Add(new WazaP.MoveData
            {
                BasePower = 80,
                Type = 5,
                Category = WazaP.MoveCategory.Special,
                Target = 2,
                Range = 3,
                Condition = 1,
                BasePP = 15,
                MoveAccuracy = 100,
                ResourceID = 42
            });
            waza.PokemonLearnsets.Add(new WazaP.PokemonMoves
            {
                LevelUpMoves = { Tuple.Create((byte)1, (ushort)10), Tuple.Create((byte)25, (ushort)450) },
                TMMoves = { 128, 300 },
                EggMoves = { 512 }
            });

            byte[] bytes = waza.ToByteArray();
            var parsed = await WazaP.OpenFile(bytes);

            parsed.Moves.Should().HaveCount(1);
            parsed.Moves[0].BasePower.Should().Be(80);
            parsed.Moves[0].Target.Should().Be(2);
            parsed.Moves[0].Range.Should().Be(3);
            parsed.Moves[0].Condition.Should().Be(1);

            parsed.PokemonLearnsets.Should().HaveCount(1);
            parsed.PokemonLearnsets[0].LevelUpMoves.Should().Equal(
                Tuple.Create((byte)1, (ushort)10),
                Tuple.Create((byte)25, (ushort)450));
            parsed.PokemonLearnsets[0].TMMoves.Should().Equal((ushort)128, (ushort)300);
            parsed.PokemonLearnsets[0].EggMoves.Should().Equal((ushort)512);
        }
    }
}
