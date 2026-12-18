using AwesomeAssertions;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Linq;
using Xunit;

namespace SkyEditor.SaveEditor.Tests.MysteryDungeon
{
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

        [Fact]
        [Trait("Category", TestCategory)]
        public void TestChecksumsValid()
        {
            var save = GetTestSave();
            Assert.True(save.IsPrimaryChecksumValid());
            Assert.True(save.IsSecondaryChecksumValid());
            Assert.True(save.IsQuickSaveChecksumValid());

            save.PrimaryChecksum.Should().Be(save.SecondaryChecksum, "Primary and backup checksums should match.");
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void TestFixChecksums()
        {
            var save = GetTestSave();
            var save2 = GetTestSave();

            save2.RecalculateChecksums();

            Assert.Equal(save.PrimaryChecksum, save2.PrimaryChecksum);
            Assert.Equal(save.SecondaryChecksum, save2.SecondaryChecksum);
            Assert.Equal(save.QuicksaveChecksum, save2.QuicksaveChecksum);

            save.PrimaryChecksum.Should().Be(save.SecondaryChecksum, "Primary and backup checksums should match.");
        }

        #region General

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_TeamName_Read()
        {
            var save = GetTestSave();
            Assert.Equal("I.D.A.S.", save.TeamName);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_TeamName_Write()
        {
            var save = GetTestSave();
            var newSave = new TDSave(save.ToByteArray());
            Assert.Equal("I.D.A.S.", newSave.TeamName);
        }

        #endregion

        #region Items

        private void TestHeldItems(TDSave save)
        {
            Assert.Equal(25, save.HeldItems.Count);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void HeldItems_Read()
        {
            var save = GetTestSave();
            TestHeldItems(save);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void HeldItems_Write()
        {
            var save = GetTestSave();
            var newSave = new TDSave(save.ToByteArray());
            TestHeldItems(newSave);

            // Test raw data
            for (int i = 0; i < save.HeldItems.Count; i++)
            {
                Assert.Equal(save.HeldItems[i], newSave.HeldItems[i]);
            }
        }

        #endregion

        #region Stored Pokemon

        private void TestStoredPokemon(TDSave save)
        {
            Assert.Equal(20, save.StoredPokemon.Count);

            // Player
            Assert.Equal(428, save.StoredPokemon[0].ID.ID);
            Assert.False(save.StoredPokemon[0].ID.IsFemale);
            Assert.Equal(50, save.StoredPokemon[0].Level);
            Assert.Equal("Evan", save.StoredPokemon[0].Name);

            // Partner
            Assert.Equal(152, save.StoredPokemon[1].ID.ID);
            Assert.True(save.StoredPokemon[1].ID.IsFemale);
            Assert.Equal(49, save.StoredPokemon[1].Level);
            Assert.Equal("Chikorita", save.StoredPokemon[1].Name);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void StoredPokemon_Read()
        {
            var save = GetTestSave();
            TestStoredPokemon(save);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void StoredPokemon_Write()
        {
            var save = GetTestSave();
            var newSave = new TDSave(save.ToByteArray());
            TestStoredPokemon(newSave);

            // Ensure raw data is equal
            for (int i = 0; i < save.StoredPokemon.Count; i++)
            {
                Assert.True(save.StoredPokemon[i].GetStoredPokemonBits().Bits.SequenceEqual(newSave.StoredPokemon[i].GetStoredPokemonBits().Bits));
            }
        }

        #endregion

        #region Active Pokemon

        private void TestActivePokemon(TDSave save)
        {
            Assert.Equal(2, save.ActivePokemon.Count);

            // Player
            Assert.Equal(428, save.ActivePokemon[0].ID.ID);
            Assert.False(save.ActivePokemon[0].ID.IsFemale);
            Assert.Equal(50, save.ActivePokemon[0].Level);
            Assert.Equal("Evan", save.ActivePokemon[0].Name);

            // Partner
            Assert.Equal(152, save.ActivePokemon[1].ID.ID);
            Assert.True(save.ActivePokemon[1].ID.IsFemale);
            Assert.Equal(49, save.ActivePokemon[1].Level);
            Assert.Equal("Chikorita", save.ActivePokemon[1].Name);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void ActivePokemon_Read()
        {
            var save = GetTestSave();
            TestActivePokemon(save);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void ActivePokemon_Write()
        {
            var save = GetTestSave();
            var newSave = new TDSave(save.ToByteArray());

            TestActivePokemon(newSave);

            // Ensure raw data is equal
            for (int i = 0; i < save.ActivePokemon.Count; i++)
            {
                Assert.True(save.ActivePokemon[i].GetActivePokemonBits().Bits.SequenceEqual(newSave.ActivePokemon[i].GetActivePokemonBits().Bits));
            }
        }

        #endregion
    }
}
