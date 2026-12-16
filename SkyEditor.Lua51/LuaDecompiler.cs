using System.Text;
using unluac.decompile;
using unluac.parse;
using unluacNet;

namespace SkyEditor.Lua51;

/// <summary>
/// Decompiles Lua 5.1 bytecode into Lua source code using unluac.net.
/// </summary>
public static class LuaDecompiler
{
    /// <summary>
    /// Decompiles a compiled Lua 5.1 bytecode chunk into Lua source code.
    /// </summary>
    /// <param name="compiledScript">The raw bytes of the compiled Lua 5.1 chunk.</param>
    /// <returns>The decompiled Lua source code.</returns>
    public static string Decompile(byte[] compiledScript)
    {
        ArgumentNullException.ThrowIfNull(compiledScript);

        var fileData = new ByteBuffer(compiledScript);
        var header = new BHeader(fileData);
        var function = header.function.parse(fileData, header);

        var decompiler = new Decompiler(function);
        decompiler.decompile();

        var output = new StringOutput();
        decompiler.print(output);
        return output.GetOutput();
    }

    private sealed class StringOutput : OutputProvider
    {
        private readonly StringBuilder output = new();

        public void print(string s)
        {
            output.Append(s);
        }

        public void println()
        {
            output.AppendLine();
        }

        public string GetOutput() => output.ToString();
    }
}
