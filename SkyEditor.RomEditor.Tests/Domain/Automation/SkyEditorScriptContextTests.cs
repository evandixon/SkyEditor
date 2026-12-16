using Moq;
using SkyEditor.RomEditor.Infrastructure.Automation;
using SkyEditor.RomEditor.Domain.Rtdx;
using SkyEditor.RomEditor.Domain.Rtdx.Constants;
using SkyEditor.RomEditor.Tests.TestData.Implementations;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace SkyEditor.RomEditor.Tests.Infrastructure.Automation
{
    public class SkyEditorScriptContextTests
    {
        public class CSharpTests
        {
            [Fact]
            public async Task CanInteractWithRom()
            {
                // Arrange
                var romMock = new Mock<IRtdxRom>();
                romMock.Setup(r => r.GetStarters()).Returns(new SimpleStarterCollection
                {
                    Starters = new SimpleStarterModel[]
                    {
                        new SimpleStarterModel
                        {
                            PokemonId = CreatureIndex.RIORU,
                            PokemonName = "Riolu"
                        },
                        new SimpleStarterModel
                        {
                            PokemonId = CreatureIndex.MYUU,
                            PokemonName = "Mew"
                        }
                    }
                });

                var context = new ScriptHost<IRtdxRom>(romMock.Object);
                var script = File.ReadAllText("TestData/Scripts/CSharp/RomInteractionTest.csx");

                // Act
                await context.ExecuteCSharp(script);
            }
        }
    }
}
