using AwesomeAssertions;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using System.Threading.Tasks;
using Xunit;

namespace SkyEditor.RomEditor.Tests.ViewModels.Psmd
{
    public class FarcViewModelTests
    {
        private static async Task<InMemoryFileSystem> CreateImage2dFileSystemAsync()
        {
            var fs = new InMemoryFileSystem();
            fs.CreateDirectory("/RomFS");

            var sourceDir = "/source";
            fs.CreateDirectory(sourceDir);
            fs.WriteAllBytes($"{sourceDir}/bg_title.img", new byte[] { 0x00, 0x63, 0x74, 0x65, 1, 2, 3, 4 });

            await Farc.Pack(sourceDir, "/RomFS/image_2d.bin", sir0Type: 5, useFilenames: false, fs);

            var sajd = new SAJD();
            sajd.Entries.Add(new SAJD.Entry
            {
                Symbol = "BG_TITLE",
                FileName = "bg_title"
            });
            fs.WriteAllBytes("/RomFS/image_2d_database.bin", sajd.ToByteArray());

            return fs;
        }

        [Fact]
        public async Task FarcOpenFileDoesNotReadExternalDatabaseFiles()
        {
            var fs = await CreateImage2dFileSystemAsync();

            using var farc = await Farc.OpenFile("/RomFS/image_2d.bin", fs);

            farc.GetFiles("/", "*", true).Should().NotContain("/bg_title.img");
            farc.GetEntries().Should().ContainSingle(e => e.Filename == null);
        }

        [Fact]
        public async Task FarcViewModelLoadsFilenamesFromDatabaseAndExposesFileSystem()
        {
            var fs = await CreateImage2dFileSystemAsync();

            using var vm = await FarcViewModel.OpenFileAsync("/RomFS/image_2d.bin", fs);

            vm.FileSystem.GetFiles("/", "*", true).Should().Contain("/bg_title.img");
        }

        [Fact]
        public async Task PsmdBackgroundsViewModelLoadsFromImage2dAndDatabase()
        {
            var fs = await CreateImage2dFileSystemAsync();

            using var backgroundsVm = new PsmdBackgroundsViewModel(fs);
            await backgroundsVm.EnsureLoadedAsync();

            backgroundsVm.Backgrounds.Should().ContainSingle(b => b.Name == "bg_title.img" && b.FullPath == "/bg_title.img");
        }

        [Fact]
        public async Task PsmdBackgroundsViewModelSkipsLoadingNonCteImagesButAllowsExportingBytes()
        {
            var fs = new InMemoryFileSystem();
            fs.CreateDirectory("/RomFS");

            var sourceDir = "/source";
            fs.CreateDirectory(sourceDir);
            var rawBytes = new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05 };
            fs.WriteAllBytes($"{sourceDir}/non_cte.img", rawBytes);

            await Farc.Pack(sourceDir, "/RomFS/image_2d.bin", sir0Type: 5, useFilenames: false, fs);

            var sajd = new SAJD();
            sajd.Entries.Add(new SAJD.Entry
            {
                Symbol = "NON_CTE",
                FileName = "non_cte"
            });
            fs.WriteAllBytes("/RomFS/image_2d_database.bin", sajd.ToByteArray());

            using var backgroundsVm = new PsmdBackgroundsViewModel(fs);
            await backgroundsVm.EnsureLoadedAsync();

            var entry = backgroundsVm.Backgrounds.Should().ContainSingle().Subject;
            var image = await backgroundsVm.OpenBackgroundAsync(entry);
            image.Should().BeNull();

            var exportedBytes = await backgroundsVm.ReadBackgroundBytesAsync(entry);
            exportedBytes.Should().Equal(rawBytes);
        }
    }
}
