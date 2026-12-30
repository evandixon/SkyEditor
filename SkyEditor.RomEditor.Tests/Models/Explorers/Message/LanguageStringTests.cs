using System.Collections.Generic;
using System.Linq;
using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Message;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Models.Explorers.Message
{
    public class LanguageStringTests
    {
        [Fact]
        public void LanguageString_And_Pmd2StringEncoding_Should_Roundtrip_Special_Chars()
        {
            var lang = new LanguageString
            {
                Items = new List<string> { "Nidoran♂", "Nidoran♀", "「♪★」" }
            };

            byte[] bytes = lang.ToByteArray();
            var parsed = LanguageString.OpenFile(bytes);
            parsed.Items.Should().Equal("Nidoran♂", "Nidoran♀", "「♪★」");
        }

        [Fact]
        public void GetStringBlock_And_GetString_Should_Return_Block_Relative_Strings()
        {
            var lang = new LanguageString
            {
                Items = Enumerable.Range(0, 18451).Select(i => $"str_{i}").ToList()
            };

            var (start, count) = lang.GetStringBlockRange(LanguageStringBlock.TypeNames);
            var block = lang.GetStringBlock(LanguageStringBlock.TypeNames);

            block.Should().HaveCount(count);
            block[0].Should().Be($"str_{start}");
            block[^1].Should().Be($"str_{start + count - 1}");

            lang.GetString(LanguageStringBlock.TypeNames, 0).Should().Be($"str_{start}");
            lang.GetString(LanguageStringBlock.TypeNames, count - 1).Should().Be($"str_{start + count - 1}");
            lang.GetString(LanguageStringBlock.TypeNames, -1).Should().BeNull();
            lang.GetString(LanguageStringBlock.TypeNames, count).Should().BeNull();

            lang.SetString(LanguageStringBlock.TypeNames, 0, $"str_{start}").Should().BeFalse();
            lang.SetString(LanguageStringBlock.TypeNames, 0, "UpdatedType").Should().BeTrue();
            lang.GetString(LanguageStringBlock.TypeNames, 0).Should().Be("UpdatedType");
            lang.SetString(LanguageStringBlock.TypeNames, -1, "Out").Should().BeFalse();
            lang.SetString(LanguageStringBlock.TypeNames, count, "Out").Should().BeFalse();
        }

        [Fact]
        public void GetStringBlockRange_Should_Throw_When_Region_Is_Unknown()
        {
            var lang = new LanguageString
            {
                Items = new List<string> { "First", "Second" }
            };

            var act = () => lang.GetStringBlockRange(LanguageStringBlock.TypeNames);
            act.Should().Throw<System.InvalidOperationException>();
        }

        [Fact]
        public void LanguageStringViewModel_Should_Use_ZeroBased_Index_And_OneBased_DisplayIndex()
        {
            var lang = new LanguageString
            {
                Items = new List<string> { "First", "Second" }
            };

            var vm = new LanguageStringViewModel(lang);

            vm.Items.Should().HaveCount(2);
            vm.Items[0].Index.Should().Be(0);
            vm.Items[0].DisplayIndex.Should().Be(1);
            vm.Items[1].Index.Should().Be(1);
            vm.Items[1].DisplayIndex.Should().Be(2);
        }
    }
}
