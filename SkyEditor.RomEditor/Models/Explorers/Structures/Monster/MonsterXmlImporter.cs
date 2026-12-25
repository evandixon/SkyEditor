using SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster
{
    public sealed class MonsterXmlImportResult
    {
        public bool MonsterMdModified { get; set; }
        public bool MLevelModified { get; set; }
        public bool WazaPEosModified { get; set; }
        public bool WazaPEotModified { get; set; }
        public bool KaoModified { get; set; }
        public bool TblTalkModified { get; set; }
        public bool IdleAnimsModified { get; set; }
        public HashSet<string> ModifiedLanguages { get; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> ModifiedNameLanguages { get; } = new(StringComparer.OrdinalIgnoreCase);
    }

    public static class MonsterXmlImporter
    {
        public static MonsterXmlImportResult ImportXml(
            string xml,
            MonsterMDFile monsterMd,
            bool expandPokeList,
            int numEntities,
            IReadOnlyDictionary<string, LanguageString> languages,
            MLevel? mLevel,
            WazaP? wazaPEos,
            WazaP? wazaPEot,
            Kao? kao,
            TblTalk? tblTalk,
            Overlay11MonsterGroundIdleAnim? idleAnims)
        {
            if (string.IsNullOrWhiteSpace(xml))
            {
                throw new ArgumentException("XML content is empty.", nameof(xml));
            }

            var serializer = new XmlSerializer(typeof(MonsterXmlDocument));
            using var sr = new StringReader(xml);
            if (serializer.Deserialize(sr) is not MonsterXmlDocument doc)
            {
                throw new InvalidDataException("Failed to deserialize Pokémon XML document.");
            }

            return ApplyDocument(
                doc, monsterMd, expandPokeList, numEntities,
                languages, mLevel, wazaPEos, wazaPEot, kao, tblTalk, idleAnims);
        }

        public static MonsterXmlImportResult ApplyDocument(
            MonsterXmlDocument doc,
            MonsterMDFile monsterMd,
            bool expandPokeList,
            int numEntities,
            IReadOnlyDictionary<string, LanguageString> languages,
            MLevel? mLevel,
            WazaP? wazaPEos,
            WazaP? wazaPEot,
            Kao? kao,
            TblTalk? tblTalk,
            Overlay11MonsterGroundIdleAnim? idleAnims)
        {
            var result = new MonsterXmlImportResult();

            foreach (var xmlEntry in doc.Entries)
            {
                int i = xmlEntry.MdIndex;
                if (i < 0 || i >= monsterMd.Entries.Count)
                {
                    continue;
                }

                if (xmlEntry.Strings != null)
                {
                    foreach (var (langName, (name, category)) in xmlEntry.Strings.Languages)
                    {
                        if (!languages.TryGetValue(langName, out var langStr))
                        {
                            continue;
                        }

                        var namesRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonNames);
                        if (namesRange.Begin + i < langStr.Items.Count &&
                            !string.Equals(langStr.Items[namesRange.Begin + i], name, StringComparison.Ordinal))
                        {
                            langStr.Items[namesRange.Begin + i] = name;
                            result.ModifiedLanguages.Add(langName);
                            result.ModifiedNameLanguages.Add(langName);
                        }

                        var catsRange = langStr.GetStringBlockRange(LanguageString.StringBlock.PokemonCategories);
                        if (catsRange.Begin + i < langStr.Items.Count &&
                            !string.Equals(langStr.Items[catsRange.Begin + i], category, StringComparison.Ordinal))
                        {
                            langStr.Items[catsRange.Begin + i] = category;
                            result.ModifiedLanguages.Add(langName);
                        }
                    }
                }

                var formIndices = new List<int> { i };
                if (!expandPokeList && i + numEntities < monsterMd.Entries.Count)
                {
                    formIndices.Add(i + numEntities);
                }

                for (int k = 0; k < Math.Min(xmlEntry.GenderedEntities.Count, formIndices.Count); k++)
                {
                    int mdIdx = formIndices[k];
                    var ge = xmlEntry.GenderedEntities[k];
                    var e = monsterMd.Entries[mdIdx];

                    e.EntityID = ge.PokeID;
                    e.Unk_02 = ge.Unk31;
                    e.DexNumber = ge.PokedexNumber;
                    e.BaseMovementSpeed = ge.MovementSpeed;
                    e.SpriteIndex = ge.SpriteIndex;
                    e.Gender = (MonsterMDEntry.PokemonGender)ge.Gender;
                    e.BodySize = ge.BodySize;
                    e.MainType = ge.PrimaryType;
                    e.AltType = ge.SecondaryType;
                    e.MovementType = (MonsterMDEntry.PokemonMovementType)ge.MovementType;
                    e.IqGroup = ge.IQGroup;
                    e.Ability1 = ge.PrimaryAbility;
                    e.Ability2 = ge.SecondaryAbility;
                    e.ExpYield = ge.ExpYield;
                    e.RecruitRate = ge.RecruitRate1;
                    e.RecruitRate2 = ge.RecruitRate2;
                    e.Weight = ge.Weight;
                    e.Size = ge.Size;
                    e.Unk17 = ge.Unk17;
                    e.Unk18 = ge.Unk18;
                    e.ShadowSize = (MonsterMDEntry.PokemonShadowSize)ge.ShadowSize;
                    e.ChanceSpawnAsleep = ge.AsleepChance;
                    e.HpRegeneration = ge.HpRegen;
                    e.SpawnThreshold = ge.Unk21h;
                    e.BaseFormIndex = ge.BasePokemonIndex;
                    e.Unk27 = ge.Unk27;
                    e.Unk28 = ge.Unk28;
                    e.Unk29 = ge.Unk29;
                    e.Unk30 = ge.Unk30;

                    e.EvolveFrom = ge.EvolutionReq.PreEvoIndex;
                    e.EvolveMethod = (MonsterMDEntry.PokemonEvolutionMethod)ge.EvolutionReq.Method;
                    e.EvolveParam = ge.EvolutionReq.Param1;
                    e.EvolveItem = (MonsterMDEntry.EvolutionaryItem)ge.EvolutionReq.Param2;

                    e.BaseHP = ge.BaseStats.HP;
                    e.BaseATK = ge.BaseStats.Attack;
                    e.BaseSPATK = ge.BaseStats.SpAttack;
                    e.BaseDEF = ge.BaseStats.Defense;
                    e.BaseSPDEF = ge.BaseStats.SpDefense;

                    if (ge.ExclusiveItems.Count > 0) e.ExclusiveItem1 = ge.ExclusiveItems[0];
                    if (ge.ExclusiveItems.Count > 1) e.ExclusiveItem2 = ge.ExclusiveItems[1];
                    if (ge.ExclusiveItems.Count > 2) e.ExclusiveItem3 = ge.ExclusiveItems[2];
                    if (ge.ExclusiveItems.Count > 3) e.ExclusiveItem4 = ge.ExclusiveItems[3];

                    e.Bitfield1_0 = ge.Bitfield.Unk0;
                    e.Bitfield1_1 = ge.Bitfield.Unk1;
                    e.Bitfield1_2 = ge.Bitfield.Unk2;
                    e.Bitfield1_3 = ge.Bitfield.Unk3;
                    e.CanMove = ge.Bitfield.CanMove;
                    e.Bitfield1_5 = ge.Bitfield.Unk5;
                    e.CanEvolve = ge.Bitfield.CanEvolve;
                    e.ItemRequiredForSpawning = ge.Bitfield.ItemRequiredForSpawning;

                    result.MonsterMdModified = true;

                    if (ge.Personality.HasValue && tblTalk != null && mdIdx < tblTalk.MonsterPersonalities.Count)
                    {
                        tblTalk.MonsterPersonalities[mdIdx] = ge.Personality.Value;
                        result.TblTalkModified = true;
                    }

                    if (ge.IdleAnim.HasValue && idleAnims != null && mdIdx < idleAnims.Entries.Count)
                    {
                        idleAnims.Entries[mdIdx] = (Overlay11MonsterGroundIdleAnim.GroundIdleAnimType)ge.IdleAnim.Value;
                        result.IdleAnimsModified = true;
                    }
                }

                if (wazaPEos != null && xmlEntry.Movesets.Count > 0)
                {
                    for (int k = 0; k < Math.Min(xmlEntry.Movesets.Count, formIndices.Count); k++)
                    {
                        int mdIdx = formIndices[k];
                        if (mdIdx < wazaPEos.PokemonLearnsets.Count)
                        {
                            ApplyMoveset(wazaPEos.PokemonLearnsets[mdIdx], xmlEntry.Movesets[k]);
                            result.WazaPEosModified = true;
                        }
                    }
                }

                if (wazaPEot != null && xmlEntry.MovesetsEoT.Count > 0)
                {
                    for (int k = 0; k < Math.Min(xmlEntry.MovesetsEoT.Count, formIndices.Count); k++)
                    {
                        int mdIdx = formIndices[k];
                        if (mdIdx < wazaPEot.PokemonLearnsets.Count)
                        {
                            ApplyMoveset(wazaPEot.PokemonLearnsets[mdIdx], xmlEntry.MovesetsEoT[k]);
                            result.WazaPEotModified = true;
                        }
                    }
                }

                if (mLevel != null && xmlEntry.StatsGrowth != null && i > 0 && i - 1 < mLevel.Entries.Count)
                {
                    mLevel.Entries[i - 1].Levels = xmlEntry.StatsGrowth.Select(lvl => new MLevel.LevelEntry
                    {
                        ExperienceRequired = lvl.RequiredExp,
                        HpGrowth = lvl.HP,
                        AttackGrowth = lvl.Attack,
                        SpecialAttackGrowth = lvl.SpAttack,
                        DefenseGrowth = lvl.Defense,
                        SpecialDefenseGrowth = lvl.SpDefense
                    }).ToList();
                    result.MLevelModified = true;
                }

                if (kao != null && xmlEntry.Portraits.Count > 0 && i > 0)
                {
                    if (ApplyPortraits(kao, i - 1, xmlEntry.Portraits[0]))
                    {
                        result.KaoModified = true;
                    }

                    if (!expandPokeList && xmlEntry.Portraits.Count > 1)
                    {
                        if (ApplyPortraits(kao, numEntities + (i - 1), xmlEntry.Portraits[1]))
                        {
                            result.KaoModified = true;
                        }
                    }
                }
            }

            return result;
        }

        private static void ApplyMoveset(WazaP.PokemonMoves target, MonsterXmlMoveset src)
        {
            target.LevelUpMoves = src.LevelUpMoves
                .Select(m => new Tuple<byte, ushort>((byte)Math.Clamp((int)m.Level, 0, byte.MaxValue), m.MoveID))
                .ToList();
            target.EggMoves = src.EggMoves.ToList();
            target.TMMoves = src.HmTmMoves.ToList();
        }

        private static bool ApplyPortraits(Kao kao, int kaoIdx, MonsterXmlPortraits src)
        {
            if (kaoIdx < 0 || kaoIdx >= kao.Entries.Count)
            {
                return false;
            }

            var slots = kao.Entries[kaoIdx];
            for (int s = 0; s < Math.Min(slots.Length, src.Portraits.Count); s++)
            {
                var p = src.Portraits[s];
                if (string.IsNullOrEmpty(p.At4pxImage) || string.IsNullOrEmpty(p.Palette))
                {
                    slots[s] = null;
                }
                else
                {
                    byte[] palette = Convert.FromBase64String(p.Palette);
                    byte[] compressed = Convert.FromBase64String(p.At4pxImage);
                    byte[] combined = new byte[KaoImage.PaletteSize + compressed.Length];
                    Array.Copy(palette, 0, combined, 0, Math.Min(palette.Length, KaoImage.PaletteSize));
                    Array.Copy(compressed, 0, combined, KaoImage.PaletteSize, compressed.Length);
                    slots[s] = Kao.DecompressImage(combined);
                }
            }
            return true;
        }
    }
}
