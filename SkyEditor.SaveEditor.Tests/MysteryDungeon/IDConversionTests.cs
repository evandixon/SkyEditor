using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkyEditor.SaveEditor.MysteryDungeon;
using System;

namespace SkyEditor.SaveEditor.Tests.MysteryDungeon
{
    [TestClass]
    public class IDConversionTests
    {
        private const string Category = "ID Conversion Tests";

        [TestMethod]
        [TestCategory(Category)]
        public void TestEoSToRB()
        {
            Assert.AreEqual(1, IDConversion.ConvertEoSPokemonToRB(1), "Failed to convert Bulbasaur");
            Assert.AreEqual(226, IDConversion.ConvertEoSPokemonToRB(226), "Failed to convert Unown Z");
            Assert.AreEqual(415, IDConversion.ConvertEoSPokemonToRB(227), "Failed to convert Unown !");
            Assert.AreEqual(416, IDConversion.ConvertEoSPokemonToRB(228), "Failed to convert Unown ?");
            Assert.AreEqual(227, IDConversion.ConvertEoSPokemonToRB(229), "Failed to convert Wobbuffet");
            Assert.AreEqual(276, IDConversion.ConvertEoSPokemonToRB(278), "Failed to convert Green Celebi");
            Assert.AreEqual(-1, IDConversion.ConvertEoSPokemonToRB(279, false), "Converting Pink Celebi without throwing exceptions should return -1.");
            Assert.AreEqual(277, IDConversion.ConvertEoSPokemonToRB(280), "Failed to convert Treecko");
            Assert.AreEqual(380, IDConversion.ConvertEoSPokemonToRB(383), "Failed to convert Green Keckleon");
            Assert.AreEqual(-1, IDConversion.ConvertEoSPokemonToRB(384, false), "Converting Purple Keckleon without throwing exceptions should return -1.");
            Assert.AreEqual(381, IDConversion.ConvertEoSPokemonToRB(385), "Failed to convert Shuppet.");
            Assert.AreEqual(414, IDConversion.ConvertEoSPokemonToRB(418), "Failed to convert a form of Deoxys");
            Assert.AreEqual(417, IDConversion.ConvertEoSPokemonToRB(419), "Failed to convert a form of Deoxys");
            Assert.AreEqual(418, IDConversion.ConvertEoSPokemonToRB(420), "Failed to convert a form of Deoxys");
            Assert.AreEqual(419, IDConversion.ConvertEoSPokemonToRB(421), "Failed to convert a form of Deoxys");
            Assert.AreEqual(420, IDConversion.ConvertEoSPokemonToRB(488), "Failed to convert Munchlax");
            Assert.AreEqual(421, IDConversion.ConvertEoSPokemonToRB(553), "Failed to convert Decoy");
            Assert.AreEqual(422, IDConversion.ConvertEoSPokemonToRB(554), "Failed to convert Statue");
            Assert.AreEqual(-1, IDConversion.ConvertEoSPokemonToRB(422, false), "Turtwig is not in Red/Blue Rescue Team.");
        }

        [TestMethod]
        [TestCategory(Category)]
        public void TestEoSToRBExceptions()
        {
            Assert.ThrowsException<ArgumentException>(() => IDConversion.ConvertEoSPokemonToRB(279, true), "Testing Pink Celebi did not throw argument exception.");
            Assert.ThrowsException<ArgumentException>(() => IDConversion.ConvertEoSPokemonToRB(384, true), "Testing Purple Keckleon did not throw argument exception.");
            Assert.ThrowsException<ArgumentException>(() => IDConversion.ConvertEoSPokemonToRB(422, true), "Testing Turtwig did not throw argument exception.");
            Assert.ThrowsException<ArgumentException>(() => IDConversion.ConvertEoSPokemonToRB(-1, true), "Testing negative number did not throw argument exception.");
        }
    }
}
