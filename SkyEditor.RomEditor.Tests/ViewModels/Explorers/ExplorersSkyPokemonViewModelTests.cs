using System.Buffers.Binary;
using SkyEditor.Core;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers;
using Xunit;

namespace SkyEditor.RomEditor.Tests.ViewModels.Explorers
{
    public class ExplorersSkyPokemonViewModelTests
    {
        private static NdsRom CreateMinimalExplorersRom(string gameCode = "C2SE")
        {
            var fs = new InMemoryFileSystem();
            var headerBytes = new byte[0x200];
            System.Text.Encoding.ASCII.GetBytes("POKEDUN SORA").CopyTo(headerBytes, 0);
            System.Text.Encoding.ASCII.GetBytes(gameCode).CopyTo(headerBytes, 12);
            fs.WriteAllBytes("/header.bin", headerBytes);

            // arm9.bin (unpatched)
            var arm9 = new byte[0x60000];
            BinaryPrimitives.WriteUInt32LittleEndian(arm9.AsSpan(0x5449C, 4), 0x00000483);
            BinaryPrimitives.WriteUInt32LittleEndian(arm9.AsSpan(0x527E4, 4), 0xE3A01F96);
            BinaryPrimitives.WriteUInt32LittleEndian(arm9.AsSpan(0x54818, 4), 0x00000483);
            BinaryPrimitives.WriteUInt32LittleEndian(arm9.AsSpan(0x52B1C, 4), 0xE3A01F96);
            fs.WriteAllBytes("/arm9.bin", arm9);

            // overlay_0011.bin (ChangePokemonGroundAnim patched)
            var ov11 = new byte[0x20000];
            int checkOff = gameCode == "C2SP" ? 0x19B70 : 0x19B10;
            BinaryPrimitives.WriteUInt32LittleEndian(ov11.AsSpan(checkOff, 4), 0xE1A00000);
            fs.WriteAllBytes("/overlay/overlay_0011.bin", ov11);

            // monster.md (2 entries: 0=None, 1=Bulbasaur)
            var md = new MonsterMDFile();
            md.Entries.Add(new MonsterMDEntry { EntityID = 0, Gender = MonsterMDEntry.PokemonGender.Invalid });
            md.Entries.Add(new MonsterMDEntry
            {
                EntityID = 1,
                DexNumber = 1,
                Gender = MonsterMDEntry.PokemonGender.Male,
                BaseHP = 45,
                BaseATK = 49,
                SpriteIndex = -1
            });
            fs.WriteAllBytes("/data/BALANCE/monster.md", md.ToByteArray());

            // text_e.str (US size 18451)
            var lang = new LanguageString();
            for (int i = 0; i < 18451; i++)
            {
                lang.Items.Add($"Str_{i}");
            }
            lang.Items[8734 + 0] = "??????????";
            lang.Items[8734 + 1] = "Bulbasaur";
            lang.Items[9334 + 1] = "Seed";
            lang.Items[4628 + 0] = "Healthy line 0";
            fs.WriteAllBytes("/data/MESSAGE/text_e.str", lang.ToByteArray());

            // tbl_talk.tlk
            var tbl = new TblTalk();
            var group0 = new TblTalk.PersonalityGroup();
            group0[TblTalk.TalkType.Healthy].Add(0);
            tbl.Groups.Add(group0);
            tbl.MonsterPersonalities.Add(0);
            tbl.MonsterPersonalities.Add(0);
            fs.WriteAllBytes("/data/MESSAGE/tbl_talk.tlk", tbl.ToByteArray());

            fs.WriteAllBytes("/data/BALANCE/st_m2n_j.bin", new byte[554 * 2]);
            fs.WriteAllBytes("/data/BALANCE/st_n2m_j.bin", new byte[600 * 2]);

            fs.WriteAllBytes("/data/BALANCE/m_level.bin", new MLevel().ToByteArray());
            var emptyWazaP = new WazaP();
            fs.WriteAllBytes("/data/BALANCE/waza_p.bin", emptyWazaP.ToByteArray());
            fs.WriteAllBytes("/data/BALANCE/waza_p2.bin", emptyWazaP.ToByteArray());
            var kao = new Kao();
            kao.Entries.Add(new KaoImage?[Kao.SubEntriesPerPokemon]);
            fs.WriteAllBytes("/data/FONT/kaomado.kao", kao.ToByteArray());
            var emptyBinPack = new BinPack().ToByteArray();
            fs.WriteAllBytes("/data/MONSTER/monster.bin", emptyBinPack);
            fs.WriteAllBytes("/data/MONSTER/m_ground.bin", emptyBinPack);
            fs.WriteAllBytes("/data/MONSTER/m_attack.bin", emptyBinPack);

            return NdsRom.LoadFromDirectory("/", fs);
        }

        [Fact]
        public void PokemonTab_IsGatedBehindDeveloperMode()
        {
            using var rom = CreateMinimalExplorersRom();
            var nonDev = new ExplorersSkyRomViewModel(rom, new SkyEditorOptions { DeveloperMode = false });
            Assert.DoesNotContain(nonDev.Pokemon, nonDev.Tabs);

            var dev = new ExplorersSkyRomViewModel(rom, new SkyEditorOptions { DeveloperMode = true });
            Assert.Contains(dev.Pokemon, dev.Tabs);
        }

        [Theory]
        [InlineData("C2SE")]
        [InlineData("C2SP")]
        public void IsOfType_SupportsUsAndEu(string gameCode)
        {
            using var rom = CreateMinimalExplorersRom(gameCode);
            Assert.True(ExplorersSkyRomViewModel.IsOfType(rom));
        }

        [Fact]
        public async Task LazyLoad_Edit_And_ToModel_SavesModifiedFilesAndSortLists()
        {
            using var rom = CreateMinimalExplorersRom("C2SE");
            var vm = new ExplorersSkyRomViewModel(rom, new SkyEditorOptions { DeveloperMode = true });

            Assert.False(vm.IsPokemonDataLoaded);
            await vm.Pokemon.EnsureLoadedAsync();
            Assert.True(vm.IsPokemonDataLoaded);
            Assert.Equal(2, vm.Pokemon.Forms.Count);
            Assert.Equal("001: Bulbasaur (Male)", vm.Pokemon.Forms[1].DisplayName);

            vm.Pokemon.SelectForm(1);
            Assert.NotNull(vm.Pokemon.SelectedForm);
            vm.Pokemon.SelectedForm!.General.BaseHP = 99;
            vm.Pokemon.SelectedForm.General.Names[0].Name = "Ivysaur";
            vm.Pokemon.SelectedForm.General.IdleAnimType = ((byte)Overlay11MonsterGroundIdleAnim.GroundIdleAnimType.Special).ToString();

            vm.ToModel();

            var reloadedMd = await MonsterMDFile.OpenFile("/data/BALANCE/monster.md", rom.FileSystem);
            Assert.Equal((ushort)99, reloadedMd.Entries[1].BaseHP);

            var reloadedLang = await LanguageString.OpenFile("/data/MESSAGE/text_e.str", rom.FileSystem);
            Assert.Equal("Ivysaur", reloadedLang.Items[8734 + 1]);

            Assert.True(rom.FileSystem.FileExists("/data/BALANCE/st_m2n_j.bin"));
            Assert.True(rom.FileSystem.FileExists("/data/BALANCE/st_n2m_j.bin"));

            var ov11 = rom.FileSystem.ReadAllBytes("/overlay/overlay_0011.bin");
            Assert.Equal((byte)Overlay11MonsterGroundIdleAnim.GroundIdleAnimType.Special, ov11[0x19B14 + 1]);
        }

        [Fact]
        public void RegenerateSortLists_ProducesExpectedLengthsAndOrder()
        {
            var names = new List<string>(600);
            for (int i = 0; i < 600; i++) names.Add($"Zzz_{i:000}");
            names[0] = "??????????";
            names[1] = "Bulbasaur";
            names[2] = "Abra";

            var (m2n, n2m) = MonsterConstants.RegenerateSortLists(names);
            Assert.Equal(600, n2m.Values.Count);
            Assert.Equal(554, m2n.Values.Count);
            Assert.Equal((ushort)0, n2m.Values[0]); // '?' < 'a'
            Assert.Equal((ushort)2, n2m.Values[1]); // Abra
            Assert.Equal((ushort)1, n2m.Values[2]); // Bulbasaur
        }

        [Fact]
        public async Task XmlExporter_GeneratesValidXml()
        {
            using var rom = CreateMinimalExplorersRom("C2SE");
            var vm = new ExplorersSkyRomViewModel(rom, new SkyEditorOptions { DeveloperMode = true });
            await vm.Pokemon.EnsureLoadedAsync();

            string xml = vm.Pokemon.MainPage.PokemonData.GenerateXmlExport();
            Assert.Contains("<Pokemon gameVersion=\"EoS_NA\">", xml);
            Assert.Contains("<Name>Bulbasaur</Name>", xml);
        }

        [Fact]
        public async Task XmlImporter_RoundTripsModifiedXml()
        {
            using var rom = CreateMinimalExplorersRom("C2SE");
            var vm = new ExplorersSkyRomViewModel(rom, new SkyEditorOptions { DeveloperMode = true });
            await vm.Pokemon.EnsureLoadedAsync();

            string xml = vm.Pokemon.MainPage.PokemonData.GenerateXmlExport();
            string modifiedXml = xml.Replace("<Name>Bulbasaur</Name>", "<Name>BulbaTest</Name>");

            vm.Pokemon.MainPage.PokemonData.ImportXml(modifiedXml);

            Assert.True(vm.HasUnsavedPokemonChanges);
            Assert.Equal("BulbaTest", vm.PrimaryLanguage!.Items[8734 + 1]);
        }

        [Fact]
        public async Task EnsureLoadedAndSelectForm_WithoutEdits_DoesNotMarkDirty()
        {
            using var rom = CreateMinimalExplorersRom("C2SE");
            var vm = new ExplorersSkyRomViewModel(rom, new SkyEditorOptions { DeveloperMode = true });

            await vm.Pokemon.EnsureLoadedAsync();
            Assert.False(vm.HasUnsavedPokemonChanges);

            vm.Pokemon.SelectForm(1);
            vm.Pokemon.CommitPendingEdits();
            Assert.False(vm.HasUnsavedPokemonChanges);
        }
    }
}
