using SkyEditor.SaveEditor.MysteryDungeon.Explorers;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace SkyEditor.SaveEditor.Tests.MysteryDungeon
{
    public class DSMysteryDungeonCharacterEncodingTests
    {
        public const string TestCategory = "Character Encoding";

        [Fact]
        [Trait("Category", TestCategory)]
        public void BasicNamesTests()
        {
            var e = new DSMysteryDungeonCharacterEncoding();
            string[] testNames = {
                "Riolu",
                "Poochyena",
                "Pikachu",
                "Test Name",
                "Accent Test: éèê",
                "♀♂",
                "",
                Environment.NewLine
            };
            foreach (var item in testNames)
            {
                var bytes = e.GetBytes(item);
                var back = e.GetString(bytes);
                Assert.Equal(item, back);
            }
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void BasicEscapeTests()
        {
            var e = new DSMysteryDungeonCharacterEncoding();
            string[] testNames = {
                "\\81FF",
                "This\\That",
                "Line End Test\\"
            };
            foreach (var item in testNames)
            {
                var bytes = e.GetBytes(item);
                var back = e.GetString(bytes);
                Assert.Equal(item, back);
            }
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void ByteCountTests()
        {
            var data = new Dictionary<string, int>
            {
                { "\\81FF", 2 },
                { "Riolu", 5 },
                { "Poochyena", 9 },
                { "This\\That", 9 }
            };

            var e = new DSMysteryDungeonCharacterEncoding();
            foreach (var item in data)
            {
                var count = e.GetByteCount(item.Key);
                Assert.Equal(item.Value, count);
            }
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void NullCharacterTest()
        {
            var e = new DSMysteryDungeonCharacterEncoding();
            byte[] sequence = {
                0x50,
                0x6f,
                0x6f,
                0x63,
                0x68,
                0x79,
                0x65,
                0x6e,
                0x61,
                0,
                0x52,
                0x69,
                0x6f,
                0x6c,
                0x75
            };
            var back = e.GetString(sequence);
            Assert.Equal("Poochyena", back);
        }

        [Fact]
        [Trait("Category", TestCategory)]
        public void BinaryToStringToBinary()
        {
            var e = new DSMysteryDungeonCharacterEncoding();
            byte[] sequence = {
                0x50,
                0x6f,
                0x6f,
                0x63,
                0x68,
                0x79,
                0x65,
                0x6e,
                0x61
            };
            var sequenceString = e.GetString(sequence);
            //Should be "Poochyena"
            byte[] convertedBack = e.GetBytes(sequenceString);
            Assert.True(sequence.SequenceEqual(convertedBack), "Resulting byte array is not equal to the original sequence");
        }
    }
}
