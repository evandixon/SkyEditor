using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.CustomEncoding;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    public class LanguageString
    {
        public enum Region
        {
            Unknown,
            US,
            Europe,
            Japan
        }

        public enum StringBlock
        {
            ItemNames,
            MoveNames,
            PokemonNames,
            PokemonCategories,
            MoveDescriptions,
            ItemLongDescriptions,
            ItemShortDescriptions,
            TypeNames,
            AbilityNames,
            AbilityDescriptions,
            PortraitNames,
            LocationNames,
            DialogueHealthy,
            DialogueHalfLife,
            DialoguePinch,
            DialogueLevelUp,
            DialogueWait,
            DialogueGroundWait,
            FriendRescueSetPhrases,
            FriendRescueMessageInputStrings,
            DebugStringsGameInit,
            UtilStrings,
            ChapterAndSpecialEpisodeStrings,
            ExplorerRanksNames,
            DefaultMenuStrings1,
            DefaultMenuStrings2,
            DebugStringsMainMenu,
            DefaultTeamNames,
            SaveDataStrings,
            PrizeTicketStrings,
            JobDebriefingRelatedStringsPrimary,
            JobDebriefingRelatedStringsSecondary,
            DungeonItemActionMenuStrings,
            GummiFeedback,
            DungeonItemPickupMenuStrings,
            StorageSpaceFullStrings,
            TreasureBagFullStrings,
            NewRecruitFullStrings,
            KangaskhanStorageFilterStrings,
            KangaskhanStorageStrings,
            KecleonMarketStrings,
            DuskullBankStrings,
            ChanseyDayCareStrings,
            CroagunkSwapShopStrings,
            XatuAppraisalStrings,
            ElectivireLinkShopStrings,
            ChimechoAssemblyStrings,
            LuminousSpringStrings,
            DiaryStrings,
            LevelUpStrings,
            ExclusiveItemsStrings,
            SpecialEpisodeItemHandlingStrings,
            DemoDungeonStrings,
            SkyJukeboxMenuStrings,
            MusicTracks,
            PersonalityQuizQuestions,
            PersonalityQuizAnswers,
            PersonalityQuizResults,
            PersonalityQuizAura,
            PartnerSelectionStrings,
            NewGameWelcome,
            PersonalityQuizAuraFingerMove,
            PersonalityQuizDebugBreakdown,
            PersonalityQuizDebugColored,
            SentryDutyStrings,
            SentryDutyHints,
            DungeonItemUsageBasic,
            DungeonMenuStringsPrimary,
            DungeonStatusEffectStrings,
            DungeonMenuStringsDetails,
            DungeonMenuStringsSecondary,
            DungeonDefeatedDialogueStrings,
            DungeonClearedDialogueStrings,
            DungeonItemUsageBag,
            WeatherChangeFeedback,
            WeatherNames,
            FloorWideStatus,
            StoryMissionObjectives,
            MissionFailureFaintStrings,
            SpeedChangeFeedback,
            DungeonPotentialRecruitStrings,
            DungeonGummiFeedback,
            TrapsFeedbackPrimary,
            NothingAtFeetString,
            DungeonFriendRescueStrings,
            DungeonGeneralFeedback1,
            DungeonGeneralFeedback2,
            SomethingsStirringStrings,
            DungeonGeneralFeedback3,
            DungeonNewRecruitStrings,
            DungeonGeneralFeedback4,
            StatusEffectResolvedFeedback,
            StatusEffectApplyFeedback,
            PokemonStatsChangeFeedback1,
            StatusEffectProtectFeedback1,
            PPRecoverStrings,
            ConversionSketchStrings,
            StatusEffectProtectFeedback2,
            DungeonPokemonStatNames,
            PokemonStatsChangeFeedback2,
            DungeonGeneralFeedback5,
            MissionFeedback,
            DungeonGeneralFeedback6,
            KecleonDungeonShopStrings,
            AnchoredFeedback,
            TrapsFeedbackSecondary,
            DungeonGeneralFeedback7,
            MoveFeedbackPrimary,
            DungeonLevelUpDetailStrings,
            KirliaSecretBazaarStrings,
            GrabBagsShopStrings,
            ShedinjaShopStrings,
            MimeJrSpaStrings,
            SwalotsShopStrings,
            TeamTacticsMenuStrings,
            ItemBecameStickyString,
            TacticsNames,
            TacticsDescriptions,
            IQSkillsNames,
            IQSkillsDescriptions,
            MoveTargetsStrings,
            AccuracyPowerStarsRatings,
            AlwaysHitNoDamageStrings,
            TrapNames,
            TrapDescriptions,
            StatusNamesAndDescriptions,
            AuxiliaryMoveDescriptions,
            WirelessConnectionStrings,
            FriendCodeStrings,
            EmailStrings,
            WiFiConnectionStrings,
            WonderMailSStrings,
            GameTradeStrings,
            MissionBoardStrings,
            SOSMailStrings,
            MissionTitleSetPhrases,
            MissionDescriptionSetPhrases,
            MissionDetailStrings,
            MissionObjectiveStrings,
            DebugStringsMission,
            DebugStringsSwitch,
            DebugStringsData,
            DebugStringsChecks,
            DebugStringsGeneral,
            DebugStringsManipulation,
            DebugStringsTesting,
            DebugStringsScripts,
            DebugStringsMenu,
            DebugStringsStatus,
            DebugStringsDungeon1,
            DebugStringsDungeon2,
            DebugStringsPKMNStorage,
            DebugStringsMessage,
            DebugStringsTriggers,
            DebugStringsBulletin1,
            DebugStringsBulletin2,
            DebugStringsMail,
            DebugStringsName,
            DebugStringsParameters,
            DebugStringsCounter,
            GameAndDungeonHints,
            AdventureLogEntries,
            GroundMapNames,
            DungeonNamesMain,
            DungeonNamesSelection,
            DungeonNamesSetDungeonBanner,
            DungeonNamesBanner,
            StaffRoll1,
            SpecialMissionStrings,
            SuperHasbrelloAndBidoofFamily,
            SpindasJuiceBarStrings,
            RecycleShopStrings,
            StaffRoll2,
            StaffRoll3,
            NewPokemonNames,
            NewPokemonCategories,
            EnterDungeonStrings,
            EnglishPokemonNames,
        }

        public LanguageString()
        {
            Items = new List<string>();
        }

        public static int ConvertEUToUS(int offset)
        {
            if (offset == 3938 || offset == 3939)
            {
                throw new IndexOutOfRangeException("Indexes 3938 and 3939 do not have a US equivalent.");
            }
            else if (offset < 3938)
            {
                return offset;
            }
            else if (3938 < offset && offset < 17600)
            {
                return offset - 2;
            }
            else if (17600 <= offset && offset < 17812)
            {
                throw new NotImplementedException("Conversion in the Staff Credits is currently not supported.");
            }
            else
            {
                return offset - 31;
            }
        }

        public static int ConvertUSToEU(int offset)
        {
            if (offset < 3938)
            {
                return offset;
            }
            else if (3938 <= offset && offset < 17598)
            {
                return offset + 2;
            }
            else if (17598 <= offset && offset < 17781)
            {
                throw new NotImplementedException("Conversion in the Staff Credits is currently not supported.");
            }
            else
            {
                return offset + 31;
            }
        }

        public Region FileRegion
        {
            get
            {
                if (Items.Count == 18451 || Items.Count == 22547) return Region.US;
                if (Items.Count == 18482 || Items.Count == 22578) return Region.Europe;
                if (Items.Count == 19009) return Region.Japan;
                return Region.Unknown;
            }
        }

        public List<string> Items { get; set; }

        public string this[int index]
        {
            get => Items[index];
            set => Items[index] = value;
        }

        public static async Task<LanguageString> OpenFile(string filename, IFileSystem provider)
        {
            var bytes = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return OpenFile(bytes);
        }

        public static LanguageString OpenFile(byte[] bytes)
        {
            var result = new LanguageString();
            uint offset1 = BitConverter.ToUInt32(bytes, 0);
            var encoding = new Pmd2StringEncoding();

            for (int count = 0; count <= (int)offset1 - 5; count += 4)
            {
                uint startOffset = BitConverter.ToUInt32(bytes, count);
                uint endOffset = startOffset;
                while (endOffset < bytes.Length && bytes[endOffset] != 0)
                {
                    endOffset++;
                }
                result.Items.Add(encoding.GetString(bytes, (int)startOffset, (int)(endOffset - startOffset)));
            }

            return result;
        }

        public byte[] ToByteArray()
        {
            var encoding = new Pmd2StringEncoding();
            var offsets = new uint[Items.Count + 1];
            var stringDataBytes = new List<byte>();

            for (int count = 0; count < Items.Count; count++)
            {
                uint offset = (uint)(offsets.Length * 4 + stringDataBytes.Count);
                offsets[count] = offset;
                var strBytes = encoding.GetBytes(Items[count].Replace("\r\n", "\r"));
                stringDataBytes.AddRange(strBytes);
                stringDataBytes.Add(0);
            }

            offsets[offsets.Length - 1] = (uint)(offsets.Length * 4 + stringDataBytes.Count);

            var totalData = new List<byte>(offsets.Length * 4 + stringDataBytes.Count);
            foreach (uint offset in offsets)
            {
                totalData.AddRange(BitConverter.GetBytes(offset));
            }
            totalData.AddRange(stringDataBytes);
            return totalData.ToArray();
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }

                private static readonly Dictionary<Region, Dictionary<StringBlock, (int Begin, int End)>> StringBlockRanges = new()
        {
            [Region.US] = new Dictionary<StringBlock, (int Begin, int End)>
            {
                [StringBlock.FriendRescueSetPhrases] = (0, 252),
                [StringBlock.FriendRescueMessageInputStrings] = (252, 311),
                [StringBlock.DebugStringsGameInit] = (311, 361),
                [StringBlock.UtilStrings] = (361, 366),
                [StringBlock.ChapterAndSpecialEpisodeStrings] = (366, 374),
                [StringBlock.ExplorerRanksNames] = (374, 387),
                [StringBlock.DefaultMenuStrings1] = (387, 434),
                [StringBlock.DefaultMenuStrings2] = (434, 490),
                [StringBlock.DebugStringsMainMenu] = (490, 502),
                [StringBlock.DefaultTeamNames] = (561, 567),
                [StringBlock.SaveDataStrings] = (567, 599),
                [StringBlock.PrizeTicketStrings] = (599, 606),
                [StringBlock.JobDebriefingRelatedStringsPrimary] = (606, 621),
                [StringBlock.JobDebriefingRelatedStringsSecondary] = (621, 682),
                [StringBlock.DungeonItemActionMenuStrings] = (682, 696),
                [StringBlock.GummiFeedback] = (696, 708),
                [StringBlock.DungeonItemPickupMenuStrings] = (711, 716),
                [StringBlock.StorageSpaceFullStrings] = (716, 726),
                [StringBlock.TreasureBagFullStrings] = (726, 735),
                [StringBlock.NewRecruitFullStrings] = (735, 748),
                [StringBlock.KangaskhanStorageFilterStrings] = (754, 765),
                [StringBlock.KangaskhanStorageStrings] = (781, 812),
                [StringBlock.KecleonMarketStrings] = (812, 878),
                [StringBlock.DuskullBankStrings] = (878, 903),
                [StringBlock.ChanseyDayCareStrings] = (905, 933),
                [StringBlock.CroagunkSwapShopStrings] = (938, 976),
                [StringBlock.XatuAppraisalStrings] = (976, 1000),
                [StringBlock.ElectivireLinkShopStrings] = (1000, 1040),
                [StringBlock.ChimechoAssemblyStrings] = (1040, 1066),
                [StringBlock.LuminousSpringStrings] = (1066, 1097),
                [StringBlock.DiaryStrings] = (1097, 1189),
                [StringBlock.LevelUpStrings] = (1189, 1201),
                [StringBlock.ExclusiveItemsStrings] = (1201, 1207),
                [StringBlock.SpecialEpisodeItemHandlingStrings] = (1207, 1244),
                [StringBlock.DemoDungeonStrings] = (1244, 1261),
                [StringBlock.SkyJukeboxMenuStrings] = (1261, 1277),
                [StringBlock.MusicTracks] = (1277, 1418),
                [StringBlock.PersonalityQuizQuestions] = (1418, 1485),
                [StringBlock.PersonalityQuizAnswers] = (1485, 1660),
                [StringBlock.PersonalityQuizResults] = (1660, 1708),
                [StringBlock.PersonalityQuizAura] = (1708, 1729),
                [StringBlock.PartnerSelectionStrings] = (1729, 1735),
                [StringBlock.NewGameWelcome] = (1735, 1736),
                [StringBlock.PersonalityQuizAuraFingerMove] = (1736, 1737),
                [StringBlock.PersonalityQuizDebugBreakdown] = (1737, 1741),
                [StringBlock.PersonalityQuizDebugColored] = (1741, 1751),
                [StringBlock.SentryDutyStrings] = (1751, 1782),
                [StringBlock.SentryDutyHints] = (1782, 2186),
                [StringBlock.DungeonItemUsageBasic] = (2186, 2218),
                [StringBlock.DungeonMenuStringsPrimary] = (2220, 2280),
                [StringBlock.DungeonStatusEffectStrings] = (2280, 2382),
                [StringBlock.DungeonMenuStringsDetails] = (2382, 2438),
                [StringBlock.DungeonMenuStringsSecondary] = (2438, 2506),
                [StringBlock.DungeonDefeatedDialogueStrings] = (2506, 2592),
                [StringBlock.DungeonClearedDialogueStrings] = (2592, 2613),
                [StringBlock.DungeonItemUsageBag] = (2613, 2624),
                [StringBlock.WeatherChangeFeedback] = (2628, 2636),
                [StringBlock.WeatherNames] = (2636, 2644),
                [StringBlock.FloorWideStatus] = (2644, 2674),
                [StringBlock.StoryMissionObjectives] = (2679, 2862),
                [StringBlock.MissionFailureFaintStrings] = (2862, 2878),
                [StringBlock.SpeedChangeFeedback] = (2878, 2883),
                [StringBlock.DungeonPotentialRecruitStrings] = (2883, 2887),
                [StringBlock.DungeonGummiFeedback] = (2887, 2896),
                [StringBlock.TrapsFeedbackPrimary] = (2897, 2921),
                [StringBlock.NothingAtFeetString] = (2921, 2922),
                [StringBlock.DungeonFriendRescueStrings] = (2922, 2933),
                [StringBlock.DungeonGeneralFeedback1] = (2933, 2965),
                [StringBlock.DungeonGeneralFeedback2] = (2965, 3068),
                [StringBlock.SomethingsStirringStrings] = (3068, 3076),
                [StringBlock.DungeonGeneralFeedback3] = (3076, 3190),
                [StringBlock.DungeonNewRecruitStrings] = (3190, 3201),
                [StringBlock.DungeonGeneralFeedback4] = (3201, 3206),
                [StringBlock.StatusEffectResolvedFeedback] = (3206, 3273),
                [StringBlock.StatusEffectApplyFeedback] = (3273, 3469),
                [StringBlock.PokemonStatsChangeFeedback1] = (3469, 3487),
                [StringBlock.StatusEffectProtectFeedback1] = (3487, 3506),
                [StringBlock.PPRecoverStrings] = (3506, 3508),
                [StringBlock.ConversionSketchStrings] = (3508, 3512),
                [StringBlock.StatusEffectProtectFeedback2] = (3512, 3525),
                [StringBlock.DungeonPokemonStatNames] = (3525, 3532),
                [StringBlock.PokemonStatsChangeFeedback2] = (3532, 3548),
                [StringBlock.DungeonGeneralFeedback5] = (3548, 3587),
                [StringBlock.MissionFeedback] = (3587, 3652),
                [StringBlock.DungeonGeneralFeedback6] = (3652, 3656),
                [StringBlock.KecleonDungeonShopStrings] = (3656, 3668),
                [StringBlock.AnchoredFeedback] = (3668, 3670),
                [StringBlock.TrapsFeedbackSecondary] = (3670, 3701),
                [StringBlock.DungeonGeneralFeedback7] = (3701, 3859),
                [StringBlock.MoveFeedbackPrimary] = (3859, 3863),
                [StringBlock.DungeonLevelUpDetailStrings] = (3863, 3888),
                [StringBlock.KirliaSecretBazaarStrings] = (3888, 3890),
                [StringBlock.GrabBagsShopStrings] = (3890, 3902),
                [StringBlock.ShedinjaShopStrings] = (3902, 3913),
                [StringBlock.MimeJrSpaStrings] = (3913, 3923),
                [StringBlock.SwalotsShopStrings] = (3923, 3933),
                [StringBlock.TeamTacticsMenuStrings] = (3933, 3937),
                [StringBlock.ItemBecameStickyString] = (3937, 3938),
                [StringBlock.DialogueLevelUp] = (3938, 4283),
                [StringBlock.DialogueWait] = (4283, 4628),
                [StringBlock.DialogueHealthy] = (4628, 5738),
                [StringBlock.DialogueHalfLife] = (5738, 6083),
                [StringBlock.DialoguePinch] = (6083, 6428),
                [StringBlock.DialogueGroundWait] = (6428, 6773),
                [StringBlock.ItemNames] = (6773, 8173),
                [StringBlock.MoveNames] = (8173, 8734),
                [StringBlock.PokemonNames] = (8734, 9334),
                [StringBlock.PokemonCategories] = (9334, 9934),
                [StringBlock.TacticsNames] = (9934, 9945),
                [StringBlock.TacticsDescriptions] = (9945, 9956),
                [StringBlock.IQSkillsNames] = (9956, 10025),
                [StringBlock.IQSkillsDescriptions] = (10025, 10094),
                [StringBlock.MoveTargetsStrings] = (10094, 10126),
                [StringBlock.AccuracyPowerStarsRatings] = (10126, 10143),
                [StringBlock.AlwaysHitNoDamageStrings] = (10143, 10145),
                [StringBlock.MoveDescriptions] = (10145, 10704),
                [StringBlock.ItemLongDescriptions] = (10704, 12104),
                [StringBlock.ItemShortDescriptions] = (12104, 13504),
                [StringBlock.TrapNames] = (13504, 13529),
                [StringBlock.TrapDescriptions] = (13529, 13554),
                [StringBlock.StatusNamesAndDescriptions] = (13554, 13760),
                [StringBlock.AuxiliaryMoveDescriptions] = (13760, 13770),
                [StringBlock.TypeNames] = (13770, 13789),
                [StringBlock.AbilityNames] = (13789, 13913),
                [StringBlock.AbilityDescriptions] = (13913, 14037),
                [StringBlock.WirelessConnectionStrings] = (14037, 14066),
                [StringBlock.FriendCodeStrings] = (14066, 14121),
                [StringBlock.EmailStrings] = (14121, 14169),
                [StringBlock.WiFiConnectionStrings] = (14169, 14214),
                [StringBlock.WonderMailSStrings] = (14214, 14261),
                [StringBlock.GameTradeStrings] = (14261, 14343),
                [StringBlock.MissionBoardStrings] = (14343, 14376),
                [StringBlock.SOSMailStrings] = (14376, 14560),
                [StringBlock.MissionTitleSetPhrases] = (14560, 14876),
                [StringBlock.MissionDescriptionSetPhrases] = (14876, 15389),
                [StringBlock.MissionDetailStrings] = (15389, 15415),
                [StringBlock.MissionObjectiveStrings] = (15415, 15431),
                [StringBlock.DebugStringsMission] = (15431, 15459),
                [StringBlock.DebugStringsSwitch] = (15459, 15491),
                [StringBlock.DebugStringsData] = (15491, 15497),
                [StringBlock.DebugStringsChecks] = (15497, 15505),
                [StringBlock.DebugStringsGeneral] = (15505, 15643),
                [StringBlock.DebugStringsManipulation] = (15643, 15648),
                [StringBlock.DebugStringsTesting] = (15648, 15707),
                [StringBlock.DebugStringsScripts] = (15707, 15736),
                [StringBlock.DebugStringsMenu] = (15736, 15971),
                [StringBlock.DebugStringsStatus] = (15971, 16051),
                [StringBlock.DebugStringsDungeon1] = (16051, 16076),
                [StringBlock.PortraitNames] = (16076, 16108),
                [StringBlock.DebugStringsDungeon2] = (16108, 16120),
                [StringBlock.DebugStringsPKMNStorage] = (16120, 16121),
                [StringBlock.DebugStringsMessage] = (16121, 16125),
                [StringBlock.DebugStringsTriggers] = (16125, 16143),
                [StringBlock.DebugStringsBulletin1] = (16143, 16157),
                [StringBlock.DebugStringsBulletin2] = (16157, 16277),
                [StringBlock.DebugStringsMail] = (16277, 16282),
                [StringBlock.DebugStringsName] = (16282, 16283),
                [StringBlock.DebugStringsParameters] = (16283, 16292),
                [StringBlock.DebugStringsCounter] = (16292, 16294),
                [StringBlock.GameAndDungeonHints] = (16294, 16360),
                [StringBlock.AdventureLogEntries] = (16360, 16434),
                [StringBlock.GroundMapNames] = (16434, 16564),
                [StringBlock.DungeonNamesMain] = (16564, 16820),
                [StringBlock.DungeonNamesSelection] = (16823, 17079),
                [StringBlock.DungeonNamesSetDungeonBanner] = (17082, 17338),
                [StringBlock.DungeonNamesBanner] = (17339, 17595),
                [StringBlock.StaffRoll1] = (17598, 17781),
                [StringBlock.SpecialMissionStrings] = (17781, 17793),
                [StringBlock.SuperHasbrelloAndBidoofFamily] = (17793, 17799),
                [StringBlock.SpindasJuiceBarStrings] = (17799, 17900),
                [StringBlock.RecycleShopStrings] = (17900, 17960),
                [StringBlock.StaffRoll2] = (17960, 18236),
                [StringBlock.StaffRoll3] = (18236, 18451),
                [StringBlock.NewPokemonNames] = (18451, 20499),
                [StringBlock.NewPokemonCategories] = (20499, 22547),
            },
            [Region.Europe] = new Dictionary<StringBlock, (int Begin, int End)>
            {
                [StringBlock.FriendRescueSetPhrases] = (0, 252),
                [StringBlock.FriendRescueMessageInputStrings] = (252, 311),
                [StringBlock.DebugStringsGameInit] = (311, 361),
                [StringBlock.UtilStrings] = (361, 366),
                [StringBlock.ChapterAndSpecialEpisodeStrings] = (366, 374),
                [StringBlock.ExplorerRanksNames] = (374, 387),
                [StringBlock.DefaultMenuStrings1] = (387, 434),
                [StringBlock.DefaultMenuStrings2] = (434, 490),
                [StringBlock.DebugStringsMainMenu] = (490, 502),
                [StringBlock.DefaultTeamNames] = (561, 567),
                [StringBlock.SaveDataStrings] = (567, 599),
                [StringBlock.PrizeTicketStrings] = (599, 606),
                [StringBlock.JobDebriefingRelatedStringsPrimary] = (606, 621),
                [StringBlock.JobDebriefingRelatedStringsSecondary] = (621, 682),
                [StringBlock.DungeonItemActionMenuStrings] = (682, 696),
                [StringBlock.GummiFeedback] = (696, 708),
                [StringBlock.DungeonItemPickupMenuStrings] = (711, 716),
                [StringBlock.StorageSpaceFullStrings] = (716, 726),
                [StringBlock.TreasureBagFullStrings] = (726, 735),
                [StringBlock.NewRecruitFullStrings] = (735, 748),
                [StringBlock.KangaskhanStorageFilterStrings] = (754, 765),
                [StringBlock.KangaskhanStorageStrings] = (781, 812),
                [StringBlock.KecleonMarketStrings] = (812, 878),
                [StringBlock.DuskullBankStrings] = (878, 903),
                [StringBlock.ChanseyDayCareStrings] = (905, 933),
                [StringBlock.CroagunkSwapShopStrings] = (938, 976),
                [StringBlock.XatuAppraisalStrings] = (976, 1000),
                [StringBlock.ElectivireLinkShopStrings] = (1000, 1040),
                [StringBlock.ChimechoAssemblyStrings] = (1040, 1068),
                [StringBlock.LuminousSpringStrings] = (1068, 1097),
                [StringBlock.DiaryStrings] = (1097, 1189),
                [StringBlock.LevelUpStrings] = (1189, 1201),
                [StringBlock.ExclusiveItemsStrings] = (1201, 1207),
                [StringBlock.SpecialEpisodeItemHandlingStrings] = (1207, 1244),
                [StringBlock.DemoDungeonStrings] = (1244, 1261),
                [StringBlock.SkyJukeboxMenuStrings] = (1261, 1277),
                [StringBlock.MusicTracks] = (1277, 1418),
                [StringBlock.PersonalityQuizQuestions] = (1418, 1485),
                [StringBlock.PersonalityQuizAnswers] = (1485, 1660),
                [StringBlock.PersonalityQuizResults] = (1660, 1708),
                [StringBlock.PersonalityQuizAura] = (1708, 1729),
                [StringBlock.PartnerSelectionStrings] = (1729, 1735),
                [StringBlock.NewGameWelcome] = (1735, 1736),
                [StringBlock.PersonalityQuizAuraFingerMove] = (1736, 1737),
                [StringBlock.PersonalityQuizDebugBreakdown] = (1737, 1741),
                [StringBlock.PersonalityQuizDebugColored] = (1741, 1751),
                [StringBlock.SentryDutyStrings] = (1751, 1782),
                [StringBlock.SentryDutyHints] = (1782, 2186),
                [StringBlock.DungeonItemUsageBasic] = (2186, 2218),
                [StringBlock.DungeonMenuStringsPrimary] = (2220, 2280),
                [StringBlock.DungeonStatusEffectStrings] = (2280, 2382),
                [StringBlock.DungeonMenuStringsDetails] = (2382, 2438),
                [StringBlock.DungeonMenuStringsSecondary] = (2438, 2506),
                [StringBlock.DungeonDefeatedDialogueStrings] = (2506, 2592),
                [StringBlock.DungeonClearedDialogueStrings] = (2592, 2613),
                [StringBlock.DungeonItemUsageBag] = (2613, 2624),
                [StringBlock.WeatherChangeFeedback] = (2628, 2636),
                [StringBlock.WeatherNames] = (2636, 2644),
                [StringBlock.FloorWideStatus] = (2644, 2674),
                [StringBlock.StoryMissionObjectives] = (2679, 2862),
                [StringBlock.MissionFailureFaintStrings] = (2862, 2878),
                [StringBlock.SpeedChangeFeedback] = (2878, 2883),
                [StringBlock.DungeonPotentialRecruitStrings] = (2883, 2887),
                [StringBlock.DungeonGummiFeedback] = (2887, 2896),
                [StringBlock.TrapsFeedbackPrimary] = (2897, 2921),
                [StringBlock.NothingAtFeetString] = (2921, 2922),
                [StringBlock.DungeonFriendRescueStrings] = (2922, 2933),
                [StringBlock.DungeonGeneralFeedback1] = (2933, 2965),
                [StringBlock.DungeonGeneralFeedback2] = (2965, 3068),
                [StringBlock.SomethingsStirringStrings] = (3068, 3076),
                [StringBlock.DungeonGeneralFeedback3] = (3076, 3190),
                [StringBlock.DungeonNewRecruitStrings] = (3190, 3201),
                [StringBlock.DungeonGeneralFeedback4] = (3201, 3206),
                [StringBlock.StatusEffectResolvedFeedback] = (3206, 3273),
                [StringBlock.StatusEffectApplyFeedback] = (3273, 3469),
                [StringBlock.PokemonStatsChangeFeedback1] = (3469, 3487),
                [StringBlock.StatusEffectProtectFeedback1] = (3487, 3506),
                [StringBlock.PPRecoverStrings] = (3506, 3508),
                [StringBlock.ConversionSketchStrings] = (3508, 3512),
                [StringBlock.StatusEffectProtectFeedback2] = (3512, 3525),
                [StringBlock.DungeonPokemonStatNames] = (3525, 3532),
                [StringBlock.PokemonStatsChangeFeedback2] = (3532, 3548),
                [StringBlock.DungeonGeneralFeedback5] = (3548, 3587),
                [StringBlock.MissionFeedback] = (3587, 3652),
                [StringBlock.DungeonGeneralFeedback6] = (3652, 3656),
                [StringBlock.KecleonDungeonShopStrings] = (3656, 3668),
                [StringBlock.AnchoredFeedback] = (3668, 3670),
                [StringBlock.TrapsFeedbackSecondary] = (3670, 3701),
                [StringBlock.DungeonGeneralFeedback7] = (3701, 3859),
                [StringBlock.MoveFeedbackPrimary] = (3859, 3863),
                [StringBlock.DungeonLevelUpDetailStrings] = (3863, 3888),
                [StringBlock.KirliaSecretBazaarStrings] = (3888, 3890),
                [StringBlock.GrabBagsShopStrings] = (3890, 3902),
                [StringBlock.ShedinjaShopStrings] = (3902, 3913),
                [StringBlock.MimeJrSpaStrings] = (3913, 3923),
                [StringBlock.SwalotsShopStrings] = (3923, 3933),
                [StringBlock.TeamTacticsMenuStrings] = (3933, 3937),
                [StringBlock.ItemBecameStickyString] = (3937, 3938),
                [StringBlock.DialogueLevelUp] = (3940, 4285),
                [StringBlock.DialogueWait] = (4285, 4630),
                [StringBlock.DialogueHealthy] = (4630, 5740),
                [StringBlock.DialogueHalfLife] = (5740, 6085),
                [StringBlock.DialoguePinch] = (6085, 6430),
                [StringBlock.DialogueGroundWait] = (6430, 6775),
                [StringBlock.ItemNames] = (6775, 8175),
                [StringBlock.MoveNames] = (8175, 8736),
                [StringBlock.PokemonNames] = (8736, 9336),
                [StringBlock.PokemonCategories] = (9336, 9936),
                [StringBlock.TacticsNames] = (9936, 9947),
                [StringBlock.TacticsDescriptions] = (9947, 9958),
                [StringBlock.IQSkillsNames] = (9958, 10027),
                [StringBlock.IQSkillsDescriptions] = (10027, 10096),
                [StringBlock.MoveTargetsStrings] = (10096, 10128),
                [StringBlock.AccuracyPowerStarsRatings] = (10128, 10145),
                [StringBlock.AlwaysHitNoDamageStrings] = (10145, 10147),
                [StringBlock.MoveDescriptions] = (10147, 10706),
                [StringBlock.ItemLongDescriptions] = (10706, 12106),
                [StringBlock.ItemShortDescriptions] = (12106, 13506),
                [StringBlock.TrapNames] = (13506, 13531),
                [StringBlock.TrapDescriptions] = (13531, 13556),
                [StringBlock.StatusNamesAndDescriptions] = (13556, 13762),
                [StringBlock.AuxiliaryMoveDescriptions] = (13762, 13772),
                [StringBlock.TypeNames] = (13772, 13791),
                [StringBlock.AbilityNames] = (13791, 13915),
                [StringBlock.AbilityDescriptions] = (13915, 14039),
                [StringBlock.WirelessConnectionStrings] = (14039, 14068),
                [StringBlock.FriendCodeStrings] = (14068, 14123),
                [StringBlock.EmailStrings] = (14123, 14171),
                [StringBlock.WiFiConnectionStrings] = (14171, 14216),
                [StringBlock.WonderMailSStrings] = (14216, 14263),
                [StringBlock.GameTradeStrings] = (14263, 14345),
                [StringBlock.MissionBoardStrings] = (14345, 14378),
                [StringBlock.SOSMailStrings] = (14378, 14562),
                [StringBlock.MissionTitleSetPhrases] = (14562, 14878),
                [StringBlock.MissionDescriptionSetPhrases] = (14878, 15391),
                [StringBlock.MissionDetailStrings] = (15391, 15417),
                [StringBlock.MissionObjectiveStrings] = (15417, 15433),
                [StringBlock.DebugStringsMission] = (15433, 15461),
                [StringBlock.DebugStringsSwitch] = (15461, 15493),
                [StringBlock.DebugStringsData] = (15493, 15499),
                [StringBlock.DebugStringsChecks] = (15499, 15507),
                [StringBlock.DebugStringsGeneral] = (15507, 15645),
                [StringBlock.DebugStringsManipulation] = (15645, 15650),
                [StringBlock.DebugStringsTesting] = (15650, 15709),
                [StringBlock.DebugStringsScripts] = (15709, 15738),
                [StringBlock.DebugStringsMenu] = (15738, 15973),
                [StringBlock.DebugStringsStatus] = (15973, 16053),
                [StringBlock.DebugStringsDungeon1] = (16053, 16078),
                [StringBlock.PortraitNames] = (16078, 16110),
                [StringBlock.DebugStringsDungeon2] = (16110, 16122),
                [StringBlock.DebugStringsPKMNStorage] = (16122, 16123),
                [StringBlock.DebugStringsMessage] = (16123, 16127),
                [StringBlock.DebugStringsTriggers] = (16127, 16145),
                [StringBlock.DebugStringsBulletin1] = (16145, 16159),
                [StringBlock.DebugStringsBulletin2] = (16159, 16279),
                [StringBlock.DebugStringsMail] = (16279, 16284),
                [StringBlock.DebugStringsName] = (16284, 16285),
                [StringBlock.DebugStringsParameters] = (16285, 16294),
                [StringBlock.DebugStringsCounter] = (16294, 16296),
                [StringBlock.GameAndDungeonHints] = (16296, 16362),
                [StringBlock.AdventureLogEntries] = (16362, 16436),
                [StringBlock.GroundMapNames] = (16436, 16566),
                [StringBlock.DungeonNamesMain] = (16566, 16822),
                [StringBlock.DungeonNamesSelection] = (16825, 17081),
                [StringBlock.DungeonNamesSetDungeonBanner] = (17084, 17340),
                [StringBlock.DungeonNamesBanner] = (17341, 17597),
                [StringBlock.StaffRoll1] = (17600, 17812),
                [StringBlock.SpecialMissionStrings] = (17812, 17824),
                [StringBlock.SuperHasbrelloAndBidoofFamily] = (17824, 17830),
                [StringBlock.SpindasJuiceBarStrings] = (17830, 17931),
                [StringBlock.RecycleShopStrings] = (17931, 17991),
                [StringBlock.StaffRoll2] = (17991, 18267),
                [StringBlock.StaffRoll3] = (18267, 18482),
                [StringBlock.NewPokemonNames] = (18482, 20530),
                [StringBlock.NewPokemonCategories] = (20530, 22578),
            },
            [Region.Japan] = new Dictionary<StringBlock, (int Begin, int End)>
            {
                [StringBlock.DebugStringsGameInit] = (0, 50),
                [StringBlock.UtilStrings] = (50, 55),
                [StringBlock.ChapterAndSpecialEpisodeStrings] = (55, 63),
                [StringBlock.GroundMapNames] = (63, 193),
                [StringBlock.DungeonNamesMain] = (193, 449),
                [StringBlock.DungeonNamesSelection] = (452, 708),
                [StringBlock.StoryMissionObjectives] = (711, 894),
                [StringBlock.ExplorerRanksNames] = (894, 907),
                [StringBlock.DefaultMenuStrings1] = (907, 954),
                [StringBlock.DebugStringsSwitch] = (954, 986),
                [StringBlock.DefaultMenuStrings2] = (986, 1042),
                [StringBlock.DebugStringsMainMenu] = (1042, 1054),
                [StringBlock.DebugStringsGeneral] = (1080, 1218),
                [StringBlock.DefaultTeamNames] = (1218, 1224),
                [StringBlock.SaveDataStrings] = (1224, 1256),
                [StringBlock.DebugStringsData] = (1256, 1262),
                [StringBlock.EnterDungeonStrings] = (1262, 1265),
                [StringBlock.PrizeTicketStrings] = (1265, 1272),
                [StringBlock.SuperHasbrelloAndBidoofFamily] = (1272, 1278),
                [StringBlock.JobDebriefingRelatedStringsPrimary] = (1278, 1293),
                [StringBlock.DebugStringsManipulation] = (1293, 1298),
                [StringBlock.SpecialEpisodeItemHandlingStrings] = (1298, 1335),
                [StringBlock.SkyJukeboxMenuStrings] = (1335, 1351),
                [StringBlock.MusicTracks] = (1351, 1492),
                [StringBlock.DebugStringsTesting] = (1492, 1551),
                [StringBlock.DebugStringsScripts] = (1551, 1580),
                [StringBlock.DebugStringsCounter] = (1580, 1582),
                [StringBlock.MissionFailureFaintStrings] = (1584, 1600),
                [StringBlock.SpeedChangeFeedback] = (1600, 1605),
                [StringBlock.DungeonPotentialRecruitStrings] = (1605, 1609),
                [StringBlock.DungeonGummiFeedback] = (1609, 1618),
                [StringBlock.TrapsFeedbackPrimary] = (1619, 1643),
                [StringBlock.DungeonNamesBanner] = (1643, 1899),
                [StringBlock.DungeonNamesSetDungeonBanner] = (1902, 2158),
                [StringBlock.NothingAtFeetString] = (2159, 2160),
                [StringBlock.DungeonItemUsageBag] = (2160, 2171),
                [StringBlock.DungeonFriendRescueStrings] = (2171, 2182),
                [StringBlock.DungeonGeneralFeedback1] = (2182, 2215),
                [StringBlock.KirliaSecretBazaarStrings] = (2215, 2217),
                [StringBlock.GrabBagsShopStrings] = (2217, 2229),
                [StringBlock.ShedinjaShopStrings] = (2229, 2240),
                [StringBlock.MimeJrSpaStrings] = (2240, 2250),
                [StringBlock.SwalotsShopStrings] = (2250, 2260),
                [StringBlock.DungeonGeneralFeedback2] = (2260, 2363),
                [StringBlock.SomethingsStirringStrings] = (2363, 2371),
                [StringBlock.DungeonGeneralFeedback3] = (2371, 2485),
                [StringBlock.ItemBecameStickyString] = (2485, 2486),
                [StringBlock.DungeonNewRecruitStrings] = (2486, 2497),
                [StringBlock.DungeonGeneralFeedback4] = (2497, 2502),
                [StringBlock.StatusEffectResolvedFeedback] = (2502, 2569),
                [StringBlock.StatusEffectApplyFeedback] = (2569, 2765),
                [StringBlock.PokemonStatsChangeFeedback1] = (2765, 2783),
                [StringBlock.StatusEffectProtectFeedback1] = (2783, 2802),
                [StringBlock.PPRecoverStrings] = (2802, 2804),
                [StringBlock.ConversionSketchStrings] = (2804, 2808),
                [StringBlock.StatusEffectProtectFeedback2] = (2808, 2821),
                [StringBlock.DungeonPokemonStatNames] = (2821, 2828),
                [StringBlock.PokemonStatsChangeFeedback2] = (2828, 2844),
                [StringBlock.DungeonGeneralFeedback5] = (2844, 2884),
                [StringBlock.MissionFeedback] = (2884, 2949),
                [StringBlock.DungeonGeneralFeedback6] = (2949, 2953),
                [StringBlock.KecleonDungeonShopStrings] = (2954, 2966),
                [StringBlock.AnchoredFeedback] = (2966, 2968),
                [StringBlock.TrapsFeedbackSecondary] = (2968, 2999),
                [StringBlock.DungeonGeneralFeedback7] = (2999, 3157),
                [StringBlock.WeatherChangeFeedback] = (3157, 3165),
                [StringBlock.DebugStringsMenu] = (3165, 3394),
                [StringBlock.DebugStringsStatus] = (3394, 3474),
                [StringBlock.ItemNames] = (3474, 4874),
                [StringBlock.MoveNames] = (4874, 5435),
                [StringBlock.MoveFeedbackPrimary] = (5435, 5439),
                [StringBlock.DebugStringsDungeon1] = (5440, 5465),
                [StringBlock.PortraitNames] = (5465, 5497),
                [StringBlock.DebugStringsDungeon2] = (5497, 5509),
                [StringBlock.TeamTacticsMenuStrings] = (5514, 5518),
                [StringBlock.DebugStringsPKMNStorage] = (5518, 5519),
                [StringBlock.PokemonNames] = (5519, 6119),
                [StringBlock.EnglishPokemonNames] = (6119, 6719),
                [StringBlock.PokemonCategories] = (6719, 7319),
                [StringBlock.DemoDungeonStrings] = (7319, 7336),
                [StringBlock.RecycleShopStrings] = (7336, 7396),
                [StringBlock.DungeonItemUsageBasic] = (7396, 7428),
                [StringBlock.DungeonMenuStringsPrimary] = (7428, 7488),
                [StringBlock.ItemShortDescriptions] = (7488, 8888),
                [StringBlock.DungeonStatusEffectStrings] = (8888, 8990),
                [StringBlock.DungeonMenuStringsDetails] = (8990, 9046),
                [StringBlock.DungeonMenuStringsSecondary] = (9046, 9114),
                [StringBlock.KangaskhanStorageFilterStrings] = (9114, 9125),
                [StringBlock.DungeonDefeatedDialogueStrings] = (9141, 9227),
                [StringBlock.DungeonClearedDialogueStrings] = (9227, 9248),
                [StringBlock.JobDebriefingRelatedStringsSecondary] = (9281, 9342),
                [StringBlock.DungeonLevelUpDetailStrings] = (9342, 9367),
                [StringBlock.DialogueHealthy] = (9367, 10477),
                [StringBlock.DialogueHalfLife] = (10477, 10822),
                [StringBlock.DialoguePinch] = (10822, 11167),
                [StringBlock.DialogueLevelUp] = (11167, 11512),
                [StringBlock.DialogueWait] = (11512, 11857),
                [StringBlock.DialogueGroundWait] = (11857, 12202),
                [StringBlock.TreasureBagFullStrings] = (12202, 12211),
                [StringBlock.NewRecruitFullStrings] = (12211, 12224),
                [StringBlock.StorageSpaceFullStrings] = (12224, 12234),
                [StringBlock.DungeonItemActionMenuStrings] = (12234, 12248),
                [StringBlock.GummiFeedback] = (12248, 12260),
                [StringBlock.DungeonItemPickupMenuStrings] = (12263, 12268),
                [StringBlock.DebugStringsMessage] = (12274, 12278),
                [StringBlock.StaffRoll1] = (12278, 12422),
                [StringBlock.PersonalityQuizQuestions] = (12422, 12489),
                [StringBlock.PersonalityQuizAnswers] = (12489, 12664),
                [StringBlock.PersonalityQuizResults] = (12664, 12712),
                [StringBlock.PersonalityQuizAura] = (12712, 12733),
                [StringBlock.PartnerSelectionStrings] = (12733, 12739),
                [StringBlock.NewGameWelcome] = (12739, 12740),
                [StringBlock.PersonalityQuizAuraFingerMove] = (12740, 12741),
                [StringBlock.PersonalityQuizDebugBreakdown] = (12741, 12745),
                [StringBlock.FriendRescueMessageInputStrings] = (12745, 15602),
                [StringBlock.DebugStringsChecks] = (12777, 12785),
                [StringBlock.KecleonMarketStrings] = (12785, 12851),
                [StringBlock.DuskullBankStrings] = (12851, 12876),
                [StringBlock.KangaskhanStorageStrings] = (12876, 12907),
                [StringBlock.ChanseyDayCareStrings] = (12909, 12937),
                [StringBlock.CroagunkSwapShopStrings] = (12937, 12975),
                [StringBlock.XatuAppraisalStrings] = (12980, 13004),
                [StringBlock.LuminousSpringStrings] = (13004, 13033),
                [StringBlock.DebugStringsTriggers] = (13033, 13051),
                [StringBlock.DiaryStrings] = (13051, 13143),
                [StringBlock.WirelessConnectionStrings] = (13143, 13172),
                [StringBlock.FriendCodeStrings] = (13172, 13227),
                [StringBlock.EmailStrings] = (13227, 13275),
                [StringBlock.WiFiConnectionStrings] = (13275, 13320),
                [StringBlock.WonderMailSStrings] = (13320, 13367),
                [StringBlock.DebugStringsBulletin1] = (13367, 13381),
                [StringBlock.MissionBoardStrings] = (13381, 13414),
                [StringBlock.SOSMailStrings] = (13414, 13598),
                [StringBlock.MissionTitleSetPhrases] = (13598, 13914),
                [StringBlock.MissionDescriptionSetPhrases] = (13914, 14427),
                [StringBlock.MissionDetailStrings] = (14427, 14453),
                [StringBlock.MissionObjectiveStrings] = (14453, 14469),
                [StringBlock.DebugStringsMission] = (14469, 14497),
                [StringBlock.DebugStringsBulletin2] = (14497, 14617),
                [StringBlock.GameTradeStrings] = (14617, 14699),
                [StringBlock.SpindasJuiceBarStrings] = (14699, 14800),
                [StringBlock.DebugStringsParameters] = (14800, 14809),
                [StringBlock.ExclusiveItemsStrings] = (14809, 14815),
                [StringBlock.StaffRoll3] = (14815, 15030),
                [StringBlock.StaffRoll2] = (15030, 15306),
                [StringBlock.LevelUpStrings] = (15306, 15318),
                [StringBlock.DebugStringsMail] = (15318, 15323),
                [StringBlock.FriendRescueSetPhrases] = (15323, 15575),
                [StringBlock.ChimechoAssemblyStrings] = (15602, 15630),
                [StringBlock.ElectivireLinkShopStrings] = (15630, 15670),
                [StringBlock.PersonalityQuizDebugColored] = (15670, 15680),
                [StringBlock.SentryDutyStrings] = (15680, 15711),
                [StringBlock.SentryDutyHints] = (15711, 16115),
                [StringBlock.DebugStringsName] = (16115, 16116),
                [StringBlock.WeatherNames] = (16116, 16124),
                [StringBlock.TacticsNames] = (16124, 16135),
                [StringBlock.TacticsDescriptions] = (16135, 16146),
                [StringBlock.IQSkillsNames] = (16146, 16215),
                [StringBlock.IQSkillsDescriptions] = (16215, 16284),
                [StringBlock.AlwaysHitNoDamageStrings] = (16284, 16286),
                [StringBlock.MoveDescriptions] = (16286, 16845),
                [StringBlock.ItemLongDescriptions] = (16845, 18245),
                [StringBlock.TrapNames] = (18245, 18270),
                [StringBlock.TrapDescriptions] = (18270, 18295),
                [StringBlock.StatusNamesAndDescriptions] = (18295, 18501),
                [StringBlock.AuxiliaryMoveDescriptions] = (18501, 18511),
                [StringBlock.FloorWideStatus] = (18511, 18541),
                [StringBlock.TypeNames] = (18541, 18560),
                [StringBlock.AbilityNames] = (18560, 18684),
                [StringBlock.AbilityDescriptions] = (18684, 18808),
                [StringBlock.MoveTargetsStrings] = (18808, 18840),
                [StringBlock.AccuracyPowerStarsRatings] = (18840, 18857),
                [StringBlock.GameAndDungeonHints] = (18857, 18923),
                [StringBlock.AdventureLogEntries] = (18923, 18997),
                [StringBlock.SpecialMissionStrings] = (18997, 19009),
            },
        };

        public (int Begin, int End) GetStringBlockRange(StringBlock block)
        {
            return GetStringBlockRange(block, FileRegion);
        }

        public (int Begin, int End) GetStringBlockRange(StringBlock block, Region region)
        {
            if (block == StringBlock.LocationNames)
            {
                return region == Region.Europe ? (16566, Items.Count) : (16564, Items.Count);
            }

            var effectiveRegion = region == Region.Unknown ? Region.US : region;
            if (StringBlockRanges.TryGetValue(effectiveRegion, out var map) && map.TryGetValue(block, out var range))
            {
                return range;
            }

            if (effectiveRegion != Region.US && StringBlockRanges[Region.US].TryGetValue(block, out var fallback))
            {
                return fallback;
            }

            throw new ArgumentOutOfRangeException(nameof(block), block, null);
        }

        public IReadOnlyList<(StringBlock Block, int Begin, int End)> GetAllStringBlocks(Region? region = null)
        {
            var effectiveRegion = (region ?? FileRegion) switch
            {
                Region.Europe => Region.Europe,
                Region.Japan => Region.Japan,
                _ => Region.US
            };

            return StringBlockRanges[effectiveRegion]
                .Select(kvp => (Block: kvp.Key, kvp.Value.Begin, kvp.Value.End))
                .OrderBy(x => x.Begin)
                .ThenBy(x => x.End)
                .ToList();
        }

        public string GetPokemonName(int pokemonId)
        {
            return FileRegion == Region.US ? Items[8734 + pokemonId] : Items[8736 + pokemonId];
        }

        public string GetPokemonCategory(int pokemonId)
        {
            return FileRegion == Region.US ? Items[9334 + pokemonId] : Items[9336 + pokemonId];
        }

        public string GetItemName(int itemId)
        {
            return FileRegion == Region.US ? Items[6773 + itemId] : Items[6775 + itemId];
        }

        public string GetItemLongDescription(int itemId)
        {
            return FileRegion == Region.US ? Items[10704 + itemId] : Items[10706 + itemId];
        }

        public string GetItemShortDescription(int itemId)
        {
            return FileRegion == Region.US ? Items[12104 + itemId] : Items[12106 + itemId];
        }

        public string GetLocationName(int locationId)
        {
            return FileRegion == Region.US ? Items[16564 + locationId] : Items[16566 + locationId];
        }

        public string GetMoveName(int moveId)
        {
            return FileRegion == Region.US ? Items[8173 + moveId] : Items[8175 + moveId];
        }

        public string GetMoveDescription(int moveId)
        {
            return FileRegion == Region.US ? Items[10145 + moveId] : Items[10147 + moveId];
        }

        public string GetTypeName(int typeId)
        {
            return FileRegion == Region.US ? Items[13770 + typeId] : Items[13772 + typeId];
        }

        public string GetAbilityName(int abilityId)
        {
            return FileRegion == Region.US ? Items[13789 + abilityId] : Items[13791 + abilityId];
        }

        public string GetAbilityDescription(int abilityId)
        {
            return FileRegion == Region.US ? Items[13913 + abilityId] : Items[13915 + abilityId];
        }

        public string GetPortraitName(int portraitId)
        {
            return FileRegion == Region.US ? Items[16076 + portraitId] : Items[16078 + portraitId];
        }

        public void UpdatePersonalityTestResult(int resultIndex, int pokemonId)
        {
            var r = new Regex(@"(\[CS\:K\])(.*)(\[CR\])");
            if (pokemonId > 600)
            {
                pokemonId -= 600;
            }
            Items[resultIndex] = r.Replace(Items[resultIndex], "[CS:K]" + GetPokemonName(pokemonId) + "[CR]");
        }
    }
}
