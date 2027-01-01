using AwesomeAssertions;
using SkyEditor.RomEditor.Models.Rtdx;
using SkyEditor.RomEditor.Models.Rtdx.Constants;
using SkyEditor.RomEditor.Tests.TestData.Implementations;
using SkyEditor.RomEditor.ViewModels.Rtdx;
using System.Collections.Generic;
using Xunit;

namespace SkyEditor.RomEditor.Tests.ViewModels.Rtdx
{
    public class RtdxStarterViewModelTests
    {
        private sealed class StubCommonStrings : ICommonStrings
        {
            public Dictionary<CreatureIndex, string> Pokemon { get; } = new()
            {
                [CreatureIndex.HITOKAGE] = "Charmander",
                [CreatureIndex.FUSHIGIDANE] = "Bulbasaur"
            };

            public Dictionary<WazaIndex, string> Moves { get; } = new()
            {
                [WazaIndex.HIKKAKU] = "Scratch",
                [WazaIndex.HINOKO] = "Ember"
            };

            public Dictionary<DungeonIndex, string> Dungeons { get; } = new();

            public string? GetPokemonNameByInternalName(string internalName) => null;
            public string? GetPokemonTaxonomy(int speciesId) => null;
            public string? GetMoveNameByInternalName(string internalName) => null;
            public string? GetMoveName(WazaIndex wazaIndex) => Moves.GetValueOrDefault(wazaIndex);
            public string? GetAbilityNameByInternalName(string internalName) => null;
            public string? GetAbilityName(AbilityIndex abilityIndex) => null;
            public string? GetDungeonNameByInternalName(string internalName) => null;
            public string? GetDungeonName(DungeonIndex dungeonIndex) => null;
        }

        [Fact]
        public void DropdownOptionsDisplayIdsAlongsideFriendlyNames()
        {
            var model = new SimpleStarterModel
            {
                PokemonId = CreatureIndex.HITOKAGE,
                Move1 = WazaIndex.HIKKAKU,
                Move2 = WazaIndex.HINOKO
            };

            var vm = new RtdxStarterViewModel(model, new StubCommonStrings());

            vm.Pokemon.DisplayName.Should().Be("Charmander (005 HITOKAGE)");
            vm.PokemonOptions.Should().Contain(o => o.Value == CreatureIndex.FUSHIGIDANE && o.DisplayName == "Bulbasaur (001 FUSHIGIDANE)");
            vm.Move1.DisplayName.Should().Be($"Scratch ({(int)WazaIndex.HIKKAKU:D3} HIKKAKU)");
        }
    }
}
