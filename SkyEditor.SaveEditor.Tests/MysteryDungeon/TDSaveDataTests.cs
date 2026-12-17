using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Linq;

namespace SkyEditor.SaveEditor.Tests.MysteryDungeon
{
    [TestClass]
    public class TDSaveDataTests
    {
        public const string TestCategory = "Explorers of Time Data Tests";

        private byte[] GetTestSaveData()
        {
            return DataUtil.GetBinaryResource("EoT.sav");
        }

        private TDSave GetTestSave()
        {
            return new TDSave(GetTestSaveData());
        }

        [TestMethod]
        [TestCategory(TestCategory)]
        public void TestChecksumsValid()
        {
            var save = GetTestSave();
            Assert.IsTrue(save.IsPrimaryChecksumValid());
            Assert.IsTrue(save.IsSecondaryChecksumValid());
            Assert.IsTrue(save.IsQuickSaveChecksumValid());

            Assert.AreEqual(save.PrimaryChecksum, save.SecondaryChecksum, "Primary and backup checksums should match.");
        }

        [TestMethod]
        [TestCategory(TestCategory)]
        public void TestFixChecksums()
        {
            var save = GetTestSave();
            var save2 = GetTestSave();

            save2.RecalculateChecksums();

            Assert.AreEqual(save.PrimaryChecksum, save2.PrimaryChecksum);
            Assert.AreEqual(save.SecondaryChecksum, save2.SecondaryChecksum);
            Assert.AreEqual(save.QuicksaveChecksum, save2.QuicksaveChecksum);

            Assert.AreEqual(save.PrimaryChecksum, save.SecondaryChecksum, "Primary and backup checksums should match.");
        }

        #region General

        [TestMethod]
        [TestCategory(TestCategory)]
        public void General_TeamName_Read()
        {
            var save = GetTestSave();
            Assert.AreEqual("I.D.A.S.", save.TeamName);
        }

        [TestMethod]
        [TestCategory(TestCategory)]
        public void General_TeamName_Write()
        {
            var save = GetTestSave();
            var newSave = new TDSave(save.ToByteArray());
            Assert.AreEqual("I.D.A.S.", newSave.TeamName);
        }

        #endregion

        #region Items

        private void TestHeldItems(TDSave save)
        {
            Assert.AreEqual(25, save.HeldItems.Count);
        }

        [TestMethod]
        [TestCategory(TestCategory)]
        public void HeldItems_Read()
        {
            var save = GetTestSave();
            TestHeldItems(save);
        }

        [TestMethod]
        [TestCategory(TestCategory)]
        public void HeldItems_Write()
        {
            var save = GetTestSave();
            var newSave = new TDSave(save.ToByteArray());
            TestHeldItems(newSave);

            // Test raw data
            for (int i = 0; i < save.HeldItems.Count; i++)
            {
                Assert.AreEqual(save.HeldItems[i], newSave.HeldItems[i]);
            }
        }

        #endregion

        #region Stored Pokemon

        private void TestStoredPokemon(TDSave save)
        {
            Assert.AreEqual(20, save.StoredPokemon.Count);

            // Player
            Assert.AreEqual(428, save.StoredPokemon[0].ID.ID);
            Assert.AreEqual(false, save.StoredPokemon[0].ID.IsFemale);
            Assert.AreEqual(50, save.StoredPokemon[0].Level);
            Assert.AreEqual("Evan", save.StoredPokemon[0].Name);

            // Partner
            Assert.AreEqual(152, save.StoredPokemon[1].ID.ID);
            Assert.AreEqual(true, save.StoredPokemon[1].ID.IsFemale);
            Assert.AreEqual(49, save.StoredPokemon[1].Level);
            Assert.AreEqual("Chikorita", save.StoredPokemon[1].Name);
        }

        [TestMethod]
        [TestCategory(TestCategory)]
        public void StoredPokemon_Read()
        {
            var save = GetTestSave();
            TestStoredPokemon(save);
        }

        [TestMethod]
        [TestCategory(TestCategory)]
        public void StoredPokemon_Write()
        {
            var save = GetTestSave();
            var newSave = new TDSave(save.ToByteArray());
            TestStoredPokemon(newSave);

            // Ensure raw data is equal
            for (int i = 0; i < save.StoredPokemon.Count; i++)
            {
                Assert.IsTrue(save.StoredPokemon[i].GetStoredPokemonBits().Bits.SequenceEqual(newSave.StoredPokemon[i].GetStoredPokemonBits().Bits));
            }
        }

        #endregion

        #region Active Pokemon

        private void TestActivePokemon(TDSave save)
        {
            Assert.AreEqual(2, save.ActivePokemon.Count);

            // Player
            Assert.AreEqual(428, save.ActivePokemon[0].ID.ID);
            Assert.AreEqual(false, save.ActivePokemon[0].ID.IsFemale);
            Assert.AreEqual(50, save.ActivePokemon[0].Level);
            Assert.AreEqual("Evan", save.ActivePokemon[0].Name);

            // Partner
            Assert.AreEqual(152, save.ActivePokemon[1].ID.ID);
            Assert.AreEqual(true, save.ActivePokemon[1].ID.IsFemale);
            Assert.AreEqual(49, save.ActivePokemon[1].Level);
            Assert.AreEqual("Chikorita", save.ActivePokemon[1].Name);
        }

        [TestMethod]
        [TestCategory(TestCategory)]
        public void ActivePokemon_Read()
        {
            var save = GetTestSave();
            TestActivePokemon(save);
        }

        [TestMethod]
        [TestCategory(TestCategory)]
        public void ActivePokemon_Write()
        {
            var save = GetTestSave();
            var newSave = new TDSave(save.ToByteArray());

            TestActivePokemon(newSave);

            // Ensure raw data is equal
            for (int i = 0; i < save.ActivePokemon.Count; i++)
            {
                Assert.IsTrue(save.ActivePokemon[i].GetActivePokemonBits().Bits.SequenceEqual(newSave.ActivePokemon[i].GetActivePokemonBits().Bits));
            }
        }

        #endregion
    }
}
