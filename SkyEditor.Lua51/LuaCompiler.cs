using System.Text;
using SkyEditor.Lua51.Compiler;

namespace SkyEditor.Lua51;

/// <summary>
/// Compiles Lua 5.1 source code into Lua 5.1 bytecode.
/// </summary>
public static class LuaCompiler
{
    /// <summary>
    /// Compiles Lua 5.1 source code into a Lua 5.1 binary chunk.
    /// </summary>
    /// <param name="source">The Lua 5.1 source code.</param>
    /// <param name="chunkName">Optional chunk name stored in debug info (e.g. <c>"@script.lua"</c>).</param>
    /// <param name="options">Optional compilation options.</param>
    /// <returns>The compiled Lua 5.1 bytecode.</returns>
    public static byte[] Compile(string source, string chunkName = "chunk", LuaCompileOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        return Compile(Encoding.UTF8.GetBytes(source), chunkName, options);
    }

    /// <summary>
    /// Compiles raw Lua 5.1 source bytes into a Lua 5.1 binary chunk.
    /// </summary>
    /// <param name="sourceBytes">The raw Lua 5.1 source bytes.</param>
    /// <param name="chunkName">Optional chunk name stored in debug info (e.g. <c>"@script.lua"</c>).</param>
    /// <param name="options">Optional compilation options.</param>
    /// <returns>The compiled Lua 5.1 bytecode.</returns>
    public static byte[] Compile(byte[] sourceBytes, string chunkName = "chunk", LuaCompileOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(sourceBytes);
        ArgumentNullException.ThrowIfNull(chunkName);

        options ??= new LuaCompileOptions();
        LuaProto proto = LuaParser.Parse(sourceBytes, chunkName);
        return LuaBytecodeWriter.Write(proto, options);
    }
}
