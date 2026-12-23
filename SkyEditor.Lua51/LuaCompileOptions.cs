namespace SkyEditor.Lua51;

/// <summary>
/// Exception thrown when Lua 5.1 source code fails to lex, parse, or compile.
/// </summary>
public sealed class LuaCompileException : Exception
{
    public LuaCompileException(string message, string chunkName, int lineNumber)
        : base(message)
    {
        ChunkName = chunkName;
        LineNumber = lineNumber;
    }

    public string ChunkName { get; }
    public int LineNumber { get; }
}

/// <summary>
/// Options controlling Lua 5.1 bytecode generation.
/// </summary>
public sealed class LuaCompileOptions
{
    /// <summary>
    /// Gets or sets whether debug information (line numbers, local variable names, upvalue names) is stripped.
    /// Default is <c>false</c> (matching <c>luac5.1.exe</c> default).
    /// </summary>
    public bool StripDebugInfo { get; set; }

    /// <summary>
    /// Gets or sets the size in bytes of <c>size_t</c> in the bytecode header and string lengths.
    /// Default is <c>4</c> (32-bit, matching PSMD and 32-bit <c>luac5.1.exe</c>).
    /// </summary>
    public int SizeTSize { get; set; } = 4;
}
