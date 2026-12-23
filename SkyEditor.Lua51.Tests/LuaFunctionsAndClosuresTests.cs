using AwesomeAssertions;
using SkyEditor.Lua51;
using Xunit;

namespace SkyEditor.Lua51.Tests;

public class LuaFunctionsAndClosuresTests
{
    [Fact]
    public void RoundTrip_VarargTopLevelAndFunction()
    {
        const string source = """
            local top1, top2 = ...
            local function collect(first, ...)
              local second, third = ...
              return first, second, third, ...
            end
            return collect(top1, top2, "extra")
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("local top1, top2 = ...");
        decompiled.Should().Contain("local second, third = ...");
        decompiled.Should().Contain("return first, second, third, ...");
    }

    [Fact]
    public void RoundTrip_MultipleAssignmentSwapAndLhsConflict()
    {
        const string source = """
            local a, b = 1, 2
            a, b = b, a
            local t = { 10, 20 }
            local i = 1
            t[i], i = 99, 2
            return a, b, t[1], i
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("a, b = b, a");
        decompiled.Should().Contain("t[i], i = 99, 2");
    }

    [Fact]
    public void RoundTrip_MultiLevelClosuresAndLoopUpvalueCapture()
    {
        const string source = """
            local function outer(x)
              local y = x + 1
              return function(z)
                y = y + z
                return function()
                  return x + y + z
                end
              end
            end

            local funcs = {}
            for i = 1, 3 do
              local captured = i * 10
              funcs[i] = function()
                return captured
              end
            end
            return outer(1)(2)(), funcs[2]()
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("y = y + z");
        decompiled.Should().Contain("return x + y + z");
        decompiled.Should().Contain("return captured");
    }

    [Fact]
    public void RoundTrip_DottedAndColonFunctionDefinitionsAndSugar()
    {
        const string source = """
            local M = { sub = {} }
            function M.sub.add(a, b)
              return a + b
            end
            function M.sub:scale(factor)
              return self.value * factor
            end
            local msg = print "hello"
            local tbl = M.sub.add { 1, 2 }
            return M.sub:scale(3), msg, tbl
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("function M.sub.add(a, b)");
        decompiled.Should().Contain("function M.sub:scale(factor)");
        decompiled.Should().Contain("self.value * factor");
        decompiled.Should().Contain("print(\"hello\")");
        decompiled.Should().Contain("M.sub:scale(3)");
    }

    [Fact]
    public void RoundTrip_RecursiveLocalFunction()
    {
        const string source = """
            local function fact(n)
              if n <= 1 then
                return 1
              end
              return n * fact(n - 1)
            end
            return fact(5)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("local function fact(n)");
        decompiled.Should().Contain("n * fact(n - 1)");
    }
}
