namespace SkyEditor.Lua51.Compiler;

internal enum OpMode
{
    iABC = 0,
    iABx = 1,
    iAsBx = 2
}

internal enum OpArgMask
{
    OpArgN = 0,
    OpArgU = 1,
    OpArgR = 2,
    OpArgK = 3
}

internal enum OpCode
{
    OP_MOVE = 0,
    OP_LOADK,
    OP_LOADBOOL,
    OP_LOADNIL,
    OP_GETUPVAL,
    OP_GETGLOBAL,
    OP_GETTABLE,
    OP_SETGLOBAL,
    OP_SETUPVAL,
    OP_SETTABLE,
    OP_NEWTABLE,
    OP_SELF,
    OP_ADD,
    OP_SUB,
    OP_MUL,
    OP_DIV,
    OP_MOD,
    OP_POW,
    OP_UNM,
    OP_NOT,
    OP_LEN,
    OP_CONCAT,
    OP_JMP,
    OP_EQ,
    OP_LT,
    OP_LE,
    OP_TEST,
    OP_TESTSET,
    OP_CALL,
    OP_TAILCALL,
    OP_RETURN,
    OP_FORLOOP,
    OP_FORPREP,
    OP_TFORLOOP,
    OP_SETLIST,
    OP_CLOSE,
    OP_CLOSURE,
    OP_VARARG
}

internal static class OpCodeUtil
{
    public const int SIZE_C = 9;
    public const int SIZE_B = 9;
    public const int SIZE_Bx = SIZE_C + SIZE_B;
    public const int SIZE_A = 8;
    public const int SIZE_OP = 6;

    public const int POS_OP = 0;
    public const int POS_A = POS_OP + SIZE_OP;
    public const int POS_C = POS_A + SIZE_A;
    public const int POS_B = POS_C + SIZE_C;
    public const int POS_Bx = POS_C;

    public const int MAXARG_Bx = (1 << SIZE_Bx) - 1;
    public const int MAXARG_sBx = MAXARG_Bx >> 1;

    public const int MAXARG_A = (1 << SIZE_A) - 1;
    public const int MAXARG_B = (1 << SIZE_B) - 1;
    public const int MAXARG_C = (1 << SIZE_C) - 1;

    public const int BITRK = 1 << (SIZE_B - 1);
    public const int MAXINDEXRK = BITRK - 1;
    public const int NO_REG = MAXARG_A;
    public const int LFIELDS_PER_FLUSH = 50;

    private static uint Mask1(int n, int p) => (~((~0u) << n)) << p;
    private static uint Mask0(int n, int p) => ~Mask1(n, p);

    public static OpCode GetOpCode(uint i) => (OpCode)((i >> POS_OP) & Mask1(SIZE_OP, 0));
    public static void SetOpCode(ref uint i, OpCode o) =>
        i = (i & Mask0(SIZE_OP, POS_OP)) | (((uint)o << POS_OP) & Mask1(SIZE_OP, POS_OP));

    public static int GetArgA(uint i) => (int)((i >> POS_A) & Mask1(SIZE_A, 0));
    public static void SetArgA(ref uint i, int u) =>
        i = (i & Mask0(SIZE_A, POS_A)) | (((uint)u << POS_A) & Mask1(SIZE_A, POS_A));

    public static int GetArgB(uint i) => (int)((i >> POS_B) & Mask1(SIZE_B, 0));
    public static void SetArgB(ref uint i, int b) =>
        i = (i & Mask0(SIZE_B, POS_B)) | (((uint)b << POS_B) & Mask1(SIZE_B, POS_B));

    public static int GetArgC(uint i) => (int)((i >> POS_C) & Mask1(SIZE_C, 0));
    public static void SetArgC(ref uint i, int c) =>
        i = (i & Mask0(SIZE_C, POS_C)) | (((uint)c << POS_C) & Mask1(SIZE_C, POS_C));

    public static int GetArgBx(uint i) => (int)((i >> POS_Bx) & Mask1(SIZE_Bx, 0));
    public static void SetArgBx(ref uint i, int bx) =>
        i = (i & Mask0(SIZE_Bx, POS_Bx)) | (((uint)bx << POS_Bx) & Mask1(SIZE_Bx, POS_Bx));

    public static int GetArgsBx(uint i) => GetArgBx(i) - MAXARG_sBx;
    public static void SetArgsBx(ref uint i, int sbx) => SetArgBx(ref i, sbx + MAXARG_sBx);

    public static uint CreateABC(OpCode o, int a, int b, int c) =>
        ((uint)o << POS_OP) | ((uint)a << POS_A) | ((uint)b << POS_B) | ((uint)c << POS_C);

    public static uint CreateABx(OpCode o, int a, uint bx) =>
        ((uint)o << POS_OP) | ((uint)a << POS_A) | (bx << POS_Bx);

    public static bool IsK(int x) => (x & BITRK) != 0;
    public static int IndexK(int r) => r & ~BITRK;
    public static int RkAsk(int x) => x | BITRK;

    private static byte Mode(int t, int a, OpArgMask b, OpArgMask c, OpMode m) =>
        (byte)((t << 7) | (a << 6) | ((int)b << 4) | ((int)c << 2) | (int)m);

    private static readonly byte[] OpModes =
    [
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgN, OpMode.iABC),  // OP_MOVE
        Mode(0, 1, OpArgMask.OpArgK, OpArgMask.OpArgN, OpMode.iABx),  // OP_LOADK
        Mode(0, 1, OpArgMask.OpArgU, OpArgMask.OpArgU, OpMode.iABC),  // OP_LOADBOOL
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgN, OpMode.iABC),  // OP_LOADNIL
        Mode(0, 1, OpArgMask.OpArgU, OpArgMask.OpArgN, OpMode.iABC),  // OP_GETUPVAL
        Mode(0, 1, OpArgMask.OpArgK, OpArgMask.OpArgN, OpMode.iABx),  // OP_GETGLOBAL
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgK, OpMode.iABC),  // OP_GETTABLE
        Mode(0, 0, OpArgMask.OpArgK, OpArgMask.OpArgN, OpMode.iABx),  // OP_SETGLOBAL
        Mode(0, 0, OpArgMask.OpArgU, OpArgMask.OpArgN, OpMode.iABC),  // OP_SETUPVAL
        Mode(0, 0, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_SETTABLE
        Mode(0, 1, OpArgMask.OpArgU, OpArgMask.OpArgU, OpMode.iABC),  // OP_NEWTABLE
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgK, OpMode.iABC),  // OP_SELF
        Mode(0, 1, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_ADD
        Mode(0, 1, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_SUB
        Mode(0, 1, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_MUL
        Mode(0, 1, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_DIV
        Mode(0, 1, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_MOD
        Mode(0, 1, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_POW
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgN, OpMode.iABC),  // OP_UNM
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgN, OpMode.iABC),  // OP_NOT
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgN, OpMode.iABC),  // OP_LEN
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgR, OpMode.iABC),  // OP_CONCAT
        Mode(0, 0, OpArgMask.OpArgR, OpArgMask.OpArgN, OpMode.iAsBx), // OP_JMP
        Mode(1, 0, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_EQ
        Mode(1, 0, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_LT
        Mode(1, 0, OpArgMask.OpArgK, OpArgMask.OpArgK, OpMode.iABC),  // OP_LE
        Mode(1, 1, OpArgMask.OpArgR, OpArgMask.OpArgU, OpMode.iABC),  // OP_TEST
        Mode(1, 1, OpArgMask.OpArgR, OpArgMask.OpArgU, OpMode.iABC),  // OP_TESTSET
        Mode(0, 1, OpArgMask.OpArgU, OpArgMask.OpArgU, OpMode.iABC),  // OP_CALL
        Mode(0, 1, OpArgMask.OpArgU, OpArgMask.OpArgU, OpMode.iABC),  // OP_TAILCALL
        Mode(0, 0, OpArgMask.OpArgU, OpArgMask.OpArgN, OpMode.iABC),  // OP_RETURN
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgN, OpMode.iAsBx), // OP_FORLOOP
        Mode(0, 1, OpArgMask.OpArgR, OpArgMask.OpArgN, OpMode.iAsBx), // OP_FORPREP
        Mode(1, 0, OpArgMask.OpArgN, OpArgMask.OpArgU, OpMode.iABC),  // OP_TFORLOOP
        Mode(0, 0, OpArgMask.OpArgU, OpArgMask.OpArgU, OpMode.iABC),  // OP_SETLIST
        Mode(0, 0, OpArgMask.OpArgN, OpArgMask.OpArgN, OpMode.iABC),  // OP_CLOSE
        Mode(0, 1, OpArgMask.OpArgU, OpArgMask.OpArgN, OpMode.iABx),  // OP_CLOSURE
        Mode(0, 1, OpArgMask.OpArgU, OpArgMask.OpArgN, OpMode.iABC),  // OP_VARARG
    ];

    public static OpMode GetOpMode(OpCode m) => (OpMode)(OpModes[(int)m] & 3);
    public static OpArgMask GetBMode(OpCode m) => (OpArgMask)((OpModes[(int)m] >> 4) & 3);
    public static OpArgMask GetCMode(OpCode m) => (OpArgMask)((OpModes[(int)m] >> 2) & 3);
    public static bool TestAMode(OpCode m) => (OpModes[(int)m] & (1 << 6)) != 0;
    public static bool TestTMode(OpCode m) => (OpModes[(int)m] & (1 << 7)) != 0;
}
