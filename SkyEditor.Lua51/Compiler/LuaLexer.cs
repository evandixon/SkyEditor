using System.Globalization;
using System.Text;

namespace SkyEditor.Lua51.Compiler;

internal static class TokenKind
{
    public const int FIRST_RESERVED = 257;

    // Reserved words (must match order in ReservedWords)
    public const int TK_AND = FIRST_RESERVED;
    public const int TK_BREAK = FIRST_RESERVED + 1;
    public const int TK_DO = FIRST_RESERVED + 2;
    public const int TK_ELSE = FIRST_RESERVED + 3;
    public const int TK_ELSEIF = FIRST_RESERVED + 4;
    public const int TK_END = FIRST_RESERVED + 5;
    public const int TK_FALSE = FIRST_RESERVED + 6;
    public const int TK_FOR = FIRST_RESERVED + 7;
    public const int TK_FUNCTION = FIRST_RESERVED + 8;
    public const int TK_IF = FIRST_RESERVED + 9;
    public const int TK_IN = FIRST_RESERVED + 10;
    public const int TK_LOCAL = FIRST_RESERVED + 11;
    public const int TK_NIL = FIRST_RESERVED + 12;
    public const int TK_NOT = FIRST_RESERVED + 13;
    public const int TK_OR = FIRST_RESERVED + 14;
    public const int TK_REPEAT = FIRST_RESERVED + 15;
    public const int TK_RETURN = FIRST_RESERVED + 16;
    public const int TK_THEN = FIRST_RESERVED + 17;
    public const int TK_TRUE = FIRST_RESERVED + 18;
    public const int TK_UNTIL = FIRST_RESERVED + 19;
    public const int TK_WHILE = FIRST_RESERVED + 20;

    // Other terminal symbols
    public const int TK_CONCAT = FIRST_RESERVED + 21;
    public const int TK_DOTS = FIRST_RESERVED + 22;
    public const int TK_EQ = FIRST_RESERVED + 23;
    public const int TK_GE = FIRST_RESERVED + 24;
    public const int TK_LE = FIRST_RESERVED + 25;
    public const int TK_NE = FIRST_RESERVED + 26;
    public const int TK_NUMBER = FIRST_RESERVED + 27;
    public const int TK_NAME = FIRST_RESERVED + 28;
    public const int TK_STRING = FIRST_RESERVED + 29;
    public const int TK_EOS = FIRST_RESERVED + 30;
}

internal struct Token
{
    public int Kind;
    public double NumberValue;
    public LuaString? StringValue;
}

internal sealed class LuaLexer
{
    private const int EOZ = -1;

    private static readonly string[] TokenNames =
    [
        "and", "break", "do", "else", "elseif",
        "end", "false", "for", "function", "if",
        "in", "local", "nil", "not", "or", "repeat",
        "return", "then", "true", "until", "while",
        "..", "...", "==", ">=", "<=", "~=",
        "<number>", "<name>", "<string>", "<eof>"
    ];

    private static readonly Dictionary<string, int> ReservedMap = BuildReservedMap();

    private static Dictionary<string, int> BuildReservedMap()
    {
        var map = new Dictionary<string, int>(21, StringComparer.Ordinal);
        for (int i = 0; i <= TokenKind.TK_WHILE - TokenKind.FIRST_RESERVED; i++)
        {
            map[TokenNames[i]] = TokenKind.FIRST_RESERVED + i;
        }
        return map;
    }

    private readonly byte[] _input;
    private int _pos;
    private readonly List<byte> _buff = new(64);
    private int _current;

    public int LineNumber { get; private set; } = 1;
    public int LastLine { get; private set; } = 1;
    public Token T;
    public Token Lookahead;
    public LuaString Source { get; }
    public string ChunkName { get; }

    public LuaLexer(byte[] input, string chunkName)
    {
        _input = input;
        ChunkName = chunkName;
        Source = LuaString.FromUtf8(chunkName);
        Lookahead.Kind = TokenKind.TK_EOS;
        NextChar();
    }

    private int NextChar()
    {
        if (_pos >= _input.Length)
        {
            _current = EOZ;
        }
        else
        {
            _current = _input[_pos++];
        }
        return _current;
    }

    private void Save(int c) => _buff.Add((byte)c);

    private void SaveAndNext()
    {
        Save(_current);
        NextChar();
    }

    private bool CurrIsNewline() => _current is '\n' or '\r';

    private static bool IsDigit(int c) => c is >= '0' and <= '9';
    private static bool IsAlpha(int c) => c is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z');
    private static bool IsAlnum(int c) => IsAlpha(c) || IsDigit(c);
    private static bool IsSpace(int c) => c is ' ' or '\f' or '\n' or '\r' or '\t' or '\v';
    private static bool IsCntrl(int c) => c is (>= 0 and <= 0x1F) or 0x7F;

    public static string TokenToString(int token)
    {
        if (token < TokenKind.FIRST_RESERVED)
        {
            return IsCntrl(token) ? $"char({token})" : ((char)token).ToString();
        }
        return TokenNames[token - TokenKind.FIRST_RESERVED];
    }

    private string TxtToken(int token)
    {
        return token switch
        {
            TokenKind.TK_NAME or TokenKind.TK_STRING or TokenKind.TK_NUMBER =>
                Encoding.UTF8.GetString(_buff.ToArray()),
            _ => TokenToString(token)
        };
    }

    public void LexError(string msg, int token)
    {
        string full = $"{ChunkName}:{LineNumber}: {msg}";
        if (token != 0)
        {
            full = $"{full} near '{TxtToken(token)}'";
        }
        throw new LuaCompileException(full, ChunkName, LineNumber);
    }

    public void SyntaxError(string msg) => LexError(msg, T.Kind);

    public LuaString NewString(ReadOnlySpan<byte> bytes) => new(bytes.ToArray());

    private void IncLineNumber()
    {
        int old = _current;
        NextChar();
        if (CurrIsNewline() && _current != old)
        {
            NextChar();
        }
        if (++LineNumber >= LuaLimits.MAX_INT)
        {
            SyntaxError("chunk has too many lines");
        }
    }

    private bool CheckNext(string set)
    {
        if (_current == EOZ || !set.Contains((char)_current))
        {
            return false;
        }
        SaveAndNext();
        return true;
    }

    private void ReadNumeral(ref Token tok)
    {
        do
        {
            SaveAndNext();
        } while (IsDigit(_current) || _current == '.');

        if (CheckNext("Ee"))
        {
            CheckNext("+-");
        }

        while (IsAlnum(_current) || _current == '_')
        {
            SaveAndNext();
        }

        string text = Encoding.ASCII.GetString(_buff.ToArray());
        if (!TryParseLuaNumber(text, out double value))
        {
            LexError("malformed number", TokenKind.TK_NUMBER);
        }

        tok.NumberValue = value;
    }

    private static bool TryParseLuaNumber(string s, out double result)
    {
        result = 0;
        if (string.IsNullOrEmpty(s)) return false;

        if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            if (ulong.TryParse(s.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong hexVal))
            {
                result = hexVal;
                return true;
            }
            return false;
        }

        return double.TryParse(
            s,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent,
            CultureInfo.InvariantCulture,
            out result);
    }

    private int SkipSep()
    {
        int count = 0;
        int s = _current;
        SaveAndNext();
        while (_current == '=')
        {
            SaveAndNext();
            count++;
        }
        return _current == s ? count : -count - 1;
    }

    private void ReadLongString(ref Token tok, bool isString, int sep)
    {
        SaveAndNext(); // skip 2nd '['
        if (CurrIsNewline())
        {
            IncLineNumber();
        }

        for (;;)
        {
            switch (_current)
            {
                case EOZ:
                    LexError(isString ? "unfinished long string" : "unfinished long comment", TokenKind.TK_EOS);
                    break;
                case '[':
                    if (SkipSep() == sep)
                    {
                        SaveAndNext();
                        if (sep == 0)
                        {
                            LexError("nesting of [[...]] is deprecated", '[');
                        }
                    }
                    break;
                case ']':
                    if (SkipSep() == sep)
                    {
                        SaveAndNext();
                        goto done;
                    }
                    break;
                case '\n':
                case '\r':
                    Save('\n');
                    IncLineNumber();
                    if (!isString) _buff.Clear();
                    break;
                default:
                    if (isString) SaveAndNext();
                    else NextChar();
                    break;
            }
        }

    done:
        if (isString)
        {
            int trim = 2 + sep;
            int len = _buff.Count - 2 * trim;
            byte[] slice = new byte[len];
            _buff.CopyTo(trim, slice, 0, len);
            tok.StringValue = new LuaString(slice);
        }
    }

    private void ReadString(int del, ref Token tok)
    {
        SaveAndNext();
        while (_current != del)
        {
            switch (_current)
            {
                case EOZ:
                    LexError("unfinished string", TokenKind.TK_EOS);
                    continue;
                case '\n':
                case '\r':
                    LexError("unfinished string", TokenKind.TK_STRING);
                    continue;
                case '\\':
                    int c;
                    NextChar(); // do not save '\'
                    switch (_current)
                    {
                        case 'a': c = '\a'; break;
                        case 'b': c = '\b'; break;
                        case 'f': c = '\f'; break;
                        case 'n': c = '\n'; break;
                        case 'r': c = '\r'; break;
                        case 't': c = '\t'; break;
                        case 'v': c = '\v'; break;
                        case '\n':
                        case '\r':
                            Save('\n');
                            IncLineNumber();
                            continue;
                        case EOZ:
                            continue;
                        default:
                            if (!IsDigit(_current))
                            {
                                SaveAndNext();
                            }
                            else
                            {
                                int i = 0;
                                c = 0;
                                do
                                {
                                    c = 10 * c + (_current - '0');
                                    NextChar();
                                } while (++i < 3 && IsDigit(_current));

                                if (c > byte.MaxValue)
                                {
                                    LexError("escape sequence too large", TokenKind.TK_STRING);
                                }
                                Save(c);
                            }
                            continue;
                    }
                    Save(c);
                    NextChar();
                    continue;
                default:
                    SaveAndNext();
                    break;
            }
        }

        SaveAndNext(); // skip delimiter
        int len = _buff.Count - 2;
        byte[] slice = new byte[len];
        _buff.CopyTo(1, slice, 0, len);
        tok.StringValue = new LuaString(slice);
    }

    private int Lex(ref Token tok)
    {
        _buff.Clear();
        tok = default;

        for (;;)
        {
            switch (_current)
            {
                case '\n':
                case '\r':
                    IncLineNumber();
                    continue;
                case '-':
                    NextChar();
                    if (_current != '-') return '-';
                    NextChar();
                    if (_current == '[')
                    {
                        int sep = SkipSep();
                        _buff.Clear();
                        if (sep >= 0)
                        {
                            ReadLongString(ref tok, isString: false, sep);
                            _buff.Clear();
                            continue;
                        }
                    }
                    while (!CurrIsNewline() && _current != EOZ)
                    {
                        NextChar();
                    }
                    continue;
                case '[':
                {
                    int sep = SkipSep();
                    if (sep >= 0)
                    {
                        ReadLongString(ref tok, isString: true, sep);
                        return TokenKind.TK_STRING;
                    }
                    if (sep == -1) return '[';
                    LexError("invalid long string delimiter", TokenKind.TK_STRING);
                    return 0;
                }
                case '=':
                    NextChar();
                    if (_current != '=') return '=';
                    NextChar();
                    return TokenKind.TK_EQ;
                case '<':
                    NextChar();
                    if (_current != '=') return '<';
                    NextChar();
                    return TokenKind.TK_LE;
                case '>':
                    NextChar();
                    if (_current != '=') return '>';
                    NextChar();
                    return TokenKind.TK_GE;
                case '~':
                    NextChar();
                    if (_current != '=') return '~';
                    NextChar();
                    return TokenKind.TK_NE;
                case '"':
                case '\'':
                    ReadString(_current, ref tok);
                    return TokenKind.TK_STRING;
                case '.':
                    SaveAndNext();
                    if (CheckNext("."))
                    {
                        if (CheckNext(".")) return TokenKind.TK_DOTS;
                        return TokenKind.TK_CONCAT;
                    }
                    if (!IsDigit(_current)) return '.';
                    ReadNumeral(ref tok);
                    return TokenKind.TK_NUMBER;
                case EOZ:
                    return TokenKind.TK_EOS;
                default:
                    if (IsSpace(_current))
                    {
                        NextChar();
                        continue;
                    }
                    if (IsDigit(_current))
                    {
                        ReadNumeral(ref tok);
                        return TokenKind.TK_NUMBER;
                    }
                    if (IsAlpha(_current) || _current == '_')
                    {
                        do
                        {
                            SaveAndNext();
                        } while (IsAlnum(_current) || _current == '_');

                        byte[] raw = _buff.ToArray();
                        string ident = Encoding.UTF8.GetString(raw);
                        if (ReservedMap.TryGetValue(ident, out int reserved))
                        {
                            return reserved;
                        }
                        tok.StringValue = new LuaString(raw);
                        return TokenKind.TK_NAME;
                    }
                    int c = _current;
                    NextChar();
                    return c;
            }
        }
    }

    public void Next()
    {
        LastLine = LineNumber;
        if (Lookahead.Kind != TokenKind.TK_EOS)
        {
            T = Lookahead;
            Lookahead.Kind = TokenKind.TK_EOS;
        }
        else
        {
            T.Kind = Lex(ref T);
        }
    }

    public void LookAhead()
    {
        Lookahead.Kind = Lex(ref Lookahead);
    }
}
