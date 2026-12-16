using System.Text;

namespace SkyEditor.Lua51.Compiler;

internal static class LuaLimits
{
    public const int MAX_INT = int.MaxValue - 2;
    public const int LUAI_MAXVARS = 200;
    public const int LUAI_MAXUPVALUES = 60;
    public const int LUAI_MAXCCALLS = 200;
    public const int MAXSTACK = 250;
    public const int LUA_MULTRET = -1;
    public const int NO_JUMP = -1;

    // Vararg flags from lobject.h
    public const byte VARARG_HASARG = 1;
    public const byte VARARG_ISVARARG = 2;
    public const byte VARARG_NEEDSARG = 4;
}

internal enum LuaValueType : byte
{
    Nil = 0,
    Boolean = 1,
    Number = 3,
    String = 4
}

internal sealed class LuaString : IEquatable<LuaString>
{
    public LuaString(byte[] bytes)
    {
        Bytes = bytes;
    }

    public byte[] Bytes { get; }

    public static LuaString FromUtf8(string text) => new(Encoding.UTF8.GetBytes(text));

    public override string ToString() => Encoding.UTF8.GetString(Bytes);

    public bool Equals(LuaString? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        return Bytes.AsSpan().SequenceEqual(other.Bytes);
    }

    public override bool Equals(object? obj) => obj is LuaString other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.AddBytes(Bytes);
        return hash.ToHashCode();
    }
}

internal readonly struct LuaValue : IEquatable<LuaValue>
{
    public LuaValueType Type { get; }
    public bool BooleanValue { get; }
    public double NumberValue { get; }
    public LuaString? StringValue { get; }

    private LuaValue(LuaValueType type, bool boolVal, double numVal, LuaString? strVal)
    {
        Type = type;
        BooleanValue = boolVal;
        NumberValue = numVal;
        StringValue = strVal;
    }

    public static LuaValue Nil => new(LuaValueType.Nil, false, 0, null);
    public static LuaValue FromBoolean(bool b) => new(LuaValueType.Boolean, b, 0, null);
    public static LuaValue FromNumber(double n) => new(LuaValueType.Number, false, n, null);
    public static LuaValue FromString(LuaString s) => new(LuaValueType.String, false, 0, s);

    public bool Equals(LuaValue other)
    {
        if (Type != other.Type) return false;
        return Type switch
        {
            LuaValueType.Nil => true,
            LuaValueType.Boolean => BooleanValue == other.BooleanValue,
            // Lua 5.1 luai_numeq: -0.0 == +0.0, NaN != NaN
            LuaValueType.Number => NumberValue == other.NumberValue,
            LuaValueType.String => Equals(StringValue, other.StringValue),
            _ => false
        };
    }

    public override bool Equals(object? obj) => obj is LuaValue other && Equals(other);

    public override int GetHashCode()
    {
        return Type switch
        {
            LuaValueType.Nil => 0,
            LuaValueType.Boolean => HashCode.Combine(Type, BooleanValue),
            // Normalize -0.0 to +0.0 so hash matches equality
            LuaValueType.Number => HashCode.Combine(Type, NumberValue == 0.0 ? 0.0 : NumberValue),
            LuaValueType.String => HashCode.Combine(Type, StringValue),
            _ => 0
        };
    }
}

internal sealed class LocVar
{
    public required LuaString VarName { get; init; }
    public int StartPc { get; set; }
    public int EndPc { get; set; }
}

internal sealed class LuaProto
{
    public List<LuaValue> K { get; } = [];
    public List<uint> Code { get; } = [];
    public List<LuaProto> P { get; } = [];
    public List<int> LineInfo { get; } = [];
    public List<LocVar> LocVars { get; } = [];
    public List<LuaString> Upvalues { get; } = [];
    public LuaString? Source { get; set; }
    public int LineDefined { get; set; }
    public int LastLineDefined { get; set; }
    public byte Nups { get; set; }
    public byte NumParams { get; set; }
    public byte IsVararg { get; set; }
    public byte MaxStackSize { get; set; }
}
