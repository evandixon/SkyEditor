using AwesomeAssertions;
using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System.Linq;
using Xunit;

namespace SkyEditor.SaveEditor.Tests.MysteryDungeon
{
    public class SkySaveDataTests
    {
        public const string TestCategory = "Explorers of Sky Data Tests";

        private byte[] GetTestSaveData()
        {
            return DataUtil.GetBinaryResource("EoS.sav");
        }

        private SkySave GetTestSave()
        {
            return new SkySave(GetTestSaveData());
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
            Assert.Equal("Blue", save.TeamName);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_TeamName_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal("Blue", newSave.TeamName);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_Adventres_Read()
        {
            var save = GetTestSave();
            Assert.Equal(128, save.NumberOfAdventures);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_Adventures_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal(128, newSave.NumberOfAdventures);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_ExplorersRank_Read()
        {
            var save = GetTestSave();
            Assert.Equal(SkyExplorerRank.Diamond, save.ExplorerRank);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_ExplorersRank_Edit()
        {
            var save = GetTestSave();

            save.ExplorerRank = SkyExplorerRank.Normal;
            Assert.Equal(SkyExplorerRank.Normal, save.ExplorerRank);
            Assert.Equal(0, save.ExplorerRankPoints);

            save.ExplorerRank = SkyExplorerRank.Guildmaster;
            Assert.Equal(SkyExplorerRank.Guildmaster, save.ExplorerRank);
            Assert.Equal(100000, save.ExplorerRankPoints);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_ExplorersRankPoints_Read()
        {
            var save = GetTestSave();
            Assert.Equal(3820, save.ExplorerRankPoints);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_ExplorersRankPoints_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal(3820, newSave.ExplorerRankPoints);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_StoredMoney_Read()
        {
            var save = GetTestSave();
            Assert.Equal(44459, save.StoredMoney);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_StoredMoney_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal(44459, newSave.StoredMoney);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_HeldMoney_Read()
        {
            var save = GetTestSave();
            Assert.Equal(42, save.HeldMoney);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_HeldMoney_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal(42, newSave.HeldMoney);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_SpEpisodeHeldMoney_Read()
        {
            var save = GetTestSave();
            Assert.Equal(0, save.SpEpisodeHeldMoney);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void General_SpEpisodeHeldMoney_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal(0, newSave.SpEpisodeHeldMoney);
        }

        #endregion

        #region Items

        private void TestItem(ExplorersItem item, int id, int containedItem, int quantity, bool isBox, bool isUsedTM, bool isStackable)
        {
            Assert.Equal(id, item.ID);
            Assert.Equal(containedItem, item.ContainedItemID);
            Assert.Equal(quantity, item.Quantity);
            Assert.Equal(isBox, item.IsBox);
            Assert.Equal(isUsedTM, item.IsUsedTM);
            Assert.Equal(isStackable, item.IsStackableItem);
        }

        private void TestHeldItem(SkyHeldItem item, int id, int containedItem, int quantity, bool isBox, bool isUsedTM, bool isStackable, int heldBy)
        {
            Assert.True(item.IsValid, "Invalid items shouldn't be accessible");
            Assert.Equal(id, item.ID);
            Assert.Equal(containedItem, item.ContainedItemID);
            Assert.Equal(quantity, item.Quantity);
            Assert.Equal(isBox, item.IsBox);
            Assert.Equal(isUsedTM, item.IsUsedTM);
            Assert.Equal(isStackable, item.IsStackableItem);
            Assert.Equal(heldBy, (int)item.Holder);
        }

        private void TestStoredItems(SkySave save)
        {
            Assert.Equal(321, save.StoredItems.Count);

            // Page 1
            TestItem(save.StoredItems[0], 37, 0, 1, false, false, false); // Def scarf
            TestItem(save.StoredItems[1], 37, 0, 1, false, false, false); // Def Scarf
            TestItem(save.StoredItems[2], 37, 0, 1, false, false, false); // Def Scarf
            TestItem(save.StoredItems[3], 37, 0, 1, false, false, false); // Def Scarf
            TestItem(save.StoredItems[4], 16, 0, 1, false, false, false); // Mobile Scarf
            TestItem(save.StoredItems[5], 51, 0, 1, false, false, false); // Pass Scarf
            TestItem(save.StoredItems[6], 27, 0, 1, false, false, false); // Pecha Scarf
            TestItem(save.StoredItems[7], 27, 0, 1, false, false, false); // Pecha Scarf

            // Page 2
            TestItem(save.StoredItems[8], 27, 0, 1, false, false, false); // Pecha Scarf
            TestItem(save.StoredItems[9], 27, 0, 1, false, false, false); // Pecha Scarf
            TestItem(save.StoredItems[10], 31, 0, 1, false, false, false); // Sneak Scarf
            TestItem(save.StoredItems[11], 17, 0, 1, false, false, false); // Heal Ribbon
            TestItem(save.StoredItems[12], 23, 0, 1, false, false, false); // Joy Ribbon
            TestItem(save.StoredItems[13], 23, 0, 1, false, false, false); // Joy Ribbon
            TestItem(save.StoredItems[14], 436, 0, 1, false, false, false); // Viridian Bow
            TestItem(save.StoredItems[15], 25, 0, 1, false, false, false); // Persim Band

            // ...

            // Page 4
            // ...
            TestItem(save.StoredItems[31], 2, 0, 8, false, false, true); // Iron Thorn (8)

            // Page 5 
            // ...
            TestItem(save.StoredItems[33], 7, 0, 20, false, false, true); // Gravelrock (20)

            // ...

            // Page 41
            TestItem(save.StoredItems[320], 714, 0, 1, false, false, false); // Grotle Twig
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void StoredItems_Read()
        {
            var save = GetTestSave();
            TestStoredItems(save);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void StoredItems_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            TestStoredItems(newSave);

            // Test raw data
            for (int i = 0; i < save.StoredItems.Count; i++)
            {
                Assert.Equal(save.StoredItems[i], newSave.StoredItems[i]);
            }
        }

        private void TestHeldItems(SkySave save)
        {
            Assert.Equal(12, save.HeldItems.Count);
            TestHeldItem(save.HeldItems[0], 131, 0, 1, false, false, false, 0); // Gray Gummi
            TestHeldItem(save.HeldItems[1], 128, 0, 1, false, false, false, 0); // Sky Gummi
            TestHeldItem(save.HeldItems[2], 123, 0, 1, false, false, false, 0); // Yellow Gummi
            TestHeldItem(save.HeldItems[3], 90, 0, 1, false, false, false, 0); // Chesto Berry
            TestHeldItem(save.HeldItems[4], 69, 0, 1, false, false, false, 0); // Heal Seed
            TestHeldItem(save.HeldItems[5], 83, 0, 1, false, false, false, 0); // Totter Seed
            TestHeldItem(save.HeldItems[6], 86, 0, 1, false, false, false, 0); // Warp Seed
            TestHeldItem(save.HeldItems[7], 86, 0, 1, false, false, false, 0); // Warp Seed

            TestHeldItem(save.HeldItems[8], 187, 215, 1, false, true, false, 0); // Used TM (Dig)
            TestHeldItem(save.HeldItems[9], 309, 0, 1, false, false, false, 0); // Mug Orb
            TestHeldItem(save.HeldItems[10], 84, 0, 1, false, false, false, 0); // Sleep Seed
            TestHeldItem(save.HeldItems[11], 373, 132, 1, true, false, false, 0); // Nifty Box (Purple Gummi)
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
            var newSave = new SkySave(save.ToByteArray());
            TestHeldItems(newSave);

            // Test raw data
            for (int i = 0; i < save.HeldItems.Count; i++)
            {
                Assert.Equal(save.HeldItems[i], newSave.HeldItems[i]);
            }
        }

        private void EnsureNoSpEpisodeHeldItems()
        {
            Assert.Empty(GetTestSave().SpEpisodeHeldItems);
        }

        private void EnsureNoFriendRescueHeldItems()
        {
            Assert.Empty(GetTestSave().FriendRescueHeldItems);
        }

        #endregion

        #region Stored Pokemon

        private void TestStoredPokemon(SkySave save)
        {
            Assert.Equal(97, save.StoredPokemon.Count);

            // Player
            Assert.Equal(490, save.StoredPokemon[0].ID.ID);
            Assert.False(save.StoredPokemon[0].ID.IsFemale);
            Assert.Equal(60, save.StoredPokemon[0].Level);
            Assert.Equal("Evan", save.StoredPokemon[0].Name);

            // Partner
            Assert.Equal(430, save.StoredPokemon[1].ID.ID);
            Assert.False(save.StoredPokemon[1].ID.IsFemale);
            Assert.Equal(59, save.StoredPokemon[1].Level);
            Assert.Equal("Empoleon", save.StoredPokemon[1].Name);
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
            var newSave = new SkySave(save.ToByteArray());
            TestStoredPokemon(newSave);

            // Ensure raw data is equal
            for (int i = 0; i < save.StoredPokemon.Count; i++)
            {
                Assert.True(save.StoredPokemon[i].GetStoredPokemonBits().Bits.SequenceEqual(newSave.StoredPokemon[i].GetStoredPokemonBits().Bits));
            }
        }

        #endregion

        #region Active Pokemon

        private void TestActivePokemon(SkySave save)
        {
            Assert.Equal(2, save.ActivePokemon.Count);

            // Player
            Assert.Equal(490, save.ActivePokemon[0].ID.ID);
            Assert.False(save.ActivePokemon[0].ID.IsFemale);
            Assert.Equal(60, save.ActivePokemon[0].Level);
            Assert.Equal("Evan", save.ActivePokemon[0].Name);

            // Partner
            Assert.Equal(430, save.ActivePokemon[1].ID.ID);
            Assert.False(save.ActivePokemon[1].ID.IsFemale);
            Assert.Equal(59, save.ActivePokemon[1].Level);
            Assert.Equal("Empoleon", save.ActivePokemon[1].Name);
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
            var newSave = new SkySave(save.ToByteArray());

            TestActivePokemon(newSave);

            // Ensure raw data is equal
            for (int i = 0; i < save.ActivePokemon.Count; i++)
            {
                Assert.True(save.ActivePokemon[i].GetActivePokemonBits().Bits.SequenceEqual(newSave.ActivePokemon[i].GetActivePokemonBits().Bits));
            }
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void ActivePokemon_Gender_Write()
        {
            var pokemon = new SkyActivePokemon
            {
                IsValid = true,
                ID = new ExplorersPokemonId(490, isFemale: true),
                Name = "Evan"
            };
            var roundTrippedPokemon = new SkyActivePokemon(pokemon.GetActivePokemonBits());
            Assert.Equal(490, roundTrippedPokemon.ID.ID);
            Assert.True(roundTrippedPokemon.ID.IsFemale);
            Assert.Equal(1090, roundTrippedPokemon.ID.RawID);

            var save = GetTestSave();
            save.ActivePokemon[0].ID.IsFemale = true;
            var newSave = new SkySave(save.ToByteArray());

            Assert.Equal(490, newSave.ActivePokemon[0].ID.ID);
            Assert.True(newSave.ActivePokemon[0].ID.IsFemale);
            Assert.Equal(430, newSave.ActivePokemon[1].ID.ID);
            Assert.False(newSave.ActivePokemon[1].ID.IsFemale);
        }

        #endregion

        #region History

        [Fact]
        [Trait("Category", TestCategory)]
        public void OriginalPlayerPokemon_Read()
        {
            var save = GetTestSave();
            Assert.Equal(489, save.OriginalPlayerPokemon.ID);
            Assert.False(save.OriginalPlayerPokemon.IsFemale);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void OriginalPlayerPokemon_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal(489, newSave.OriginalPlayerPokemon.ID);
            Assert.False(newSave.OriginalPlayerPokemon.IsFemale);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void OriginalPartnerPokemon_Read()
        {
            var save = GetTestSave();
            Assert.Equal(428, save.OriginalPartnerPokemon.ID);
            Assert.False(save.OriginalPartnerPokemon.IsFemale);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void OriginalPartnerPokemon_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal(428, newSave.OriginalPartnerPokemon.ID);
            Assert.False(newSave.OriginalPartnerPokemon.IsFemale);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void OriginalPlayerName_Read()
        {
            var save = GetTestSave();
            Assert.Equal("Evan", save.OriginalPlayerName);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void OriginalPlayerName_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal("Evan", newSave.OriginalPlayerName);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void OriginalPartnerName_Read()
        {
            var save = GetTestSave();
            Assert.Equal("Piplup", save.OriginalPartnerName);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void OriginalPartnerName_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal("Piplup", newSave.OriginalPartnerName);
        }
        #endregion

        #region Settings

        [Fact]
        [Trait("Category", TestCategory)]
        public void WindowFrameType_Read()
        {
            var save = GetTestSave();
            Assert.Equal(5, save.WindowFrameType);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void WindowFrameType_Write()
        {
            var save = GetTestSave();
            var newSave = new SkySave(save.ToByteArray());
            Assert.Equal(5, newSave.WindowFrameType);
        }
        #endregion
    }
}
