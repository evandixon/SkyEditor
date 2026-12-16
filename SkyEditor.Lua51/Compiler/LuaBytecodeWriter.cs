using System.Buffers.Binary;

namespace SkyEditor.Lua51.Compiler;

/// <summary>
/// Serializes a compiled <see cref="LuaProto"/> tree into Lua 5.1 binary chunk format (matching ldump.c).
/// </summary>
internal static class LuaBytecodeWriter
{
    private const byte LUAC_VERSION = 0x51;
    private const byte LUAC_FORMAT = 0x00;

    public static byte[] Write(LuaProto root, LuaCompileOptions options)
    {
        if (options.SizeTSize is not (4 or 8))
        {
            throw new ArgumentOutOfRangeException(nameof(options), "SizeTSize must be 4 or 8.");
        }

        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);

        WriteHeader(writer, options.SizeTSize);
        WriteFunction(writer, root, null, options);

        return ms.ToArray();
    }

    private static void WriteHeader(BinaryWriter writer, int sizeTSize)
    {
        // "\x1bLua"
        writer.Write((byte)0x1B);
        writer.Write((byte)'L');
        writer.Write((byte)'u');
        writer.Write((byte)'a');
        writer.Write(LUAC_VERSION);
        writer.Write(LUAC_FORMAT);
        writer.Write((byte)1); // Little endian
        writer.Write((byte)sizeof(int));
        writer.Write((byte)sizeTSize);
        writer.Write((byte)sizeof(uint)); // sizeof(Instruction)
        writer.Write((byte)sizeof(double)); // sizeof(lua_Number)
        writer.Write((byte)0); // Integral = false (IEEE 754 double)
    }

    private static void WriteFunction(BinaryWriter writer, LuaProto f, LuaString? parentSource, LuaCompileOptions options)
    {
        bool strip = options.StripDebugInfo;
        WriteString(writer, ReferenceEquals(f.Source, parentSource) || strip ? null : f.Source, options.SizeTSize);
        WriteInt(writer, f.LineDefined);
        WriteInt(writer, f.LastLineDefined);
        writer.Write(f.Nups);
        writer.Write(f.NumParams);
        writer.Write(f.IsVararg);
        writer.Write(f.MaxStackSize);

        // Code
        WriteInt(writer, f.Code.Count);
        foreach (uint insn in f.Code)
        {
            WriteUInt(writer, insn);
        }

        // Constants
        WriteInt(writer, f.K.Count);
        foreach (var k in f.K)
        {
            writer.Write((byte)k.Type);
            switch (k.Type)
            {
                case LuaValueType.Nil:
                    break;
                case LuaValueType.Boolean:
                    writer.Write((byte)(k.BooleanValue ? 1 : 0));
                    break;
                case LuaValueType.Number:
                    WriteDouble(writer, k.NumberValue);
                    break;
                case LuaValueType.String:
                    WriteString(writer, k.StringValue, options.SizeTSize);
                    break;
            }
        }

        // Child prototypes
        WriteInt(writer, f.P.Count);
        foreach (var child in f.P)
        {
            WriteFunction(writer, child, f.Source, options);
        }

        // Debug info
        int lineCount = strip ? 0 : f.LineInfo.Count;
        WriteInt(writer, lineCount);
        for (int i = 0; i < lineCount; i++)
        {
            WriteInt(writer, f.LineInfo[i]);
        }

        int locCount = strip ? 0 : f.LocVars.Count;
        WriteInt(writer, locCount);
        for (int i = 0; i < locCount; i++)
        {
            WriteString(writer, f.LocVars[i].VarName, options.SizeTSize);
            WriteInt(writer, f.LocVars[i].StartPc);
            WriteInt(writer, f.LocVars[i].EndPc);
        }

        int upvalCount = strip ? 0 : f.Upvalues.Count;
        WriteInt(writer, upvalCount);
        for (int i = 0; i < upvalCount; i++)
        {
            WriteString(writer, f.Upvalues[i], options.SizeTSize);
        }
    }

    private static void WriteString(BinaryWriter writer, LuaString? s, int sizeTSize)
    {
        if (s is null)
        {
            WriteSizeT(writer, 0, sizeTSize);
            return;
        }

        ulong size = (ulong)s.Bytes.Length + 1;
        WriteSizeT(writer, size, sizeTSize);
        writer.Write(s.Bytes);
        writer.Write((byte)0);
    }

    private static void WriteSizeT(BinaryWriter writer, ulong value, int sizeTSize)
    {
        if (sizeTSize == 4)
        {
            Span<byte> buf = stackalloc byte[4];
            BinaryPrimitives.WriteUInt32LittleEndian(buf, (uint)value);
            writer.Write(buf);
        }
        else
        {
            Span<byte> buf = stackalloc byte[8];
            BinaryPrimitives.WriteUInt64LittleEndian(buf, value);
            writer.Write(buf);
        }
    }

    private static void WriteInt(BinaryWriter writer, int value)
    {
        Span<byte> buf = stackalloc byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(buf, value);
        writer.Write(buf);
    }

    private static void WriteUInt(BinaryWriter writer, uint value)
    {
        Span<byte> buf = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(buf, value);
        writer.Write(buf);
    }

    private static void WriteDouble(BinaryWriter writer, double value)
    {
        Span<byte> buf = stackalloc byte[8];
        BinaryPrimitives.WriteDoubleLittleEndian(buf, value);
        writer.Write(buf);
    }
}
