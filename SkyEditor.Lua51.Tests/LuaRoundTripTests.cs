using AwesomeAssertions;
using SkyEditor.Lua51;
using Xunit;

namespace SkyEditor.Lua51.Tests;

public class LuaRoundTripTests
{
    [Fact]
    public void HeaderMatchesLua51LittleEndian32Bit()
    {
        byte[] bytecode = LuaCompiler.Compile("return 1");

        bytecode.Length.Should().BeGreaterThan(12);
        bytecode[0..12].Should().Equal(
            0x1B, (byte)'L', (byte)'u', (byte)'a',
            0x51, 0x00, 0x01, 0x04, 0x04, 0x04, 0x08, 0x00);
    }

    [Fact]
    public void RoundTrip_BasicFunctionsAndLocals()
    {
        const string source = """
            local function add(a, b)
              return a + b
            end
            local result = add(2, 3)
            print(result)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("local add = function(a, b)");
        decompiled.Should().Contain("return a + b");
        decompiled.Should().Contain("local result = add(2, 3)");
        decompiled.Should().Contain("print(result)");
    }

    [Fact]
    public void RoundTrip_ControlFlow()
    {
        const string source = """
            local function test(x)
              if x < 0 then
                return -1
              elseif x == 0 then
                return 0
              else
                local sum = 0
                for i = 1, x do
                  sum = sum + i
                end
                return sum
              end
            end
            return test(5)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("if x < 0 then");
        decompiled.Should().Contain("elseif x == 0 then");
        decompiled.Should().Contain("for i = 1, x do");
        decompiled.Should().Contain("return sum");
    }

    [Fact]
    public void RoundTrip_WhileRepeatAndBreak()
    {
        const string source = """
            local i = 0
            while i < 10 do
              i = i + 1
              if i == 5 then
                break
              end
            end
            repeat
              i = i - 1
            until i <= 0
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("while i < 10 do");
        decompiled.Should().Contain("break");
        decompiled.Should().Contain("repeat");
        decompiled.Should().Contain("until i <= 0");
    }

    [Fact]
    public void RoundTrip_GenericForAndTables()
    {
        const string source = """
            local t = { a = 1, b = "hello", [10] = true }
            for k, v in pairs(t) do
              print(k, v)
            end
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("pairs(t)");
        decompiled.Should().Contain("print(k, v)");
    }

    [Fact]
    public void RoundTrip_ClosuresUpvaluesAndMethods()
    {
        const string source = """
            local function makeCounter(start)
              local count = start
              return function()
                count = count + 1
                return count
              end
            end
            local obj = {}
            function obj:greet(name)
              return self, name
            end
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("count = count + 1");
        decompiled.Should().Contain("function obj:greet(name)");
    }

    [Fact]
    public void RoundTrip_StringsAndHexNumbers()
    {
        const string source = """
            local a = "line1\nline2\t\065"
            local b = [=[long [[string]] here]=]
            local c = 0xFF
            print(a, b, c)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("line1");
        decompiled.Should().Contain("line2\tA");
        decompiled.Should().Contain("long [[string]] here");
        decompiled.Should().Contain("255");
    }

    [Fact]
    public void RoundTrip_LargeTableSetList()
    {
        var items = string.Join(", ", Enumerable.Range(1, 120));
        string source = $"local t = {{{items}}}\nreturn t[120]";

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("120");
        decompiled.Should().Contain("return t[120]");
    }

    [Fact]
    public void Compile_SyntaxErrorThrowsLuaCompileException()
    {
        const string badSource = "local x = \nif true then";
        var act = () => LuaCompiler.Compile(badSource, "@bad.lua");

        var ex = act.Should().Throw<LuaCompileException>().Which;
        ex.ChunkName.Should().Be("@bad.lua");
        ex.LineNumber.Should().Be(2);
    }

    [Fact]
    public void Compile_StripDebugInfoProducesSmallerBytecode()
    {
        const string source = "local myVar = 42\nreturn myVar";
        byte[] normal = LuaCompiler.Compile(source, "@test.lua", new LuaCompileOptions { StripDebugInfo = false });
        byte[] stripped = LuaCompiler.Compile(source, "@test.lua", new LuaCompileOptions { StripDebugInfo = true });

        stripped.Length.Should().BeLessThan(normal.Length);
    }
}
