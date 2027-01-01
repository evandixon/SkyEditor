using System.Collections.Generic;
using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Explorers.Message;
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
    }
}
