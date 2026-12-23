using AwesomeAssertions;
using SkyEditor.IO.FileSystem;
using SkyEditor.Lua51;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;
using Xunit;

namespace SkyEditor.RomEditor.Tests.ViewModels.Psmd;

public class PsmdScriptsViewModelTests
{
    [Fact]
    public async Task ScriptsViewModel_BuildsTreeDecompilesLoadsMessagesAndRecompilesOnCommit()
    {
        var fs = new InMemoryFileSystem();

        // Arrange: compiled Lua 5.1 scripts under /RomFS/script
        byte[] mainCompiled = LuaCompiler.Compile("local x = 1\nprint(x)", "@main.lua");
        byte[] commonCompiled = LuaCompiler.Compile("return 42", "@menu_common.lua");
        fs.CreateDirectory("/RomFS/script/sub");
        fs.WriteAllBytes("/RomFS/script/main.lua", mainCompiled);
        fs.WriteAllBytes("/RomFS/script/sub/menu_common.lua", commonCompiled);

        // Arrange: /RomFS/message_us.bin FARC with main.bin and common.bin
        var mainMsg = new MessageBin();
        mainMsg.Strings.Add(new MessageBinStringEntry { Hash = 0x12345678, Entry = "Hello from main", Unknown = 0 });
        var commonMsg = new MessageBin();
        commonMsg.Strings.Add(new MessageBinStringEntry { Hash = 0xABCDEF01, Entry = "Common string", Unknown = 0 });

        var farc = new Farc();
        farc.WriteAllBytes("/main.bin", mainMsg.ToByteArray());
        farc.WriteAllBytes("/common.bin", commonMsg.ToByteArray());
        await farc.Save("/RomFS/message_us.bin", fs);
        fs.WriteAllText("/RomFS/message_us.lst", "main.bin\ncommon.bin");

        using var messagesVm = new PsmdMessagesViewModel(fs);
        var vm = new PsmdScriptsViewModel(fs, messagesVm);
        await vm.EnsureLoadedAsync();

        // Assert tree structure (directories first, then files)
        vm.RootNodes.Should().HaveCount(2);
        vm.RootNodes[0].IsDirectory.Should().BeTrue();
        vm.RootNodes[0].Name.Should().Be("sub");
        vm.RootNodes[0].Children.Should().ContainSingle(c => c.Name == "menu_common.lua");
        vm.RootNodes[1].IsDirectory.Should().BeFalse();
        vm.RootNodes[1].Name.Should().Be("main.lua");

        // Act: load and decompile main.lua
        var doc = await vm.LoadScriptAsync("/RomFS/script/main.lua");
        doc.DecompileError.Should().BeNull();
        doc.CurrentSource.Should().Contain("local x = 1");
        doc.IsModified.Should().BeFalse();

        // Assert: only strings from main.bin are loaded
        var (mainRows, mainEntryPath) = await vm.LoadScriptMessagesAsync("/RomFS/script/main.lua");
        mainEntryPath.Should().Be("/main.bin");
        mainRows.Should().ContainSingle();
        mainRows[0].Entry.Should().Be("Hello from main");

        // Assert: menu_common.lua maps to common.bin
        var (commonRows, commonEntryPath) = await vm.LoadScriptMessagesAsync("/RomFS/script/sub/menu_common.lua");
        commonEntryPath.Should().Be("/common.bin");
        commonRows.Should().ContainSingle();
        commonRows[0].Entry.Should().Be("Common string");
        commonRows[0].HashSigned.Should().Be(unchecked((int)0xABCDEF01));

        // Act: modify script and commit
        doc.CurrentSource = "local x = 99\nprint(x)";
        doc.IsModified.Should().BeTrue();

        await vm.CommitModifiedScriptsAsync();

        // Assert: modified script was compiled and overwritten, unmodified script was left untouched
        doc.IsModified.Should().BeFalse();
        byte[] updatedMainBytes = fs.ReadAllBytes("/RomFS/script/main.lua");
        LuaDecompiler.Decompile(updatedMainBytes).Should().Contain("local x = 99");
        fs.ReadAllBytes("/RomFS/script/sub/menu_common.lua").Should().Equal(commonCompiled);
    }

    [Fact]
    public async Task ScriptsViewModel_SharesMessagesViewModelAndCommitsMessageEdits()
    {
        var fs = new InMemoryFileSystem();

        var mainMsg = new MessageBin();
        mainMsg.Strings.Add(new MessageBinStringEntry { Hash = 0x12345678, Entry = "Original", Unknown = 0 });

        var farc = new Farc();
        farc.WriteAllBytes("/main.bin", mainMsg.ToByteArray());
        await farc.Save("/RomFS/message_us.bin", fs);
        fs.WriteAllText("/RomFS/message_us.lst", "main.bin");

        using var messagesVm = new PsmdMessagesViewModel(fs);
        var scriptsVm = new PsmdScriptsViewModel(fs, messagesVm);

        scriptsVm.Messages.Should().BeSameAs(messagesVm);

        var entries = await messagesVm.GetMessageEntriesAsync();
        entries.Should().ContainSingle().Which.Should().Be("/main.bin");

        var (rows, entryPath) = await scriptsVm.LoadScriptMessagesAsync("/RomFS/script/main.lua");
        entryPath.Should().Be("/main.bin");
        rows.Should().ContainSingle();

        rows[0].Entry = "Updated";
        scriptsVm.MarkMessageModified("/RomFS/message_us.bin", entryPath!, rows[0]);
        await scriptsVm.CommitModifiedScriptsAsync();

        var reloaded = await messagesVm.LoadMessagesAsync("/main.bin", "/RomFS/message_us.bin");
        reloaded.Should().ContainSingle().Which.Entry.Should().Be("Updated");
    }
}
