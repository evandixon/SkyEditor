using AwesomeAssertions;
using SkyEditor.SaveEditor.MysteryDungeon;
using System;
using Xunit;

namespace SkyEditor.SaveEditor.Tests.MysteryDungeon
{
    public class IDConversionTests
    {
        private const string Category = "ID Conversion Tests";

        [Fact]
        [Trait("Category", Category)]
        public void TestEoSToRB()
        {
            IDConversion.ConvertEoSPokemonToRB(1).Should().Be(1, "Failed to convert Bulbasaur");
            IDConversion.ConvertEoSPokemonToRB(226).Should().Be(226, "Failed to convert Unown Z");
            IDConversion.ConvertEoSPokemonToRB(227).Should().Be(415, "Failed to convert Unown !");
            IDConversion.ConvertEoSPokemonToRB(228).Should().Be(416, "Failed to convert Unown ?");
            IDConversion.ConvertEoSPokemonToRB(229).Should().Be(227, "Failed to convert Wobbuffet");
            IDConversion.ConvertEoSPokemonToRB(278).Should().Be(276, "Failed to convert Green Celebi");
            IDConversion.ConvertEoSPokemonToRB(279, false).Should().Be(-1, "Converting Pink Celebi without throwing exceptions should return -1.");
            IDConversion.ConvertEoSPokemonToRB(280).Should().Be(277, "Failed to convert Treecko");
            IDConversion.ConvertEoSPokemonToRB(383).Should().Be(380, "Failed to convert Green Keckleon");
            IDConversion.ConvertEoSPokemonToRB(384, false).Should().Be(-1, "Converting Purple Keckleon without throwing exceptions should return -1.");
            IDConversion.ConvertEoSPokemonToRB(385).Should().Be(381, "Failed to convert Shuppet.");
            IDConversion.ConvertEoSPokemonToRB(418).Should().Be(414, "Failed to convert a form of Deoxys");
            IDConversion.ConvertEoSPokemonToRB(419).Should().Be(417, "Failed to convert a form of Deoxys");
            IDConversion.ConvertEoSPokemonToRB(420).Should().Be(418, "Failed to convert a form of Deoxys");
            IDConversion.ConvertEoSPokemonToRB(421).Should().Be(419, "Failed to convert a form of Deoxys");
            IDConversion.ConvertEoSPokemonToRB(488).Should().Be(420, "Failed to convert Munchlax");
            IDConversion.ConvertEoSPokemonToRB(553).Should().Be(421, "Failed to convert Decoy");
            IDConversion.ConvertEoSPokemonToRB(554).Should().Be(422, "Failed to convert Statue");
            IDConversion.ConvertEoSPokemonToRB(422, false).Should().Be(-1, "Turtwig is not in Red/Blue Rescue Team.");
        }

        [Fact]
        [Trait("Category", Category)]
        public void TestEoSToRBExceptions()
        {
            FluentActions.Invoking(() => IDConversion.ConvertEoSPokemonToRB(279, true)).Should().Throw<ArgumentException>("Testing Pink Celebi did not throw argument exception.");
            FluentActions.Invoking(() => IDConversion.ConvertEoSPokemonToRB(384, true)).Should().Throw<ArgumentException>("Testing Purple Keckleon did not throw argument exception.");
            FluentActions.Invoking(() => IDConversion.ConvertEoSPokemonToRB(422, true)).Should().Throw<ArgumentException>("Testing Turtwig did not throw argument exception.");
            FluentActions.Invoking(() => IDConversion.ConvertEoSPokemonToRB(-1, true)).Should().Throw<ArgumentException>("Testing negative number did not throw argument exception.");
        }
    }
}
