using SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster
{
    public static class MonsterXmlExporter
    {
        public static string ExportXml(
            string gameVersion,
            MonsterMDFile monsterMd,
            bool expandPokeList,
            int numEntities,
            IReadOnlyDictionary<string, LanguageString> languages,
            MLevel? mLevel,
            WazaP? wazaPEos,
            WazaP? wazaPEot,
            Kao? kao,
            TblTalk? tblTalk,
            Overlay11MonsterGroundIdleAnim? idleAnims,
            MonsterXmlExportOptions options)
        {
            var doc = BuildDocument(
                gameVersion, monsterMd, expandPokeList, numEntities,
                languages, mLevel, wazaPEos, wazaPEot, kao, tblTalk, idleAnims, options);

            var serializer = new XmlSerializer(typeof(MonsterXmlDocument));
            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add(string.Empty, string.Empty);

            using var sw = new StringWriter();
            using var xw = XmlWriter.Create(sw, new XmlWriterSettings { Indent = true });
            serializer.Serialize(xw, doc, namespaces);
            return sw.ToString();
        }

        public static MonsterXmlDocument BuildDocument(
            string gameVersion,
            MonsterMDFile monsterMd,
            bool expandPokeList,
            int numEntities,
            IReadOnlyDictionary<string, LanguageString> languages,
            MLevel? mLevel,
            WazaP? wazaPEos,
            WazaP? wazaPEot,
            Kao? kao,
            TblTalk? tblTalk,
            Overlay11MonsterGroundIdleAnim? idleAnims,
            MonsterXmlExportOptions options)
        {
            var doc = new MonsterXmlDocument { GameVersion = gameVersion };

            int maxIndex = expandPokeList ? monsterMd.Entries.Count : Math.Min(numEntities, monsterMd.Entries.Count);
            for (int i = 0; i < maxIndex; i++)
            {
                var xmlEntry = new MonsterXmlEntry { MdIndex = i };

                if (options.IncludeNames && languages.Count > 0)
                {
                    var strings = new MonsterXmlStrings();
                    foreach (var (langName, langStr) in languages)
                    {
                        var namesRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonNames);
                        var catsRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonCategories);
                        string name = namesRange.Begin + i < langStr.Items.Count ? langStr.Items[namesRange.Begin + i] : string.Empty;
                        string category = catsRange.Begin + i < langStr.Items.Count ? langStr.Items[catsRange.Begin + i] : string.Empty;
                        strings.Languages[langName] = (name, category);
                    }
                    xmlEntry.Strings = strings;
                }

                var formIndices = new List<int> { i };
                if (!expandPokeList && i + numEntities < monsterMd.Entries.Count)
                {
                    formIndices.Add(i + numEntities);
                }

                foreach (int mdIdx in formIndices)
                {
                    var e = monsterMd.Entries[mdIdx];
                    xmlEntry.GenderedEntities.Add(new MonsterXmlGenderedEntity
                    {
                        PokeID = e.EntityID,
                        Unk31 = e.Unk_02,
                        PokedexNumber = e.DexNumber,
                        MovementSpeed = e.BaseMovementSpeed,
                        SpriteIndex = e.SpriteIndex,
                        Gender = (byte)e.Gender,
                        BodySize = e.BodySize,
                        PrimaryType = e.MainType,
                        SecondaryType = e.AltType,
                        MovementType = (byte)e.MovementType,
                        IQGroup = e.IqGroup,
                        PrimaryAbility = e.Ability1,
                        SecondaryAbility = e.Ability2,
                        ExpYield = e.ExpYield,
                        RecruitRate1 = e.RecruitRate,
                        RecruitRate2 = e.RecruitRate2,
                        Weight = e.Weight,
                        Size = e.Size,
                        Unk17 = e.Unk17,
                        Unk18 = e.Unk18,
                        ShadowSize = (sbyte)e.ShadowSize,
                        AsleepChance = e.ChanceSpawnAsleep,
                        HpRegen = e.HpRegeneration,
                        Unk21h = e.SpawnThreshold,
                        BasePokemonIndex = e.BaseFormIndex,
                        Unk27 = e.Unk27,
                        Unk28 = e.Unk28,
                        Unk29 = e.Unk29,
                        Unk30 = e.Unk30,
                        Personality = tblTalk != null && mdIdx < tblTalk.MonsterPersonalities.Count
                            ? tblTalk.MonsterPersonalities[mdIdx]
                            : null,
                        IdleAnim = idleAnims != null && mdIdx < idleAnims.Entries.Count
                            ? (byte)idleAnims.Entries[mdIdx]
                            : null,
                        EvolutionReq = new MonsterXmlEvolutionReq
                        {
                            PreEvoIndex = e.EvolveFrom,
                            Method = (ushort)e.EvolveMethod,
                            Param1 = e.EvolveParam,
                            Param2 = (ushort)e.EvolveItem
                        },
                        BaseStats = new MonsterXmlBaseStats
                        {
                            HP = e.BaseHP,
                            Attack = e.BaseATK,
                            SpAttack = e.BaseSPATK,
                            Defense = e.BaseDEF,
                            SpDefense = e.BaseSPDEF
                        },
                        ExclusiveItems = [e.ExclusiveItem1, e.ExclusiveItem2, e.ExclusiveItem3, e.ExclusiveItem4],
                        Bitfield = new MonsterXmlBitfield
                        {
                            Unk0 = e.Bitfield1_0,
                            Unk1 = e.Bitfield1_1,
                            Unk2 = e.Bitfield1_2,
                            Unk3 = e.Bitfield1_3,
                            CanMove = e.CanMove,
                            Unk5 = e.Bitfield1_5,
                            CanEvolve = e.CanEvolve,
                            ItemRequiredForSpawning = e.ItemRequiredForSpawning
                        }
                    });
                }

                if (options.IncludeMovesetEos && wazaPEos != null)
                {
                    foreach (int mdIdx in formIndices)
                    {
                        if (mdIdx < wazaPEos.PokemonLearnsets.Count)
                        {
                            xmlEntry.Movesets.Add(CreateMoveset(wazaPEos.PokemonLearnsets[mdIdx]));
                        }
                    }
                }

                if (options.IncludeMovesetEotEod && wazaPEot != null)
                {
                    foreach (int mdIdx in formIndices)
                    {
                        if (mdIdx < wazaPEot.PokemonLearnsets.Count)
                        {
                            xmlEntry.MovesetsEoT.Add(CreateMoveset(wazaPEot.PokemonLearnsets[mdIdx]));
                        }
                    }
                }

                if (options.IncludeStatGrowth && mLevel != null && i > 0 && i - 1 < mLevel.Entries.Count)
                {
                    xmlEntry.StatsGrowth = mLevel.Entries[i - 1].Levels.Select(lvl => new MonsterXmlLevelGrowth
                    {
                        RequiredExp = lvl.ExperienceRequired,
                        HP = lvl.HpGrowth,
                        Attack = lvl.AttackGrowth,
                        SpAttack = lvl.SpecialAttackGrowth,
                        Defense = lvl.DefenseGrowth,
                        SpDefense = lvl.SpecialDefenseGrowth
                    }).ToList();
                }

                if (options.IncludePortraits && kao != null && i > 0)
                {
                    TryAddPortraits(xmlEntry.Portraits, kao, i - 1);
                    if (!expandPokeList)
                    {
                        TryAddPortraits(xmlEntry.Portraits, kao, numEntities + (i - 1));
                    }
                }

                doc.Entries.Add(xmlEntry);
            }

            return doc;
        }

        private static MonsterXmlMoveset CreateMoveset(WazaP.PokemonMoves ls) => new()
        {
            LevelUpMoves = ls.LevelUpMoves.Select(m => new MonsterXmlLearn { Level = m.Item1, MoveID = m.Item2 }).ToList(),
            EggMoves = ls.EggMoves.ToList(),
            HmTmMoves = ls.TMMoves.ToList()
        };

        private static void TryAddPortraits(List<MonsterXmlPortraits> target, Kao kao, int kaoIdx)
        {
            if (kaoIdx < 0 || kaoIdx >= kao.Entries.Count)
            {
                return;
            }

            var portraits = new MonsterXmlPortraits();
            foreach (var slot in kao.Entries[kaoIdx])
            {
                if (slot == null)
                {
                    portraits.Portraits.Add(new MonsterXmlPortrait());
                }
                else
                {
                    var compressed = kao.CompressImage(slot);
                    portraits.Portraits.Add(new MonsterXmlPortrait
                    {
                        At4pxImage = Convert.ToBase64String(compressed, KaoImage.PaletteSize, compressed.Length - KaoImage.PaletteSize),
                        Palette = Convert.ToBase64String(slot.Palette, 0, KaoImage.PaletteSize)
                    });
                }
            }
            target.Add(portraits);
        }
    }
}
