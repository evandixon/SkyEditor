using AwesomeAssertions;
using SkiaSharp;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Explorers;
using SkyEditor.RomEditor.Models.Explorers.Graphics;
using SkyEditor.RomEditor.ViewModels.Explorers;
using Xunit;

namespace SkyEditor.RomEditor.Tests.ViewModels.Explorers
{
    public class ExplorersSkyBackgroundsViewModelTests
    {
        [Fact]
        public async Task ViewModel_Should_Build_Tree_Select_Add_And_Remove_Backgrounds()
        {
            var fs = new InMemoryFileSystem();
            fs.CreateDirectory("/data/BACK/SUB");

            using var bmp = SkiaBitmapExtensions.CreateBgraBitmap(256, 192);
            bmp.Erase(SKColors.Blue);
            byte[] bgpBytes = Bgp.FromSKBitmap(bmp).ToBytes();

            fs.WriteAllBytes("/data/BACK/bg1.bgp", bgpBytes);
            fs.WriteAllBytes("/data/BACK/SUB/bg2.bgp", bgpBytes);

            var vm = new ExplorersSkyBackgroundsViewModel(fs);

            vm.RootNodes.Should().HaveCount(1);
            var backDir = vm.RootNodes[0];
            backDir.Name.Should().Be("BACK");
            backDir.FullPath.Should().Be("/data/BACK");
            backDir.IsDirectory.Should().BeTrue();
            backDir.Children.Should().HaveCount(2);

            var found = vm.FindNodeByPath("/data/BACK/SUB/bg2.bgp");
            found.Should().NotBeNull();
            found!.Name.Should().Be("bg2.bgp");

            await vm.AddBackgroundAndSelectAsync("/data/BACK", "bg3.bgp", bgpBytes);
            vm.ErrorMessage.Should().BeNull();
            vm.SelectedEntry.Should().NotBeNull();
            vm.SelectedEntry!.FullPath.Should().Be("/data/BACK/bg3.bgp");
            vm.SelectedBgp.Should().NotBeNull();

            vm.RemoveSelectedBackground();
            vm.SelectedEntry.Should().BeNull();
            vm.SelectedNode.Should().BeNull();
            vm.SelectedBgp.Should().BeNull();
            vm.FindNodeByPath("/data/BACK/bg3.bgp").Should().BeNull();
        }
    }
}
