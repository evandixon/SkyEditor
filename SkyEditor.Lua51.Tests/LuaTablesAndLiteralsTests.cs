using AwesomeAssertions;
using SkyEditor.Lua51;
using Xunit;

namespace SkyEditor.Lua51.Tests;

public class LuaTablesAndLiteralsTests
{
    [Fact]
    public void RoundTrip_TableConstructorsAndMultRetTrailing()
    {
        const string source = """
            local function pair()
              return 30, 40
            end
            local empty = {}
            local arr = { 10, 20, pair() }
            local mixed = { 1, name = "sky", ["x-y"] = true, [5] = nil }
            mixed.nested = { inner = 42 }
            mixed.nested.inner = 43
            return empty, arr, mixed
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("local empty = {}");
        decompiled.Should().Contain("pair()");
        decompiled.Should().Contain("[\"name\"] = \"sky\"");
        decompiled.Should().Contain("[\"x-y\"] = true");
        decompiled.Should().Contain("mixed.nested.inner = 43");
    }

    [Fact]
    public void RoundTrip_NumberFormatsAndConstantDeduplication()
    {
        const string source = """
            local a = 0
            local b = -0
            local c = 1.5
            local d = 1e4
            local e = 2.5e-2
            local f = 0x1A
            local g = 0Xff
            local s1 = "dup"
            local s2 = "dup"
            return a, b, c, d, e, f, g, s1, s2
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("1.5");
        decompiled.Should().Contain("10000");
        decompiled.Should().Contain("0.025");
        decompiled.Should().Contain("26");
        decompiled.Should().Contain("255");
        decompiled.Should().Contain("\"dup\"");
    }

    [Fact]
    public void RoundTrip_StringsEscapesLongBracketsAndComments()
    {
        const string source = """
            -- single line comment
            --[[ block comment
                 spanning multiple lines ]]
            --[=[ nested-style comment [[ignored]] ]=]
            local s1 = 'single\t\'quoted\''
            local s2 = "esc:\a\b\f\r\v\\\""
            local s3 = "decimal:\065\066\067"
            local s4 = [[
            first line stripped newline
            second line]]
            local s5 = [==[level 2 [=[inner]=] text]==]
            return s1, s2, s3, s4, s5
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("single\\t'quoted'");
        decompiled.Should().Contain("decimal:ABC");
        decompiled.Should().Contain("first line stripped newline");
        decompiled.Should().Contain("level 2 [=[inner]=] text");
    }
}
