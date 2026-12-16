namespace SkyEditor.Lua51.Compiler;

internal enum BinOpr
{
    OPR_ADD, OPR_SUB, OPR_MUL, OPR_DIV, OPR_MOD, OPR_POW,
    OPR_CONCAT,
    OPR_NE, OPR_EQ,
    OPR_LT, OPR_LE, OPR_GT, OPR_GE,
    OPR_AND, OPR_OR,
    OPR_NOBINOPR
}

internal enum UnOpr
{
    OPR_MINUS, OPR_NOT, OPR_LEN, OPR_NOUNOPR
}

internal enum ExpKind
{
    VVOID,
    VNIL,
    VTRUE,
    VFALSE,
    VK,         // Info = index of constant in K
    VKNUM,      // NVal = numerical value
    VLOCAL,     // Info = local register
    VUPVAL,     // Info = index of upvalue in Upvalues
    VGLOBAL,    // Info = index of table; Aux = index of global name in K
    VINDEXED,   // Info = table register; Aux = index register (or K)
    VJMP,       // Info = instruction pc
    VRELOCABLE, // Info = instruction pc
    VNONRELOC,  // Info = result register
    VCALL,      // Info = instruction pc
    VVARARG     // Info = instruction pc
}

internal struct ExpDesc
{
    public ExpKind K;
    public int Info;
    public int Aux;
    public double NVal;
    public int T; // patch list of 'exit when true'
    public int F; // patch list of 'exit when false'
}

internal struct UpvalDesc
{
    public byte K;
    public byte Info;
}

internal sealed class BlockCnt
{
    public BlockCnt? Previous;
    public int BreakList;
    public byte NActVar;
    public bool UpVal;
    public bool IsBreakable;
}

internal sealed class FuncState
{
    public required LuaProto F { get; init; }
    public Dictionary<LuaValue, int> ConstantsMap { get; } = [];
    public int? NilConstantIndex { get; set; }
    public FuncState? Prev { get; init; }
    public required LuaLexer Ls { get; init; }
    public BlockCnt? Bl { get; set; }
    public int Pc { get; set; }
    public int LastTarget { get; set; }
    public int Jpc { get; set; } = LuaLimits.NO_JUMP;
    public int FreeReg { get; set; }
    public int Nk => F.K.Count;
    public int Np => F.P.Count;
    public short NLocVars { get; set; }
    public byte NActVar { get; set; }
    public UpvalDesc[] Upvalues { get; } = new UpvalDesc[LuaLimits.LUAI_MAXUPVALUES];
    public ushort[] ActVar { get; } = new ushort[LuaLimits.LUAI_MAXVARS];
}

internal static class LuaCodeGen
{
    private static bool HasJumps(in ExpDesc e) => e.T != e.F;

    private static bool IsNumeral(in ExpDesc e) =>
        e.K == ExpKind.VKNUM && e.T == LuaLimits.NO_JUMP && e.F == LuaLimits.NO_JUMP;

    public static void Nil(FuncState fs, int from, int n)
    {
        if (fs.Pc > fs.LastTarget)
        {
            if (fs.Pc == 0)
            {
                if (from >= fs.NActVar)
                    return;
            }
            else
            {
                uint previous = fs.F.Code[fs.Pc - 1];
                if (OpCodeUtil.GetOpCode(previous) == OpCode.OP_LOADNIL)
                {
                    int pfrom = OpCodeUtil.GetArgA(previous);
                    int pto = OpCodeUtil.GetArgB(previous);
                    if (pfrom <= from && from <= pto + 1)
                    {
                        if (from + n - 1 > pto)
                        {
                            OpCodeUtil.SetArgB(ref previous, from + n - 1);
                            fs.F.Code[fs.Pc - 1] = previous;
                        }
                        return;
                    }
                }
            }
        }
        CodeABC(fs, OpCode.OP_LOADNIL, from, from + n - 1, 0);
    }

    public static int Jump(FuncState fs)
    {
        int jpc = fs.Jpc;
        fs.Jpc = LuaLimits.NO_JUMP;
        int j = CodeAsBx(fs, OpCode.OP_JMP, 0, LuaLimits.NO_JUMP);
        Concat(fs, ref j, jpc);
        return j;
    }

    public static void Ret(FuncState fs, int first, int nret)
    {
        CodeABC(fs, OpCode.OP_RETURN, first, nret + 1, 0);
    }

    private static int CondJump(FuncState fs, OpCode op, int a, int b, int c)
    {
        CodeABC(fs, op, a, b, c);
        return Jump(fs);
    }

    private static void FixJump(FuncState fs, int pc, int dest)
    {
        int offset = dest - (pc + 1);
        if (Math.Abs(offset) > OpCodeUtil.MAXARG_sBx)
        {
            fs.Ls.SyntaxError("control structure too long");
        }
        uint jmp = fs.F.Code[pc];
        OpCodeUtil.SetArgsBx(ref jmp, offset);
        fs.F.Code[pc] = jmp;
    }

    public static int GetLabel(FuncState fs)
    {
        fs.LastTarget = fs.Pc;
        return fs.Pc;
    }

    private static int GetJump(FuncState fs, int pc)
    {
        int offset = OpCodeUtil.GetArgsBx(fs.F.Code[pc]);
        if (offset == LuaLimits.NO_JUMP)
            return LuaLimits.NO_JUMP;
        return (pc + 1) + offset;
    }

    private static int GetJumpControlIndex(FuncState fs, int pc)
    {
        if (pc >= 1 && OpCodeUtil.TestTMode(OpCodeUtil.GetOpCode(fs.F.Code[pc - 1])))
            return pc - 1;
        return pc;
    }

    private static bool NeedValue(FuncState fs, int list)
    {
        for (; list != LuaLimits.NO_JUMP; list = GetJump(fs, list))
        {
            uint i = fs.F.Code[GetJumpControlIndex(fs, list)];
            if (OpCodeUtil.GetOpCode(i) != OpCode.OP_TESTSET)
                return true;
        }
        return false;
    }

    private static bool PatchTestReg(FuncState fs, int node, int reg)
    {
        int idx = GetJumpControlIndex(fs, node);
        uint i = fs.F.Code[idx];
        if (OpCodeUtil.GetOpCode(i) != OpCode.OP_TESTSET)
            return false;

        if (reg != OpCodeUtil.NO_REG && reg != OpCodeUtil.GetArgB(i))
        {
            OpCodeUtil.SetArgA(ref i, reg);
        }
        else
        {
            i = OpCodeUtil.CreateABC(OpCode.OP_TEST, OpCodeUtil.GetArgB(i), 0, OpCodeUtil.GetArgC(i));
        }

        fs.F.Code[idx] = i;
        return true;
    }

    private static void RemoveValues(FuncState fs, int list)
    {
        for (; list != LuaLimits.NO_JUMP; list = GetJump(fs, list))
        {
            PatchTestReg(fs, list, OpCodeUtil.NO_REG);
        }
    }

    private static void PatchListAux(FuncState fs, int list, int vtarget, int reg, int dtarget)
    {
        while (list != LuaLimits.NO_JUMP)
        {
            int next = GetJump(fs, list);
            if (PatchTestReg(fs, list, reg))
                FixJump(fs, list, vtarget);
            else
                FixJump(fs, list, dtarget);
            list = next;
        }
    }

    private static void DischargeJpc(FuncState fs)
    {
        PatchListAux(fs, fs.Jpc, fs.Pc, OpCodeUtil.NO_REG, fs.Pc);
        fs.Jpc = LuaLimits.NO_JUMP;
    }

    public static void PatchList(FuncState fs, int list, int target)
    {
        if (target == fs.Pc)
        {
            PatchToHere(fs, list);
        }
        else
        {
            PatchListAux(fs, list, target, OpCodeUtil.NO_REG, target);
        }
    }

    public static void PatchToHere(FuncState fs, int list)
    {
        GetLabel(fs);
        int jpc = fs.Jpc;
        Concat(fs, ref jpc, list);
        fs.Jpc = jpc;
    }

    public static void Concat(FuncState fs, ref int l1, int l2)
    {
        if (l2 == LuaLimits.NO_JUMP) return;
        if (l1 == LuaLimits.NO_JUMP)
        {
            l1 = l2;
        }
        else
        {
            int list = l1;
            int next;
            while ((next = GetJump(fs, list)) != LuaLimits.NO_JUMP)
            {
                list = next;
            }
            FixJump(fs, list, l2);
        }
    }

    public static void CheckStack(FuncState fs, int n)
    {
        int newstack = fs.FreeReg + n;
        if (newstack > fs.F.MaxStackSize)
        {
            if (newstack >= LuaLimits.MAXSTACK)
            {
                fs.Ls.SyntaxError("function or expression too complex");
            }
            fs.F.MaxStackSize = (byte)newstack;
        }
    }

    public static void ReserveRegs(FuncState fs, int n)
    {
        CheckStack(fs, n);
        fs.FreeReg += n;
    }

    private static void FreeReg(FuncState fs, int reg)
    {
        if (!OpCodeUtil.IsK(reg) && reg >= fs.NActVar)
        {
            fs.FreeReg--;
        }
    }

    private static void FreeExp(FuncState fs, in ExpDesc e)
    {
        if (e.K == ExpKind.VNONRELOC)
        {
            FreeReg(fs, e.Info);
        }
    }

    private static int AddK(FuncState fs, LuaValue v)
    {
        if (v.Type == LuaValueType.Nil)
        {
            if (fs.NilConstantIndex.HasValue)
            {
                return fs.NilConstantIndex.Value;
            }
            int idx = AddConstantEntry(fs, v);
            fs.NilConstantIndex = idx;
            return idx;
        }

        if (fs.ConstantsMap.TryGetValue(v, out int existing))
        {
            return existing;
        }

        int newIdx = AddConstantEntry(fs, v);
        fs.ConstantsMap[v] = newIdx;
        return newIdx;
    }

    private static int AddConstantEntry(FuncState fs, LuaValue v)
    {
        if (fs.F.K.Count >= OpCodeUtil.MAXARG_Bx)
        {
            fs.Ls.SyntaxError("constant table overflow");
        }
        int idx = fs.F.K.Count;
        fs.F.K.Add(v);
        return idx;
    }

    public static int StringK(FuncState fs, LuaString s) => AddK(fs, LuaValue.FromString(s));
    public static int NumberK(FuncState fs, double r) => AddK(fs, LuaValue.FromNumber(r));
    private static int BoolK(FuncState fs, bool b) => AddK(fs, LuaValue.FromBoolean(b));
    private static int NilK(FuncState fs) => AddK(fs, LuaValue.Nil);

    public static void SetReturns(FuncState fs, ref ExpDesc e, int nresults)
    {
        if (e.K == ExpKind.VCALL)
        {
            uint insn = fs.F.Code[e.Info];
            OpCodeUtil.SetArgC(ref insn, nresults + 1);
            fs.F.Code[e.Info] = insn;
        }
        else if (e.K == ExpKind.VVARARG)
        {
            uint insn = fs.F.Code[e.Info];
            OpCodeUtil.SetArgB(ref insn, nresults + 1);
            OpCodeUtil.SetArgA(ref insn, fs.FreeReg);
            fs.F.Code[e.Info] = insn;
            ReserveRegs(fs, 1);
        }
    }

    public static void SetMultiRet(FuncState fs, ref ExpDesc e) =>
        SetReturns(fs, ref e, LuaLimits.LUA_MULTRET);

    public static void SetOneRet(FuncState fs, ref ExpDesc e)
    {
        if (e.K == ExpKind.VCALL)
        {
            e.K = ExpKind.VNONRELOC;
            e.Info = OpCodeUtil.GetArgA(fs.F.Code[e.Info]);
        }
        else if (e.K == ExpKind.VVARARG)
        {
            uint insn = fs.F.Code[e.Info];
            OpCodeUtil.SetArgB(ref insn, 2);
            fs.F.Code[e.Info] = insn;
            e.K = ExpKind.VRELOCABLE;
        }
    }

    public static void DischargeVars(FuncState fs, ref ExpDesc e)
    {
        switch (e.K)
        {
            case ExpKind.VLOCAL:
                e.K = ExpKind.VNONRELOC;
                break;
            case ExpKind.VUPVAL:
                e.Info = CodeABC(fs, OpCode.OP_GETUPVAL, 0, e.Info, 0);
                e.K = ExpKind.VRELOCABLE;
                break;
            case ExpKind.VGLOBAL:
                e.Info = CodeABx(fs, OpCode.OP_GETGLOBAL, 0, (uint)e.Info);
                e.K = ExpKind.VRELOCABLE;
                break;
            case ExpKind.VINDEXED:
                FreeReg(fs, e.Aux);
                FreeReg(fs, e.Info);
                e.Info = CodeABC(fs, OpCode.OP_GETTABLE, 0, e.Info, e.Aux);
                e.K = ExpKind.VRELOCABLE;
                break;
            case ExpKind.VVARARG:
            case ExpKind.VCALL:
                SetOneRet(fs, ref e);
                break;
        }
    }

    private static int CodeLabel(FuncState fs, int a, int b, int jump)
    {
        GetLabel(fs);
        return CodeABC(fs, OpCode.OP_LOADBOOL, a, b, jump);
    }

    private static void Discharge2Reg(FuncState fs, ref ExpDesc e, int reg)
    {
        DischargeVars(fs, ref e);
        switch (e.K)
        {
            case ExpKind.VNIL:
                Nil(fs, reg, 1);
                break;
            case ExpKind.VFALSE:
            case ExpKind.VTRUE:
                CodeABC(fs, OpCode.OP_LOADBOOL, reg, e.K == ExpKind.VTRUE ? 1 : 0, 0);
                break;
            case ExpKind.VK:
                CodeABx(fs, OpCode.OP_LOADK, reg, (uint)e.Info);
                break;
            case ExpKind.VKNUM:
                CodeABx(fs, OpCode.OP_LOADK, reg, (uint)NumberK(fs, e.NVal));
                break;
            case ExpKind.VRELOCABLE:
            {
                uint insn = fs.F.Code[e.Info];
                OpCodeUtil.SetArgA(ref insn, reg);
                fs.F.Code[e.Info] = insn;
                break;
            }
            case ExpKind.VNONRELOC:
                if (reg != e.Info)
                {
                    CodeABC(fs, OpCode.OP_MOVE, reg, e.Info, 0);
                }
                break;
            default:
                return; // VVOID or VJMP
        }
        e.Info = reg;
        e.K = ExpKind.VNONRELOC;
    }

    private static void Discharge2AnyReg(FuncState fs, ref ExpDesc e)
    {
        if (e.K != ExpKind.VNONRELOC)
        {
            ReserveRegs(fs, 1);
            Discharge2Reg(fs, ref e, fs.FreeReg - 1);
        }
    }

    private static void Exp2Reg(FuncState fs, ref ExpDesc e, int reg)
    {
        Discharge2Reg(fs, ref e, reg);
        if (e.K == ExpKind.VJMP)
        {
            Concat(fs, ref e.T, e.Info);
        }
        if (HasJumps(e))
        {
            int pF = LuaLimits.NO_JUMP;
            int pT = LuaLimits.NO_JUMP;
            if (NeedValue(fs, e.T) || NeedValue(fs, e.F))
            {
                int fj = e.K == ExpKind.VJMP ? LuaLimits.NO_JUMP : Jump(fs);
                pF = CodeLabel(fs, reg, 0, 1);
                pT = CodeLabel(fs, reg, 1, 0);
                PatchToHere(fs, fj);
            }
            int final = GetLabel(fs);
            PatchListAux(fs, e.F, final, reg, pF);
            PatchListAux(fs, e.T, final, reg, pT);
        }
        e.F = e.T = LuaLimits.NO_JUMP;
        e.Info = reg;
        e.K = ExpKind.VNONRELOC;
    }

    public static void Exp2NextReg(FuncState fs, ref ExpDesc e)
    {
        DischargeVars(fs, ref e);
        FreeExp(fs, e);
        ReserveRegs(fs, 1);
        Exp2Reg(fs, ref e, fs.FreeReg - 1);
    }

    public static int Exp2AnyReg(FuncState fs, ref ExpDesc e)
    {
        DischargeVars(fs, ref e);
        if (e.K == ExpKind.VNONRELOC)
        {
            if (!HasJumps(e)) return e.Info;
            if (e.Info >= fs.NActVar)
            {
                Exp2Reg(fs, ref e, e.Info);
                return e.Info;
            }
        }
        Exp2NextReg(fs, ref e);
        return e.Info;
    }

    public static void Exp2Val(FuncState fs, ref ExpDesc e)
    {
        if (HasJumps(e))
            Exp2AnyReg(fs, ref e);
        else
            DischargeVars(fs, ref e);
    }

    public static int Exp2RK(FuncState fs, ref ExpDesc e)
    {
        Exp2Val(fs, ref e);
        switch (e.K)
        {
            case ExpKind.VKNUM:
            case ExpKind.VTRUE:
            case ExpKind.VFALSE:
            case ExpKind.VNIL:
                if (fs.Nk <= OpCodeUtil.MAXINDEXRK)
                {
                    e.Info = e.K == ExpKind.VNIL
                        ? NilK(fs)
                        : e.K == ExpKind.VKNUM
                            ? NumberK(fs, e.NVal)
                            : BoolK(fs, e.K == ExpKind.VTRUE);
                    e.K = ExpKind.VK;
                    return OpCodeUtil.RkAsk(e.Info);
                }
                break;
            case ExpKind.VK:
                if (e.Info <= OpCodeUtil.MAXINDEXRK)
                {
                    return OpCodeUtil.RkAsk(e.Info);
                }
                break;
        }
        return Exp2AnyReg(fs, ref e);
    }

    public static void StoreVar(FuncState fs, ref ExpDesc var, ref ExpDesc ex)
    {
        switch (var.K)
        {
            case ExpKind.VLOCAL:
                FreeExp(fs, ex);
                Exp2Reg(fs, ref ex, var.Info);
                return;
            case ExpKind.VUPVAL:
            {
                int e = Exp2AnyReg(fs, ref ex);
                CodeABC(fs, OpCode.OP_SETUPVAL, e, var.Info, 0);
                break;
            }
            case ExpKind.VGLOBAL:
            {
                int e = Exp2AnyReg(fs, ref ex);
                CodeABx(fs, OpCode.OP_SETGLOBAL, e, (uint)var.Info);
                break;
            }
            case ExpKind.VINDEXED:
            {
                int e = Exp2RK(fs, ref ex);
                CodeABC(fs, OpCode.OP_SETTABLE, var.Info, var.Aux, e);
                break;
            }
        }
        FreeExp(fs, ex);
    }

    public static void Self(FuncState fs, ref ExpDesc e, ref ExpDesc key)
    {
        Exp2AnyReg(fs, ref e);
        FreeExp(fs, e);
        int func = fs.FreeReg;
        ReserveRegs(fs, 2);
        CodeABC(fs, OpCode.OP_SELF, func, e.Info, Exp2RK(fs, ref key));
        FreeExp(fs, key);
        e.Info = func;
        e.K = ExpKind.VNONRELOC;
    }

    private static void InvertJump(FuncState fs, ref ExpDesc e)
    {
        int idx = GetJumpControlIndex(fs, e.Info);
        uint insn = fs.F.Code[idx];
        OpCodeUtil.SetArgA(ref insn, OpCodeUtil.GetArgA(insn) == 0 ? 1 : 0);
        fs.F.Code[idx] = insn;
    }

    private static int JumpOnCond(FuncState fs, ref ExpDesc e, int cond)
    {
        if (e.K == ExpKind.VRELOCABLE)
        {
            uint ie = fs.F.Code[e.Info];
            if (OpCodeUtil.GetOpCode(ie) == OpCode.OP_NOT)
            {
                fs.Pc--;
                return CondJump(fs, OpCode.OP_TEST, OpCodeUtil.GetArgB(ie), 0, cond == 0 ? 1 : 0);
            }
        }
        Discharge2AnyReg(fs, ref e);
        FreeExp(fs, e);
        return CondJump(fs, OpCode.OP_TESTSET, OpCodeUtil.NO_REG, e.Info, cond);
    }

    public static void GoIfTrue(FuncState fs, ref ExpDesc e)
    {
        int pc;
        DischargeVars(fs, ref e);
        switch (e.K)
        {
            case ExpKind.VK:
            case ExpKind.VKNUM:
            case ExpKind.VTRUE:
                pc = LuaLimits.NO_JUMP;
                break;
            case ExpKind.VJMP:
                InvertJump(fs, ref e);
                pc = e.Info;
                break;
            default:
                pc = JumpOnCond(fs, ref e, 0);
                break;
        }
        Concat(fs, ref e.F, pc);
        PatchToHere(fs, e.T);
        e.T = LuaLimits.NO_JUMP;
    }

    private static void GoIfFalse(FuncState fs, ref ExpDesc e)
    {
        int pc;
        DischargeVars(fs, ref e);
        switch (e.K)
        {
            case ExpKind.VNIL:
            case ExpKind.VFALSE:
                pc = LuaLimits.NO_JUMP;
                break;
            case ExpKind.VJMP:
                pc = e.Info;
                break;
            default:
                pc = JumpOnCond(fs, ref e, 1);
                break;
        }
        Concat(fs, ref e.T, pc);
        PatchToHere(fs, e.F);
        e.F = LuaLimits.NO_JUMP;
    }

    private static void CodeNot(FuncState fs, ref ExpDesc e)
    {
        DischargeVars(fs, ref e);
        switch (e.K)
        {
            case ExpKind.VNIL:
            case ExpKind.VFALSE:
                e.K = ExpKind.VTRUE;
                break;
            case ExpKind.VK:
            case ExpKind.VKNUM:
            case ExpKind.VTRUE:
                e.K = ExpKind.VFALSE;
                break;
            case ExpKind.VJMP:
                InvertJump(fs, ref e);
                break;
            case ExpKind.VRELOCABLE:
            case ExpKind.VNONRELOC:
                Discharge2AnyReg(fs, ref e);
                FreeExp(fs, e);
                e.Info = CodeABC(fs, OpCode.OP_NOT, 0, e.Info, 0);
                e.K = ExpKind.VRELOCABLE;
                break;
        }
        (e.F, e.T) = (e.T, e.F);
        RemoveValues(fs, e.F);
        RemoveValues(fs, e.T);
    }

    public static void Indexed(FuncState fs, ref ExpDesc t, ref ExpDesc k)
    {
        t.Aux = Exp2RK(fs, ref k);
        t.K = ExpKind.VINDEXED;
    }

    private static bool ConstFolding(OpCode op, ref ExpDesc e1, in ExpDesc e2)
    {
        if (!IsNumeral(e1) || !IsNumeral(e2)) return false;
        double v1 = e1.NVal;
        double v2 = e2.NVal;
        double r;
        switch (op)
        {
            case OpCode.OP_ADD: r = v1 + v2; break;
            case OpCode.OP_SUB: r = v1 - v2; break;
            case OpCode.OP_MUL: r = v1 * v2; break;
            case OpCode.OP_DIV:
                if (v2 == 0) return false;
                r = v1 / v2;
                break;
            case OpCode.OP_MOD:
                if (v2 == 0) return false;
                r = v1 - Math.Floor(v1 / v2) * v2;
                break;
            case OpCode.OP_POW: r = Math.Pow(v1, v2); break;
            case OpCode.OP_UNM: r = -v1; break;
            case OpCode.OP_LEN: return false;
            default: r = 0; break;
        }
        if (double.IsNaN(r)) return false;
        e1.NVal = r;
        return true;
    }

    private static void CodeArith(FuncState fs, OpCode op, ref ExpDesc e1, ref ExpDesc e2)
    {
        if (ConstFolding(op, ref e1, e2)) return;

        int o2 = op != OpCode.OP_UNM && op != OpCode.OP_LEN ? Exp2RK(fs, ref e2) : 0;
        int o1 = Exp2RK(fs, ref e1);
        if (o1 > o2)
        {
            FreeExp(fs, e1);
            FreeExp(fs, e2);
        }
        else
        {
            FreeExp(fs, e2);
            FreeExp(fs, e1);
        }
        e1.Info = CodeABC(fs, op, 0, o1, o2);
        e1.K = ExpKind.VRELOCABLE;
    }

    private static void CodeComp(FuncState fs, OpCode op, int cond, ref ExpDesc e1, ref ExpDesc e2)
    {
        int o1 = Exp2RK(fs, ref e1);
        int o2 = Exp2RK(fs, ref e2);
        FreeExp(fs, e2);
        FreeExp(fs, e1);
        if (cond == 0 && op != OpCode.OP_EQ)
        {
            (o1, o2) = (o2, o1);
            cond = 1;
        }
        e1.Info = CondJump(fs, op, cond, o1, o2);
        e1.K = ExpKind.VJMP;
    }

    public static void Prefix(FuncState fs, UnOpr op, ref ExpDesc e)
    {
        ExpDesc e2 = new() { T = LuaLimits.NO_JUMP, F = LuaLimits.NO_JUMP, K = ExpKind.VKNUM, NVal = 0 };
        switch (op)
        {
            case UnOpr.OPR_MINUS:
                if (!IsNumeral(e))
                    Exp2AnyReg(fs, ref e);
                CodeArith(fs, OpCode.OP_UNM, ref e, ref e2);
                break;
            case UnOpr.OPR_NOT:
                CodeNot(fs, ref e);
                break;
            case UnOpr.OPR_LEN:
                Exp2AnyReg(fs, ref e);
                CodeArith(fs, OpCode.OP_LEN, ref e, ref e2);
                break;
        }
    }

    public static void Infix(FuncState fs, BinOpr op, ref ExpDesc v)
    {
        switch (op)
        {
            case BinOpr.OPR_AND:
                GoIfTrue(fs, ref v);
                break;
            case BinOpr.OPR_OR:
                GoIfFalse(fs, ref v);
                break;
            case BinOpr.OPR_CONCAT:
                Exp2NextReg(fs, ref v);
                break;
            case BinOpr.OPR_ADD:
            case BinOpr.OPR_SUB:
            case BinOpr.OPR_MUL:
            case BinOpr.OPR_DIV:
            case BinOpr.OPR_MOD:
            case BinOpr.OPR_POW:
                if (!IsNumeral(v)) Exp2RK(fs, ref v);
                break;
            default:
                Exp2RK(fs, ref v);
                break;
        }
    }

    public static void Posfix(FuncState fs, BinOpr op, ref ExpDesc e1, ref ExpDesc e2)
    {
        switch (op)
        {
            case BinOpr.OPR_AND:
                DischargeVars(fs, ref e2);
                Concat(fs, ref e2.F, e1.F);
                e1 = e2;
                break;
            case BinOpr.OPR_OR:
                DischargeVars(fs, ref e2);
                Concat(fs, ref e2.T, e1.T);
                e1 = e2;
                break;
            case BinOpr.OPR_CONCAT:
                Exp2Val(fs, ref e2);
                if (e2.K == ExpKind.VRELOCABLE && OpCodeUtil.GetOpCode(fs.F.Code[e2.Info]) == OpCode.OP_CONCAT)
                {
                    FreeExp(fs, e1);
                    uint insn = fs.F.Code[e2.Info];
                    OpCodeUtil.SetArgB(ref insn, e1.Info);
                    fs.F.Code[e2.Info] = insn;
                    e1.K = ExpKind.VRELOCABLE;
                    e1.Info = e2.Info;
                }
                else
                {
                    Exp2NextReg(fs, ref e2);
                    CodeArith(fs, OpCode.OP_CONCAT, ref e1, ref e2);
                }
                break;
            case BinOpr.OPR_ADD: CodeArith(fs, OpCode.OP_ADD, ref e1, ref e2); break;
            case BinOpr.OPR_SUB: CodeArith(fs, OpCode.OP_SUB, ref e1, ref e2); break;
            case BinOpr.OPR_MUL: CodeArith(fs, OpCode.OP_MUL, ref e1, ref e2); break;
            case BinOpr.OPR_DIV: CodeArith(fs, OpCode.OP_DIV, ref e1, ref e2); break;
            case BinOpr.OPR_MOD: CodeArith(fs, OpCode.OP_MOD, ref e1, ref e2); break;
            case BinOpr.OPR_POW: CodeArith(fs, OpCode.OP_POW, ref e1, ref e2); break;
            case BinOpr.OPR_EQ: CodeComp(fs, OpCode.OP_EQ, 1, ref e1, ref e2); break;
            case BinOpr.OPR_NE: CodeComp(fs, OpCode.OP_EQ, 0, ref e1, ref e2); break;
            case BinOpr.OPR_LT: CodeComp(fs, OpCode.OP_LT, 1, ref e1, ref e2); break;
            case BinOpr.OPR_LE: CodeComp(fs, OpCode.OP_LE, 1, ref e1, ref e2); break;
            case BinOpr.OPR_GT: CodeComp(fs, OpCode.OP_LT, 0, ref e1, ref e2); break;
            case BinOpr.OPR_GE: CodeComp(fs, OpCode.OP_LE, 0, ref e1, ref e2); break;
        }
    }

    public static void FixLine(FuncState fs, int line)
    {
        fs.F.LineInfo[fs.Pc - 1] = line;
    }

    private static int Code(FuncState fs, uint i, int line)
    {
        LuaProto f = fs.F;
        DischargeJpc(fs);
        if (fs.Pc < f.Code.Count)
        {
            f.Code[fs.Pc] = i;
            f.LineInfo[fs.Pc] = line;
        }
        else
        {
            f.Code.Add(i);
            f.LineInfo.Add(line);
        }
        return fs.Pc++;
    }

    public static int CodeABC(FuncState fs, OpCode o, int a, int b, int c) =>
        Code(fs, OpCodeUtil.CreateABC(o, a, b, c), fs.Ls.LastLine);

    public static int CodeABx(FuncState fs, OpCode o, int a, uint bc) =>
        Code(fs, OpCodeUtil.CreateABx(o, a, bc), fs.Ls.LastLine);

    public static int CodeAsBx(FuncState fs, OpCode o, int a, int sBx) =>
        CodeABx(fs, o, a, (uint)(sBx + OpCodeUtil.MAXARG_sBx));

    public static void SetList(FuncState fs, int baseReg, int nelems, int tostore)
    {
        int c = (nelems - 1) / OpCodeUtil.LFIELDS_PER_FLUSH + 1;
        int b = tostore == LuaLimits.LUA_MULTRET ? 0 : tostore;
        if (c <= OpCodeUtil.MAXARG_C)
        {
            CodeABC(fs, OpCode.OP_SETLIST, baseReg, b, c);
        }
        else
        {
            CodeABC(fs, OpCode.OP_SETLIST, baseReg, b, 0);
            Code(fs, (uint)c, fs.Ls.LastLine);
        }
        fs.FreeReg = baseReg + 1;
    }
}
