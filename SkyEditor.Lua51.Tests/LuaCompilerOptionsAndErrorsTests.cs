using System.Text;
using AwesomeAssertions;
using SkyEditor.Lua51;
using Xunit;

namespace SkyEditor.Lua51.Tests;

public class LuaCompilerOptionsAndErrorsTests
{
    [Fact]
    public void Compile_SizeTSize8Writes64BitHeaderAndRoundTrips()
    {
        const string source = "local msg = \"hello\"\nreturn msg";
        byte[] bytecode = LuaCompiler.Compile(source, "@size8.lua", new LuaCompileOptions { SizeTSize = 8 });

        bytecode[8].Should().Be(8);
        string decompiled = LuaDecompiler.Decompile(bytecode);
        decompiled.Should().Contain("local msg = \"hello\"");
        decompiled.Should().Contain("return msg");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(16)]
    public void Compile_InvalidSizeTSizeThrowsArgumentOutOfRangeException(int invalidSize)
    {
        var act = () => LuaCompiler.Compile("return 1", "chunk", new LuaCompileOptions { SizeTSize = invalidSize });
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Compile_NullArgumentsThrowArgumentNullException()
    {
        var nullString = () => LuaCompiler.Compile((string)null!);
        var nullBytes = () => LuaCompiler.Compile((byte[])null!);
        var nullChunk = () => LuaCompiler.Compile("return 1", null!);

        nullString.Should().Throw<ArgumentNullException>();
        nullBytes.Should().Throw<ArgumentNullException>();
        nullChunk.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Compile_RawBytesOverloadMatchesStringOverload()
    {
        const string source = "local x = 10\nreturn x * 2";
        byte[] fromString = LuaCompiler.Compile(source, "@bytes.lua");
        byte[] fromBytes = LuaCompiler.Compile(Encoding.UTF8.GetBytes(source), "@bytes.lua");

        fromBytes.Should().Equal(fromString);
    }

    [Fact]
    public void Compile_StrippedBytecodeCanStillBeDecompiled()
    {
        const string source = "local x = 1 + 2\nreturn x";
        byte[] stripped = LuaCompiler.Compile(source, "@stripped.lua", new LuaCompileOptions { StripDebugInfo = true });

        string decompiled = LuaDecompiler.Decompile(stripped);
        decompiled.Should().Contain("return 3");
    }

    [Theory]
    [InlineData("local s = \"unterminated", 1)]
    [InlineData("local s = [[unterminated\nline2", 2)]
    [InlineData("local x = (1 + 2\nreturn x", 2)]
    [InlineData("break", 1)]
    [InlineData("local n = 0x", 1)]
    [InlineData("local n = 1e", 1)]
    public void Compile_InvalidSyntaxThrowsLuaCompileExceptionWithLineInfo(string badSource, int expectedLine)
    {
        var act = () => LuaCompiler.Compile(badSource, "@err.lua");

        var ex = act.Should().Throw<LuaCompileException>().Which;
        ex.ChunkName.Should().Be("@err.lua");
        ex.LineNumber.Should().Be(expectedLine);
    }

    [Fact]
    public void Compile_TooManyLocalVariablesThrowsLuaCompileException()
    {
        var sb = new StringBuilder();
        for (int i = 0; i <= 200; i++)
        {
            sb.AppendLine($"local v{i} = {i}");
        }

        var act = () => LuaCompiler.Compile(sb.ToString(), "@locals.lua");
        act.Should().Throw<LuaCompileException>()
            .Which.Message.Should().Contain("local variables");
    }

    [Fact]
    public void Compile_TooManyUpvaluesThrowsLuaCompileException()
    {
        var sb = new StringBuilder();
        for (int i = 0; i <= 60; i++)
        {
            sb.AppendLine($"local v{i} = {i}");
        }
        sb.AppendLine("return function()");
        sb.Append("  return ");
        sb.Append(string.Join(" + ", Enumerable.Range(0, 61).Select(i => $"v{i}")));
        sb.AppendLine();
        sb.AppendLine("end");

        var act = () => LuaCompiler.Compile(sb.ToString(), "@upvals.lua");
        act.Should().Throw<LuaCompileException>()
            .Which.Message.Should().Contain("upvalues");
    }

    [Fact]
    public void Compile_TooManySyntaxLevelsThrowsLuaCompileException()
    {
        string deeplyNested = "return " + new string('(', 205) + "1" + new string(')', 205);

        var act = () => LuaCompiler.Compile(deeplyNested, "@depth.lua");
        act.Should().Throw<LuaCompileException>()
            .Which.Message.Should().Contain("syntax levels");
    }
}
