using AwesomeAssertions;
using SkyEditor.Lua51;
using Xunit;

namespace SkyEditor.Lua51.Tests;

public class LuaControlFlowTests
{
    [Fact]
    public void RoundTrip_DoEndBlocksAndShadowing()
    {
        const string source = """
            local x = 1
            do
              local x = 2
              print(x)
            end
            print(x)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Be("local x = 1\\r\\ndo\\r\\n  local x = 2\\r\\n  print(x)\\r\\nend\\r\\nprint(x)\\r\\n");
    }

    [Fact]
    public void RoundTrip_NestedIfElseIfAndComplexConditions()
    {
        const string source = """
            local function classify(a, b, c, d)
              if (a and b) or (c and d) then
                if b > 10 then
                  return "high"
                elseif b > 0 then
                  return "mid"
                else
                  return "low"
                end
              else
                return "none"
              end
            end
            return classify(true, 5, false, true)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("if a and b or c and d then");
        decompiled.Should().Contain("\"high\"");
        decompiled.Should().Contain("\"mid\"");
        decompiled.Should().Contain("\"low\"");
        decompiled.Should().Contain("\"none\"");
    }

    [Fact]
    public void RoundTrip_NumericForWithNegativeStepAndBreak()
    {
        const string source = """
            local sum = 0
            for i = 20, 1, -3 do
              if i < 10 then
                break
              end
              sum = sum + i
            end
            return sum
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("for i = 20, 1, -3 do");
        decompiled.Should().Contain("break");
        decompiled.Should().Contain("return sum");
    }

    [Fact]
    public void RoundTrip_NestedNumericAndGenericForLoops()
    {
        const string source = """
            local total = 0
            for i = 1, 3 do
              for j = 1, 4 do
                total = total + i * j
              end
            end
            for idx, val in ipairs({ 10, 20, 30 }) do
              if idx == 2 then
                break
              end
              total = total + val
            end
            return total
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("for i = 1, 3 do");
        decompiled.Should().Contain("for j = 1, 4 do");
        decompiled.Should().Contain("for idx, val in ipairs");
        decompiled.Should().Contain("break");
    }

    [Fact]
    public void RoundTrip_RepeatUntilReferencingBodyLocal()
    {
        const string source = """
            local n = 5
            repeat
              local step = n - 1
              n = step
            until step <= 0
            return n
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("repeat");
        decompiled.Should().Contain("local step = n - 1");
        decompiled.Should().Contain("until step <= 0");
    }

    [Fact]
    public void RoundTrip_WhileTrueWithBreak()
    {
        const string source = """
            local count = 0
            while true do
              count = count + 1
              if count >= 5 then
                break
              end
            end
            return count
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("while true do");
        decompiled.Should().Contain("break");
        decompiled.Should().Contain("return count");
    }

    [Fact]
    public void RoundTrip_MultipleReturnsAndTailCall()
    {
        const string source = """
            local function helper(x)
              return x, x + 1, x + 2
            end
            local function forward(x)
              return helper(x)
            end
            local function emptyReturn(flag)
              if flag then
                return
              end
              return 1
            end
            return forward(10), emptyReturn(true)
            """;

        byte[] bytecode = LuaCompiler.Compile(source);
        string decompiled = LuaDecompiler.Decompile(bytecode);

        decompiled.Should().Contain("return x, x + 1, x + 2");
        decompiled.Should().Contain("return helper(x)");
        decompiled.Should().Contain("return");
    }
}
