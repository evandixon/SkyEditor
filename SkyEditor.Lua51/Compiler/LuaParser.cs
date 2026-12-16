using System.Text;

namespace SkyEditor.Lua51.Compiler;

internal sealed class LuaParser
{
    private readonly LuaLexer _ls;
    private FuncState? _fs;
    private int _nCCalls;

    private LuaParser(LuaLexer ls)
    {
        _ls = ls;
    }

    public static LuaProto Parse(byte[] input, string chunkName)
    {
        var lexer = new LuaLexer(input, chunkName);
        var parser = new LuaParser(lexer);
        return parser.ParseRoot();
    }

    private LuaProto ParseRoot()
    {
        var fs = OpenFunc();
        fs.F.IsVararg = LuaLimits.VARARG_ISVARARG; // main func is always vararg
        _ls.Next();
        Chunk();
        Check(TokenKind.TK_EOS);
        CloseFunc();
        return fs.F;
    }

    private static bool HasMultRet(ExpKind k) => k is ExpKind.VCALL or ExpKind.VVARARG;

    private static LocVar GetLocVar(FuncState fs, int i) => fs.F.LocVars[fs.ActVar[i]];

    private void CheckLimit(FuncState fs, int v, int l, string what)
    {
        if (v > l) ErrorLimit(fs, l, what);
    }

    private void ErrorExpected(int token)
    {
        _ls.SyntaxError($"'{LuaLexer.TokenToString(token)}' expected");
    }

    private void ErrorLimit(FuncState fs, int limit, string what)
    {
        string msg = fs.F.LineDefined == 0
            ? $"main function has more than {limit} {what}"
            : $"function at line {fs.F.LineDefined} has more than {limit} {what}";
        _ls.LexError(msg, 0);
    }

    private bool TestNext(int c)
    {
        if (_ls.T.Kind == c)
        {
            _ls.Next();
            return true;
        }
        return false;
    }

    private void Check(int c)
    {
        if (_ls.T.Kind != c) ErrorExpected(c);
    }

    private void CheckNext(int c)
    {
        Check(c);
        _ls.Next();
    }

    private void CheckCondition(bool c, string msg)
    {
        if (!c) _ls.SyntaxError(msg);
    }

    private void CheckMatch(int what, int who, int where)
    {
        if (!TestNext(what))
        {
            if (where == _ls.LineNumber)
            {
                ErrorExpected(what);
            }
            else
            {
                _ls.SyntaxError(
                    $"'{LuaLexer.TokenToString(what)}' expected (to close '{LuaLexer.TokenToString(who)}' at line {where})");
            }
        }
    }

    private LuaString StrCheckName()
    {
        Check(TokenKind.TK_NAME);
        LuaString ts = _ls.T.StringValue!;
        _ls.Next();
        return ts;
    }

    private static void InitExp(out ExpDesc e, ExpKind k, int i)
    {
        e = new ExpDesc
        {
            F = LuaLimits.NO_JUMP,
            T = LuaLimits.NO_JUMP,
            K = k,
            Info = i
        };
    }

    private void CodeString(out ExpDesc e, LuaString s)
    {
        InitExp(out e, ExpKind.VK, LuaCodeGen.StringK(_fs!, s));
    }

    private void CheckName(out ExpDesc e)
    {
        CodeString(out e, StrCheckName());
    }

    private int RegisterLocalVar(LuaString varname)
    {
        FuncState fs = _fs!;
        LuaProto f = fs.F;
        if (fs.NLocVars >= short.MaxValue)
        {
            ErrorLimit(fs, short.MaxValue, "local variables");
        }
        f.LocVars.Add(new LocVar { VarName = varname });
        return fs.NLocVars++;
    }

    private void NewLocalVarLiteral(string v, int n)
    {
        NewLocalVar(new LuaString(Encoding.ASCII.GetBytes(v)), n);
    }

    private void NewLocalVar(LuaString name, int n)
    {
        FuncState fs = _fs!;
        CheckLimit(fs, fs.NActVar + n + 1, LuaLimits.LUAI_MAXVARS, "local variables");
        fs.ActVar[fs.NActVar + n] = (ushort)RegisterLocalVar(name);
    }

    private void AdjustLocalVars(int nvars)
    {
        FuncState fs = _fs!;
        fs.NActVar = (byte)(fs.NActVar + nvars);
        for (; nvars > 0; nvars--)
        {
            GetLocVar(fs, fs.NActVar - nvars).StartPc = fs.Pc;
        }
    }

    private void RemoveVars(int toLevel)
    {
        FuncState fs = _fs!;
        while (fs.NActVar > toLevel)
        {
            GetLocVar(fs, --fs.NActVar).EndPc = fs.Pc;
        }
    }

    private int IndexUpvalue(FuncState fs, LuaString name, in ExpDesc v)
    {
        LuaProto f = fs.F;
        for (int i = 0; i < f.Nups; i++)
        {
            if (fs.Upvalues[i].K == (byte)v.K && fs.Upvalues[i].Info == v.Info)
            {
                return i;
            }
        }
        CheckLimit(fs, f.Nups + 1, LuaLimits.LUAI_MAXUPVALUES, "upvalues");
        f.Upvalues.Add(name);
        fs.Upvalues[f.Nups].K = (byte)v.K;
        fs.Upvalues[f.Nups].Info = (byte)v.Info;
        return f.Nups++;
    }

    private static int SearchVar(FuncState fs, LuaString n)
    {
        for (int i = fs.NActVar - 1; i >= 0; i--)
        {
            if (Equals(n, GetLocVar(fs, i).VarName))
                return i;
        }
        return -1;
    }

    private static void MarkUpval(FuncState fs, int level)
    {
        BlockCnt? bl = fs.Bl;
        while (bl != null && bl.NActVar > level) bl = bl.Previous;
        if (bl != null) bl.UpVal = true;
    }

    private ExpKind SingleVarAux(FuncState? fs, LuaString n, out ExpDesc var, bool isBase)
    {
        if (fs == null)
        {
            InitExp(out var, ExpKind.VGLOBAL, OpCodeUtil.NO_REG);
            return ExpKind.VGLOBAL;
        }

        int v = SearchVar(fs, n);
        if (v >= 0)
        {
            InitExp(out var, ExpKind.VLOCAL, v);
            if (!isBase) MarkUpval(fs, v);
            return ExpKind.VLOCAL;
        }

        if (SingleVarAux(fs.Prev, n, out var, false) == ExpKind.VGLOBAL)
        {
            return ExpKind.VGLOBAL;
        }

        var.Info = IndexUpvalue(fs, n, var);
        var.K = ExpKind.VUPVAL;
        return ExpKind.VUPVAL;
    }

    private void SingleVar(out ExpDesc var)
    {
        LuaString varname = StrCheckName();
        FuncState fs = _fs!;
        if (SingleVarAux(fs, varname, out var, true) == ExpKind.VGLOBAL)
        {
            var.Info = LuaCodeGen.StringK(fs, varname);
        }
    }

    private void AdjustAssign(int nvars, int nexps, ref ExpDesc e)
    {
        FuncState fs = _fs!;
        int extra = nvars - nexps;
        if (HasMultRet(e.K))
        {
            extra++;
            if (extra < 0) extra = 0;
            LuaCodeGen.SetReturns(fs, ref e, extra);
            if (extra > 1) LuaCodeGen.ReserveRegs(fs, extra - 1);
        }
        else
        {
            if (e.K != ExpKind.VVOID) LuaCodeGen.Exp2NextReg(fs, ref e);
            if (extra > 0)
            {
                int reg = fs.FreeReg;
                LuaCodeGen.ReserveRegs(fs, extra);
                LuaCodeGen.Nil(fs, reg, extra);
            }
        }
    }

    private void EnterLevel()
    {
        if (++_nCCalls > LuaLimits.LUAI_MAXCCALLS)
        {
            _ls.LexError("chunk has too many syntax levels", 0);
        }
    }

    private void LeaveLevel() => _nCCalls--;

    private static void EnterBlock(FuncState fs, BlockCnt bl, bool isBreakable)
    {
        bl.BreakList = LuaLimits.NO_JUMP;
        bl.IsBreakable = isBreakable;
        bl.NActVar = fs.NActVar;
        bl.UpVal = false;
        bl.Previous = fs.Bl;
        fs.Bl = bl;
    }

    private void LeaveBlock(FuncState fs)
    {
        BlockCnt bl = fs.Bl!;
        fs.Bl = bl.Previous;
        RemoveVars(bl.NActVar);
        if (bl.UpVal)
        {
            LuaCodeGen.CodeABC(fs, OpCode.OP_CLOSE, bl.NActVar, 0, 0);
        }
        fs.FreeReg = fs.NActVar;
        LuaCodeGen.PatchToHere(fs, bl.BreakList);
    }

    private void PushClosure(FuncState func, out ExpDesc v)
    {
        FuncState fs = _fs!;
        LuaProto f = fs.F;
        if (fs.Np >= OpCodeUtil.MAXARG_Bx)
        {
            _ls.SyntaxError("constant table overflow");
        }
        f.P.Add(func.F);
        InitExp(out v, ExpKind.VRELOCABLE, LuaCodeGen.CodeABx(fs, OpCode.OP_CLOSURE, 0, (uint)(fs.Np - 1)));
        for (int i = 0; i < func.F.Nups; i++)
        {
            OpCode o = func.Upvalues[i].K == (byte)ExpKind.VLOCAL ? OpCode.OP_MOVE : OpCode.OP_GETUPVAL;
            LuaCodeGen.CodeABC(fs, o, 0, func.Upvalues[i].Info, 0);
        }
    }

    private FuncState OpenFunc()
    {
        var proto = new LuaProto
        {
            Source = _ls.Source,
            MaxStackSize = 2
        };
        var fs = new FuncState
        {
            F = proto,
            Prev = _fs,
            Ls = _ls,
            LastTarget = -1,
            Jpc = LuaLimits.NO_JUMP
        };
        _fs = fs;
        return fs;
    }

    private void CloseFunc()
    {
        FuncState fs = _fs!;
        LuaProto f = fs.F;
        RemoveVars(0);
        LuaCodeGen.Ret(fs, 0, 0);
        if (f.Code.Count > fs.Pc)
        {
            f.Code.RemoveRange(fs.Pc, f.Code.Count - fs.Pc);
            f.LineInfo.RemoveRange(fs.Pc, f.LineInfo.Count - fs.Pc);
        }
        _fs = fs.Prev;
    }

    // ============================================================
    // GRAMMAR RULES
    // ============================================================

    private void Field(ref ExpDesc v)
    {
        FuncState fs = _fs!;
        LuaCodeGen.Exp2AnyReg(fs, ref v);
        _ls.Next();
        CheckName(out ExpDesc key);
        LuaCodeGen.Indexed(fs, ref v, ref key);
    }

    private void YIndex(out ExpDesc v)
    {
        _ls.Next();
        Expr(out v);
        LuaCodeGen.Exp2Val(_fs!, ref v);
        CheckNext(']');
    }

    private static int Int2Fb(uint x)
    {
        int e = 0;
        while (x >= 16)
        {
            x = (x + 1) >> 1;
            e++;
        }
        if (x < 8) return (int)x;
        return ((e + 1) << 3) | ((int)x - 8);
    }

    private struct ConsControl
    {
        public ExpDesc V;
        public ExpDesc T;
        public int Nh;
        public int Na;
        public int ToStore;
    }

    private void RecField(ref ConsControl cc)
    {
        FuncState fs = _fs!;
        int reg = fs.FreeReg;
        ExpDesc key;
        if (_ls.T.Kind == TokenKind.TK_NAME)
        {
            CheckLimit(fs, cc.Nh, LuaLimits.MAX_INT, "items in a constructor");
            CheckName(out key);
        }
        else
        {
            YIndex(out key);
        }
        cc.Nh++;
        CheckNext('=');
        int rkKey = LuaCodeGen.Exp2RK(fs, ref key);
        Expr(out ExpDesc val);
        LuaCodeGen.CodeABC(fs, OpCode.OP_SETTABLE, cc.T.Info, rkKey, LuaCodeGen.Exp2RK(fs, ref val));
        fs.FreeReg = reg;
    }

    private static void CloseListField(FuncState fs, ref ConsControl cc)
    {
        if (cc.V.K == ExpKind.VVOID) return;
        LuaCodeGen.Exp2NextReg(fs, ref cc.V);
        cc.V.K = ExpKind.VVOID;
        if (cc.ToStore == OpCodeUtil.LFIELDS_PER_FLUSH)
        {
            LuaCodeGen.SetList(fs, cc.T.Info, cc.Na, cc.ToStore);
            cc.ToStore = 0;
        }
    }

    private static void LastListField(FuncState fs, ref ConsControl cc)
    {
        if (cc.ToStore == 0) return;
        if (HasMultRet(cc.V.K))
        {
            LuaCodeGen.SetMultiRet(fs, ref cc.V);
            LuaCodeGen.SetList(fs, cc.T.Info, cc.Na, LuaLimits.LUA_MULTRET);
            cc.Na--;
        }
        else
        {
            if (cc.V.K != ExpKind.VVOID)
            {
                LuaCodeGen.Exp2NextReg(fs, ref cc.V);
            }
            LuaCodeGen.SetList(fs, cc.T.Info, cc.Na, cc.ToStore);
        }
    }

    private void ListField(ref ConsControl cc)
    {
        Expr(out cc.V);
        CheckLimit(_fs!, cc.Na, LuaLimits.MAX_INT, "items in a constructor");
        cc.Na++;
        cc.ToStore++;
    }

    private void Constructor(out ExpDesc t)
    {
        FuncState fs = _fs!;
        int line = _ls.LineNumber;
        int pc = LuaCodeGen.CodeABC(fs, OpCode.OP_NEWTABLE, 0, 0, 0);
        ConsControl cc = default;
        InitExp(out t, ExpKind.VRELOCABLE, pc);
        InitExp(out cc.V, ExpKind.VVOID, 0);
        LuaCodeGen.Exp2NextReg(fs, ref t);
        cc.T = t;
        CheckNext('{');
        do
        {
            if (_ls.T.Kind == '}') break;
            CloseListField(fs, ref cc);
            switch (_ls.T.Kind)
            {
                case TokenKind.TK_NAME:
                    _ls.LookAhead();
                    if (_ls.Lookahead.Kind != '=')
                        ListField(ref cc);
                    else
                        RecField(ref cc);
                    break;
                case '[':
                    RecField(ref cc);
                    break;
                default:
                    ListField(ref cc);
                    break;
            }
        } while (TestNext(',') || TestNext(';'));

        CheckMatch('}', '{', line);
        LastListField(fs, ref cc);
        uint insn = fs.F.Code[pc];
        OpCodeUtil.SetArgB(ref insn, Int2Fb((uint)cc.Na));
        OpCodeUtil.SetArgC(ref insn, Int2Fb((uint)cc.Nh));
        fs.F.Code[pc] = insn;
    }

    private void ParList()
    {
        FuncState fs = _fs!;
        LuaProto f = fs.F;
        int nparams = 0;
        f.IsVararg = 0;
        if (_ls.T.Kind != ')')
        {
            do
            {
                switch (_ls.T.Kind)
                {
                    case TokenKind.TK_NAME:
                        NewLocalVar(StrCheckName(), nparams++);
                        break;
                    case TokenKind.TK_DOTS:
                        _ls.Next();
                        // LUA_COMPAT_VARARG
                        NewLocalVarLiteral("arg", nparams++);
                        f.IsVararg = LuaLimits.VARARG_HASARG | LuaLimits.VARARG_NEEDSARG;
                        f.IsVararg |= LuaLimits.VARARG_ISVARARG;
                        break;
                    default:
                        _ls.SyntaxError("<name> or '...' expected");
                        break;
                }
            } while (f.IsVararg == 0 && TestNext(','));
        }
        AdjustLocalVars(nparams);
        f.NumParams = (byte)(fs.NActVar - (f.IsVararg & LuaLimits.VARARG_HASARG));
        LuaCodeGen.ReserveRegs(fs, fs.NActVar);
    }

    private void Body(out ExpDesc e, bool needSelf, int line)
    {
        FuncState newFs = OpenFunc();
        newFs.F.LineDefined = line;
        CheckNext('(');
        if (needSelf)
        {
            NewLocalVarLiteral("self", 0);
            AdjustLocalVars(1);
        }
        ParList();
        CheckNext(')');
        Chunk();
        newFs.F.LastLineDefined = _ls.LineNumber;
        CheckMatch(TokenKind.TK_END, TokenKind.TK_FUNCTION, line);
        CloseFunc();
        PushClosure(newFs, out e);
    }

    private int ExpList1(out ExpDesc v)
    {
        int n = 1;
        Expr(out v);
        while (TestNext(','))
        {
            LuaCodeGen.Exp2NextReg(_fs!, ref v);
            Expr(out v);
            n++;
        }
        return n;
    }

    private void FuncArgs(ref ExpDesc f)
    {
        FuncState fs = _fs!;
        ExpDesc args = default;
        int line = _ls.LineNumber;
        switch (_ls.T.Kind)
        {
            case '(':
                if (line != _ls.LastLine)
                    _ls.SyntaxError("ambiguous syntax (function call x new statement)");
                _ls.Next();
                if (_ls.T.Kind == ')')
                {
                    args.K = ExpKind.VVOID;
                }
                else
                {
                    ExpList1(out args);
                    LuaCodeGen.SetMultiRet(fs, ref args);
                }
                CheckMatch(')', '(', line);
                break;
            case '{':
                Constructor(out args);
                break;
            case TokenKind.TK_STRING:
                CodeString(out args, _ls.T.StringValue!);
                _ls.Next();
                break;
            default:
                _ls.SyntaxError("function arguments expected");
                return;
        }

        int baseReg = f.Info;
        int nparams;
        if (HasMultRet(args.K))
        {
            nparams = LuaLimits.LUA_MULTRET;
        }
        else
        {
            if (args.K != ExpKind.VVOID)
            {
                LuaCodeGen.Exp2NextReg(fs, ref args);
            }
            nparams = fs.FreeReg - (baseReg + 1);
        }

        InitExp(out f, ExpKind.VCALL, LuaCodeGen.CodeABC(fs, OpCode.OP_CALL, baseReg, nparams + 1, 2));
        LuaCodeGen.FixLine(fs, line);
        fs.FreeReg = baseReg + 1;
    }

    // ============================================================
    // EXPRESSION PARSING
    // ============================================================

    private void PrefixExp(out ExpDesc v)
    {
        switch (_ls.T.Kind)
        {
            case '(':
            {
                int line = _ls.LineNumber;
                _ls.Next();
                Expr(out v);
                CheckMatch(')', '(', line);
                LuaCodeGen.DischargeVars(_fs!, ref v);
                return;
            }
            case TokenKind.TK_NAME:
                SingleVar(out v);
                return;
            default:
                v = default;
                _ls.SyntaxError("unexpected symbol");
                return;
        }
    }

    private void PrimaryExp(out ExpDesc v)
    {
        FuncState fs = _fs!;
        PrefixExp(out v);
        for (;;)
        {
            switch (_ls.T.Kind)
            {
                case '.':
                    Field(ref v);
                    break;
                case '[':
                    LuaCodeGen.Exp2AnyReg(fs, ref v);
                    YIndex(out ExpDesc key);
                    LuaCodeGen.Indexed(fs, ref v, ref key);
                    break;
                case ':':
                    _ls.Next();
                    CheckName(out ExpDesc selfKey);
                    LuaCodeGen.Self(fs, ref v, ref selfKey);
                    FuncArgs(ref v);
                    break;
                case '(':
                case TokenKind.TK_STRING:
                case '{':
                    LuaCodeGen.Exp2NextReg(fs, ref v);
                    FuncArgs(ref v);
                    break;
                default:
                    return;
            }
        }
    }

    private void SimpleExp(out ExpDesc v)
    {
        switch (_ls.T.Kind)
        {
            case TokenKind.TK_NUMBER:
                InitExp(out v, ExpKind.VKNUM, 0);
                v.NVal = _ls.T.NumberValue;
                break;
            case TokenKind.TK_STRING:
                CodeString(out v, _ls.T.StringValue!);
                break;
            case TokenKind.TK_NIL:
                InitExp(out v, ExpKind.VNIL, 0);
                break;
            case TokenKind.TK_TRUE:
                InitExp(out v, ExpKind.VTRUE, 0);
                break;
            case TokenKind.TK_FALSE:
                InitExp(out v, ExpKind.VFALSE, 0);
                break;
            case TokenKind.TK_DOTS:
            {
                FuncState fs = _fs!;
                CheckCondition(fs.F.IsVararg != 0, "cannot use '...' outside a vararg function");
                fs.F.IsVararg = (byte)(fs.F.IsVararg & ~LuaLimits.VARARG_NEEDSARG);
                InitExp(out v, ExpKind.VVARARG, LuaCodeGen.CodeABC(fs, OpCode.OP_VARARG, 0, 1, 0));
                break;
            }
            case '{':
                Constructor(out v);
                return;
            case TokenKind.TK_FUNCTION:
                _ls.Next();
                Body(out v, needSelf: false, _ls.LineNumber);
                return;
            default:
                PrimaryExp(out v);
                return;
        }
        _ls.Next();
    }

    private static UnOpr GetUnOpr(int op) => op switch
    {
        TokenKind.TK_NOT => UnOpr.OPR_NOT,
        '-' => UnOpr.OPR_MINUS,
        '#' => UnOpr.OPR_LEN,
        _ => UnOpr.OPR_NOUNOPR
    };

    private static BinOpr GetBinOpr(int op) => op switch
    {
        '+' => BinOpr.OPR_ADD,
        '-' => BinOpr.OPR_SUB,
        '*' => BinOpr.OPR_MUL,
        '/' => BinOpr.OPR_DIV,
        '%' => BinOpr.OPR_MOD,
        '^' => BinOpr.OPR_POW,
        TokenKind.TK_CONCAT => BinOpr.OPR_CONCAT,
        TokenKind.TK_NE => BinOpr.OPR_NE,
        TokenKind.TK_EQ => BinOpr.OPR_EQ,
        '<' => BinOpr.OPR_LT,
        TokenKind.TK_LE => BinOpr.OPR_LE,
        '>' => BinOpr.OPR_GT,
        TokenKind.TK_GE => BinOpr.OPR_GE,
        TokenKind.TK_AND => BinOpr.OPR_AND,
        TokenKind.TK_OR => BinOpr.OPR_OR,
        _ => BinOpr.OPR_NOBINOPR
    };

    private static readonly (byte Left, byte Right)[] Priority =
    [
        (6, 6), (6, 6), (7, 7), (7, 7), (7, 7), // + - * / %
        (10, 9), (5, 4),                        // ^ ..
        (3, 3), (3, 3),                         // ~= ==
        (3, 3), (3, 3), (3, 3), (3, 3),         // < <= > >=
        (2, 2), (1, 1)                          // and or
    ];

    private const int UNARY_PRIORITY = 8;

    private BinOpr SubExpr(out ExpDesc v, uint limit)
    {
        EnterLevel();
        UnOpr uop = GetUnOpr(_ls.T.Kind);
        if (uop != UnOpr.OPR_NOUNOPR)
        {
            _ls.Next();
            SubExpr(out v, UNARY_PRIORITY);
            LuaCodeGen.Prefix(_fs!, uop, ref v);
        }
        else
        {
            SimpleExp(out v);
        }

        BinOpr op = GetBinOpr(_ls.T.Kind);
        while (op != BinOpr.OPR_NOBINOPR && Priority[(int)op].Left > limit)
        {
            _ls.Next();
            LuaCodeGen.Infix(_fs!, op, ref v);
            BinOpr nextOp = SubExpr(out ExpDesc v2, Priority[(int)op].Right);
            LuaCodeGen.Posfix(_fs!, op, ref v, ref v2);
            op = nextOp;
        }
        LeaveLevel();
        return op;
    }

    private void Expr(out ExpDesc v) => SubExpr(out v, 0);

    // ============================================================
    // STATEMENTS
    // ============================================================

    private static bool BlockFollow(int token) => token is
        TokenKind.TK_ELSE or TokenKind.TK_ELSEIF or TokenKind.TK_END or
        TokenKind.TK_UNTIL or TokenKind.TK_EOS;

    private void Block()
    {
        FuncState fs = _fs!;
        var bl = new BlockCnt();
        EnterBlock(fs, bl, isBreakable: false);
        Chunk();
        LeaveBlock(fs);
    }

    private sealed class LhsAssign
    {
        public LhsAssign? Prev;
        public ExpDesc V;
    }

    private static void CheckConflict(FuncState fs, LhsAssign? lh, in ExpDesc v)
    {
        int extra = fs.FreeReg;
        bool conflict = false;
        for (; lh != null; lh = lh.Prev)
        {
            if (lh.V.K == ExpKind.VINDEXED)
            {
                if (lh.V.Info == v.Info)
                {
                    conflict = true;
                    lh.V.Info = extra;
                }
                if (lh.V.Aux == v.Info)
                {
                    conflict = true;
                    lh.V.Aux = extra;
                }
            }
        }
        if (conflict)
        {
            LuaCodeGen.CodeABC(fs, OpCode.OP_MOVE, fs.FreeReg, v.Info, 0);
            LuaCodeGen.ReserveRegs(fs, 1);
        }
    }

    private void Assignment(LhsAssign lh, int nvars)
    {
        ExpDesc e;
        CheckCondition(lh.V.K is >= ExpKind.VLOCAL and <= ExpKind.VINDEXED, "syntax error");
        if (TestNext(','))
        {
            var nv = new LhsAssign { Prev = lh };
            PrimaryExp(out nv.V);
            if (nv.V.K == ExpKind.VLOCAL)
            {
                CheckConflict(_fs!, lh, nv.V);
            }
            CheckLimit(_fs!, nvars, LuaLimits.LUAI_MAXCCALLS - _nCCalls, "variables in assignment");
            Assignment(nv, nvars + 1);
        }
        else
        {
            CheckNext('=');
            int nexps = ExpList1(out e);
            if (nexps != nvars)
            {
                AdjustAssign(nvars, nexps, ref e);
                if (nexps > nvars)
                {
                    _fs!.FreeReg -= nexps - nvars;
                }
            }
            else
            {
                LuaCodeGen.SetOneRet(_fs!, ref e);
                LuaCodeGen.StoreVar(_fs!, ref lh.V, ref e);
                return;
            }
        }
        InitExp(out e, ExpKind.VNONRELOC, _fs!.FreeReg - 1);
        LuaCodeGen.StoreVar(_fs!, ref lh.V, ref e);
    }

    private int Cond()
    {
        Expr(out ExpDesc v);
        if (v.K == ExpKind.VNIL) v.K = ExpKind.VFALSE;
        LuaCodeGen.GoIfTrue(_fs!, ref v);
        return v.F;
    }

    private void BreakStat()
    {
        FuncState fs = _fs!;
        BlockCnt? bl = fs.Bl;
        bool upval = false;
        while (bl != null && !bl.IsBreakable)
        {
            upval |= bl.UpVal;
            bl = bl.Previous;
        }
        if (bl == null)
        {
            _ls.SyntaxError("no loop to break");
            return;
        }
        if (upval)
        {
            LuaCodeGen.CodeABC(fs, OpCode.OP_CLOSE, bl.NActVar, 0, 0);
        }
        int breakList = bl.BreakList;
        LuaCodeGen.Concat(fs, ref breakList, LuaCodeGen.Jump(fs));
        bl.BreakList = breakList;
    }

    private void WhileStat(int line)
    {
        FuncState fs = _fs!;
        var bl = new BlockCnt();
        _ls.Next();
        int whileInit = LuaCodeGen.GetLabel(fs);
        int condExit = Cond();
        EnterBlock(fs, bl, isBreakable: true);
        CheckNext(TokenKind.TK_DO);
        Block();
        LuaCodeGen.PatchList(fs, LuaCodeGen.Jump(fs), whileInit);
        CheckMatch(TokenKind.TK_END, TokenKind.TK_WHILE, line);
        LeaveBlock(fs);
        LuaCodeGen.PatchToHere(fs, condExit);
    }

    private void RepeatStat(int line)
    {
        FuncState fs = _fs!;
        int repeatInit = LuaCodeGen.GetLabel(fs);
        var bl1 = new BlockCnt();
        var bl2 = new BlockCnt();
        EnterBlock(fs, bl1, isBreakable: true);
        EnterBlock(fs, bl2, isBreakable: false);
        _ls.Next();
        Chunk();
        CheckMatch(TokenKind.TK_UNTIL, TokenKind.TK_REPEAT, line);
        int condExit = Cond();
        if (!bl2.UpVal)
        {
            LeaveBlock(fs);
            LuaCodeGen.PatchList(fs, condExit, repeatInit);
        }
        else
        {
            BreakStat();
            LuaCodeGen.PatchToHere(fs, condExit);
            LeaveBlock(fs);
            LuaCodeGen.PatchList(fs, LuaCodeGen.Jump(fs), repeatInit);
        }
        LeaveBlock(fs);
    }

    private void Exp1()
    {
        Expr(out ExpDesc e);
        LuaCodeGen.Exp2NextReg(_fs!, ref e);
    }

    private void ForBody(int baseReg, int line, int nvars, bool isNum)
    {
        FuncState fs = _fs!;
        var bl = new BlockCnt();
        AdjustLocalVars(3);
        CheckNext(TokenKind.TK_DO);
        int prep = isNum
            ? LuaCodeGen.CodeAsBx(fs, OpCode.OP_FORPREP, baseReg, LuaLimits.NO_JUMP)
            : LuaCodeGen.Jump(fs);
        EnterBlock(fs, bl, isBreakable: false);
        AdjustLocalVars(nvars);
        LuaCodeGen.ReserveRegs(fs, nvars);
        Block();
        LeaveBlock(fs);
        LuaCodeGen.PatchToHere(fs, prep);
        int endfor = isNum
            ? LuaCodeGen.CodeAsBx(fs, OpCode.OP_FORLOOP, baseReg, LuaLimits.NO_JUMP)
            : LuaCodeGen.CodeABC(fs, OpCode.OP_TFORLOOP, baseReg, 0, nvars);
        LuaCodeGen.FixLine(fs, line);
        LuaCodeGen.PatchList(fs, isNum ? endfor : LuaCodeGen.Jump(fs), prep + 1);
    }

    private void ForNum(LuaString varname, int line)
    {
        FuncState fs = _fs!;
        int baseReg = fs.FreeReg;
        NewLocalVarLiteral("(for index)", 0);
        NewLocalVarLiteral("(for limit)", 1);
        NewLocalVarLiteral("(for step)", 2);
        NewLocalVar(varname, 3);
        CheckNext('=');
        Exp1();
        CheckNext(',');
        Exp1();
        if (TestNext(','))
        {
            Exp1();
        }
        else
        {
            LuaCodeGen.CodeABx(fs, OpCode.OP_LOADK, fs.FreeReg, (uint)LuaCodeGen.NumberK(fs, 1));
            LuaCodeGen.ReserveRegs(fs, 1);
        }
        ForBody(baseReg, line, 1, isNum: true);
    }

    private void ForList(LuaString indexName)
    {
        FuncState fs = _fs!;
        int nvars = 0;
        int baseReg = fs.FreeReg;
        NewLocalVarLiteral("(for generator)", nvars++);
        NewLocalVarLiteral("(for state)", nvars++);
        NewLocalVarLiteral("(for control)", nvars++);
        NewLocalVar(indexName, nvars++);
        while (TestNext(','))
        {
            NewLocalVar(StrCheckName(), nvars++);
        }
        CheckNext(TokenKind.TK_IN);
        int line = _ls.LineNumber;
        int nexps = ExpList1(out ExpDesc e);
        AdjustAssign(3, nexps, ref e);
        LuaCodeGen.CheckStack(fs, 3);
        ForBody(baseReg, line, nvars - 3, isNum: false);
    }

    private void ForStat(int line)
    {
        FuncState fs = _fs!;
        var bl = new BlockCnt();
        EnterBlock(fs, bl, isBreakable: true);
        _ls.Next();
        LuaString varname = StrCheckName();
        switch (_ls.T.Kind)
        {
            case '=':
                ForNum(varname, line);
                break;
            case ',':
            case TokenKind.TK_IN:
                ForList(varname);
                break;
            default:
                _ls.SyntaxError("'=' or 'in' expected");
                break;
        }
        CheckMatch(TokenKind.TK_END, TokenKind.TK_FOR, line);
        LeaveBlock(fs);
    }

    private int TestThenBlock()
    {
        _ls.Next();
        int condExit = Cond();
        CheckNext(TokenKind.TK_THEN);
        Block();
        return condExit;
    }

    private void IfStat(int line)
    {
        FuncState fs = _fs!;
        int escapeList = LuaLimits.NO_JUMP;
        int flist = TestThenBlock();
        while (_ls.T.Kind == TokenKind.TK_ELSEIF)
        {
            LuaCodeGen.Concat(fs, ref escapeList, LuaCodeGen.Jump(fs));
            LuaCodeGen.PatchToHere(fs, flist);
            flist = TestThenBlock();
        }
        if (_ls.T.Kind == TokenKind.TK_ELSE)
        {
            LuaCodeGen.Concat(fs, ref escapeList, LuaCodeGen.Jump(fs));
            LuaCodeGen.PatchToHere(fs, flist);
            _ls.Next();
            Block();
        }
        else
        {
            LuaCodeGen.Concat(fs, ref escapeList, flist);
        }
        LuaCodeGen.PatchToHere(fs, escapeList);
        CheckMatch(TokenKind.TK_END, TokenKind.TK_IF, line);
    }

    private void LocalFunc()
    {
        FuncState fs = _fs!;
        NewLocalVar(StrCheckName(), 0);
        InitExp(out ExpDesc v, ExpKind.VLOCAL, fs.FreeReg);
        LuaCodeGen.ReserveRegs(fs, 1);
        AdjustLocalVars(1);
        Body(out ExpDesc b, needSelf: false, _ls.LineNumber);
        LuaCodeGen.StoreVar(fs, ref v, ref b);
        GetLocVar(fs, fs.NActVar - 1).StartPc = fs.Pc;
    }

    private void LocalStat()
    {
        int nvars = 0;
        int nexps;
        ExpDesc e = default;
        do
        {
            NewLocalVar(StrCheckName(), nvars++);
        } while (TestNext(','));
        if (TestNext('='))
        {
            nexps = ExpList1(out e);
        }
        else
        {
            e.K = ExpKind.VVOID;
            nexps = 0;
        }
        AdjustAssign(nvars, nexps, ref e);
        AdjustLocalVars(nvars);
    }

    private bool FuncName(out ExpDesc v)
    {
        bool needSelf = false;
        SingleVar(out v);
        while (_ls.T.Kind == '.')
        {
            Field(ref v);
        }
        if (_ls.T.Kind == ':')
        {
            needSelf = true;
            Field(ref v);
        }
        return needSelf;
    }

    private void FuncStat(int line)
    {
        _ls.Next();
        bool needSelf = FuncName(out ExpDesc v);
        Body(out ExpDesc b, needSelf, line);
        LuaCodeGen.StoreVar(_fs!, ref v, ref b);
        LuaCodeGen.FixLine(_fs!, line);
    }

    private void ExprStat()
    {
        FuncState fs = _fs!;
        var v = new LhsAssign();
        PrimaryExp(out v.V);
        if (v.V.K == ExpKind.VCALL)
        {
            uint insn = fs.F.Code[v.V.Info];
            OpCodeUtil.SetArgC(ref insn, 1);
            fs.F.Code[v.V.Info] = insn;
        }
        else
        {
            v.Prev = null;
            Assignment(v, 1);
        }
    }

    private void RetStat()
    {
        FuncState fs = _fs!;
        int first, nret;
        _ls.Next();
        if (BlockFollow(_ls.T.Kind) || _ls.T.Kind == ';')
        {
            first = nret = 0;
        }
        else
        {
            nret = ExpList1(out ExpDesc e);
            if (HasMultRet(e.K))
            {
                LuaCodeGen.SetMultiRet(fs, ref e);
                if (e.K == ExpKind.VCALL && nret == 1)
                {
                    uint insn = fs.F.Code[e.Info];
                    OpCodeUtil.SetOpCode(ref insn, OpCode.OP_TAILCALL);
                    fs.F.Code[e.Info] = insn;
                }
                first = fs.NActVar;
                nret = LuaLimits.LUA_MULTRET;
            }
            else
            {
                if (nret == 1)
                {
                    first = LuaCodeGen.Exp2AnyReg(fs, ref e);
                }
                else
                {
                    LuaCodeGen.Exp2NextReg(fs, ref e);
                    first = fs.NActVar;
                }
            }
        }
        LuaCodeGen.Ret(fs, first, nret);
    }

    private bool Statement()
    {
        int line = _ls.LineNumber;
        switch (_ls.T.Kind)
        {
            case TokenKind.TK_IF:
                IfStat(line);
                return false;
            case TokenKind.TK_WHILE:
                WhileStat(line);
                return false;
            case TokenKind.TK_DO:
                _ls.Next();
                Block();
                CheckMatch(TokenKind.TK_END, TokenKind.TK_DO, line);
                return false;
            case TokenKind.TK_FOR:
                ForStat(line);
                return false;
            case TokenKind.TK_REPEAT:
                RepeatStat(line);
                return false;
            case TokenKind.TK_FUNCTION:
                FuncStat(line);
                return false;
            case TokenKind.TK_LOCAL:
                _ls.Next();
                if (TestNext(TokenKind.TK_FUNCTION))
                    LocalFunc();
                else
                    LocalStat();
                return false;
            case TokenKind.TK_RETURN:
                RetStat();
                return true;
            case TokenKind.TK_BREAK:
                _ls.Next();
                BreakStat();
                return true;
            default:
                ExprStat();
                return false;
        }
    }

    private void Chunk()
    {
        bool isLast = false;
        EnterLevel();
        while (!isLast && !BlockFollow(_ls.T.Kind))
        {
            isLast = Statement();
            TestNext(';');
            _fs!.FreeReg = _fs.NActVar;
        }
        LeaveLevel();
    }
}
