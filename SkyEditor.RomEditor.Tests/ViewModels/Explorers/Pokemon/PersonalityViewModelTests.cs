using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.ViewModels.Explorers;
using SkyEditor.RomEditor.ViewModels.Explorers.Pokemon;
using Xunit;

namespace SkyEditor.RomEditor.Tests.ViewModels.Explorers.Pokemon
{
    public class PersonalityViewModelTests
    {
        private static (TblTalk TblTalk, Dictionary<string, LanguageString> Languages) CreateSampleData()
        {
            var tblTalk = new TblTalk();
            var group0 = new TblTalk.PersonalityGroup();
            group0[TblTalk.TalkType.Healthy].Add(0);
            group0[TblTalk.TalkType.Pinch].Add(1);
            tblTalk.Groups.Add(group0);

            var group1 = new TblTalk.PersonalityGroup();
            group1[TblTalk.TalkType.Healthy].Add(2);
            tblTalk.Groups.Add(group1);

            tblTalk.MonsterPersonalities.AddRange(new byte[] { 0, 1 });
            tblTalk.SpecialPersonalities[0] = 0;
            tblTalk.SpecialPersonalities[1] = 1;

            var english = new LanguageString
            {
                Items = Enumerable.Repeat(string.Empty, 18451).ToList()
            };
            english.SetString(LanguageStringBlock.DialogueHealthy, 0, "Healthy 0 EN");
            english.SetString(LanguageStringBlock.DialogueHealthy, 1, "Healthy 1 EN");
            english.SetString(LanguageStringBlock.DialogueHealthy, 2, "Healthy 2 EN");
            english.SetString(LanguageStringBlock.DialoguePinch, 0, "Pinch 0 EN");
            english.SetString(LanguageStringBlock.DialoguePinch, 1, "Pinch 1 EN");

            var french = new LanguageString
            {
                Items = Enumerable.Repeat(string.Empty, 18451).ToList()
            };
            french.SetString(LanguageStringBlock.DialogueHealthy, 0, "Healthy 0 FR");
            french.SetString(LanguageStringBlock.DialogueHealthy, 1, "Healthy 1 FR");
            french.SetString(LanguageStringBlock.DialogueHealthy, 2, "Healthy 2 FR");
            french.SetString(LanguageStringBlock.DialoguePinch, 0, "Pinch 0 FR");
            french.SetString(LanguageStringBlock.DialoguePinch, 1, "Pinch 1 FR");

            var languages = new Dictionary<string, LanguageString>
            {
                ["English"] = english,
                ["French"] = french
            };

            return (tblTalk, languages);
        }

        [Fact]
        public void PokemonFormPersonalityViewModel_Uses_Nested_TalkTypes_And_Languages()
        {
            var (tblTalk, languages) = CreateSampleData();
            var vm = new PokemonFormPersonalityViewModel(
                tblTalk,
                languages,
                () => tblTalk.MonsterPersonalities[0],
                v => tblTalk.MonsterPersonalities[0] = v);

            vm.HeaderName.Should().Be("Personality");
            vm.TalkGroup.Should().Be(0);
            vm.TalkTypes.Should().HaveCount(Enum.GetValues<TblTalk.TalkType>().Length);

            var healthyTab = vm.TalkTypes.Single(t => t.HeaderName == nameof(TblTalk.TalkType.Healthy));
            healthyTab.Languages.Should().HaveCount(2);

            var enTab = healthyTab.Languages.Single(l => l.LanguageKey == "English");
            var frTab = healthyTab.Languages.Single(l => l.LanguageKey == "French");

            enTab.Entries.Should().ContainSingle(e => e.StringId == 0 && e.Text == "Healthy 0 EN");
            frTab.Entries.Should().ContainSingle(e => e.StringId == 0 && e.Text == "Healthy 0 FR");

            enTab.Entries[0].Text = "Line 1\nLine 2";
            vm.TalkGroup = 1;

            languages["English"].GetString(LanguageStringBlock.DialogueHealthy, 0).Should().Be("Line 1\nLine 2");
            enTab.Entries.Should().ContainSingle(e => e.StringId == 2 && e.Text == "Healthy 2 EN");

            vm.CommitToModel();
            tblTalk.MonsterPersonalities[0].Should().Be(1);
        }

        [Fact]
        public void SpecialPersonalitiesTabViewModel_Exposes_Unique_Actors_And_Personality_Tab()
        {
            var (tblTalk, languages) = CreateSampleData();
            var vm = new SpecialPersonalitiesTabViewModel(tblTalk, languages);
            vm.Initialize();

            vm.HeaderName.Should().Be("Unique Actors");
            vm.Actors.Should().HaveCount(TblTalk.SpecialPersonalitiesCount);
            vm.SelectedActor.Should().BeNull();

            vm.SelectActor(1);

            vm.SelectedActor.Should().NotBeNull();
            vm.SelectedActor!.Tabs.Should().ContainSingle();
            vm.SelectedActor.Personality.HeaderName.Should().Be("Personality");
            vm.SelectedActor.Personality.TalkGroup.Should().Be(1);

            vm.SelectedActor.Personality.TalkGroup = 0;
            var healthyEn = vm.SelectedActor.Personality.TalkTypes
                .Single(t => t.HeaderName == nameof(TblTalk.TalkType.Healthy))
                .Languages.Single(l => l.LanguageKey == "English");
            healthyEn.Entries[0].Text = "Actor Edited EN";

            vm.CommitToModel();

            tblTalk.SpecialPersonalities[1].Should().Be(0);
            languages["English"].GetString(LanguageStringBlock.DialogueHealthy, 0).Should().Be("Actor Edited EN");
        }
    }
}
