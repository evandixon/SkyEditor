using AwesomeAssertions;
using SkyEditor.Lua51;
using Xunit;

namespace SkyEditor.Lua51.Tests;

public class LuaExpressionAndOperatorTests
{
    [Fact]
    public void RoundTrip_ArithmeticAndUnaryOperators()
    {
        const string source = """
            local function calc(a, b)
              local add = a + b
              local sub = a - b
              local mul = a * b
              local div = a / b
              local mod = a % b
              local pow = a ^ b
              local neg = -a
              return add, sub, mul, div, mod, pow, neg
            end
            return calc(10, 3)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("a + b");
        decompiled.Should().Contain("a - b");
        decompiled.Should().Contain("a * b");
        decompiled.Should().Contain("a / b");
        decompiled.Should().Contain("a % b");
        decompiled.Should().Contain("a ^ b");
        decompiled.Should().Contain("-a");
    }

    [Fact]
    public void RoundTrip_ConstantFolding()
    {
        const string source = """
            local a = 1 + 2 * 3
            local b = (1 + 2) * 3
            local c = 2 ^ 3
            local d = -(-5)
            local e = 10 % 3
            return a, b, c, d, e
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("local a = 7");
        decompiled.Should().Contain("local b = 9");
        decompiled.Should().Contain("local c = 8");
        decompiled.Should().Contain("local d = 5");
        decompiled.Should().Contain("local e = 1");
    }

    [Fact]
    public void RoundTrip_LengthNotAndConcat()
    {
        const string source = """
            local function f(s, t, flag)
              local n = #t
              local inv = not flag
              local joined = s .. "-" .. "end"
              return n, inv, joined
            end
            return f("start", { 1, 2, 3 }, false)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("#t");
        decompiled.Should().Contain("not flag");
        decompiled.Should().Contain("s .. \"-\" .. \"end\"");
    }

    [Fact]
    public void RoundTrip_ComparisonOperatorsInConditions()
    {
        const string source = """
            local function cmp(a, b)
              if a == b then return 1 end
              if a ~= b then return 2 end
              if a < b then return 3 end
              if a <= b then return 4 end
              if a > b then return 5 end
              if a >= b then return 6 end
              return 0
            end
            return cmp(1, 2)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("a == b");
        decompiled.Should().Contain("a ~= b");
        decompiled.Should().Contain("a < b");
        decompiled.Should().Contain("a <= b");
        decompiled.Should().Contain("b < a"); // > compiles as LT with swapped operands or >
        decompiled.Should().Contain("return 6");
    }

    [Fact]
    public void RoundTrip_BooleanValueExpressionsAndShortCircuit()
    {
        const string source = """
            local function logic(a, b, c)
              local eq = a == b
              local lt = a < b
              local fallback = a or b
              local guard = a and b
              local ternary = a and b or c
              return eq, lt, fallback, guard, ternary
            end
            return logic(1, 2, 3)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("a == b");
        decompiled.Should().Contain("a < b");
        decompiled.Should().Contain("a or b");
        decompiled.Should().Contain("a and b");
        decompiled.Should().Contain("a and b or c");
    }

    [Fact]
    public void RoundTrip_OperatorPrecedence()
    {
        const string source = """
            local function prec(a, b, c)
              local x = a ^ b ^ c
              local y = -a ^ 2
              local z = (a + b) * c
              return x, y, z
            end
            return prec(2, 3, 2)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("a ^ b ^ c");
        decompiled.Should().Contain("-a ^ 2");
        decompiled.Should().Contain("(a + b) * c");
    }
}
