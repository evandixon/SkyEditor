// Code from EveryFileExplorer, accessed 2017-12-24
// https://github.com/Gericom/EveryFileExplorer/blob/master/LibEveryFileExplorer/GFX/ETC1.cs
// Ported from System.Drawing to SkiaSharp.

using SkiaSharp;

namespace EveryFileExplorer
{
    public class ETC1
    {
        private static readonly int[,] ETC1Modifiers =
        {
            { 2, 8 },
            { 5, 17 },
            { 9, 29 },
            { 13, 42 },
            { 18, 60 },
            { 24, 80 },
            { 33, 106 },
            { 47, 183 }
        };

        private static int GenModifier(out SKColor BaseColor, SKColor[] Pixels)
        {
            SKColor Max = SKColors.White;
            SKColor Min = SKColors.Black;
            int MinY = int.MaxValue;
            int MaxY = int.MinValue;
            for (int i = 0; i < 8; i++)
            {
                if (Pixels[i].Alpha == 0) continue;
                int Y = (Pixels[i].Red + Pixels[i].Green + Pixels[i].Blue) / 3;
                if (Y > MaxY)
                {
                    MaxY = Y;
                    Max = Pixels[i];
                }
                if (Y < MinY)
                {
                    MinY = Y;
                    Min = Pixels[i];
                }
            }

            int DiffMean = ((Max.Red - Min.Red) + (Max.Green - Min.Green) + (Max.Blue - Min.Blue)) / 3;

            int ModDiff = int.MaxValue;
            int Modifier = -1;
            int Mode = -1;

            for (int i = 0; i < 8; i++)
            {
                int SS = ETC1Modifiers[i, 0] * 2;
                int SB = ETC1Modifiers[i, 0] + ETC1Modifiers[i, 1];
                int BB = ETC1Modifiers[i, 1] * 2;
                if (SS > 255) SS = 255;
                if (SB > 255) SB = 255;
                if (BB > 255) BB = 255;
                if (System.Math.Abs(DiffMean - SS) < ModDiff)
                {
                    ModDiff = System.Math.Abs(DiffMean - SS);
                    Modifier = i;
                    Mode = 0;
                }
                if (System.Math.Abs(DiffMean - SB) < ModDiff)
                {
                    ModDiff = System.Math.Abs(DiffMean - SB);
                    Modifier = i;
                    Mode = 1;
                }
                if (System.Math.Abs(DiffMean - BB) < ModDiff)
                {
                    ModDiff = System.Math.Abs(DiffMean - BB);
                    Modifier = i;
                    Mode = 2;
                }
            }

            if (Mode == 1)
            {
                float div1 = (float)ETC1Modifiers[Modifier, 0] / (float)ETC1Modifiers[Modifier, 1];
                float div2 = 1f - div1;
                BaseColor = new SKColor(
                    (byte)(Min.Red * div1 + Max.Red * div2),
                    (byte)(Min.Green * div1 + Max.Green * div2),
                    (byte)(Min.Blue * div1 + Max.Blue * div2));
            }
            else
            {
                BaseColor = new SKColor(
                    (byte)((Min.Red + Max.Red) / 2),
                    (byte)((Min.Green + Max.Green) / 2),
                    (byte)((Min.Blue + Max.Blue) / 2));
            }
            return Modifier;
        }

        private static ulong GenHorizontal(SKColor[] Colors)
        {
            ulong data = 0;
            SetFlipMode(ref data, false);
            //Left
            SKColor[] Left = GetLeftColors(Colors);
            SKColor basec1;
            int mod = GenModifier(out basec1, Left);
            SetTable1(ref data, mod);
            GenPixDiff(ref data, Left, basec1, mod, 0, 2, 0, 4);
            //Right
            SKColor[] Right = GetRightColors(Colors);
            SKColor basec2;
            mod = GenModifier(out basec2, Right);
            SetTable2(ref data, mod);
            GenPixDiff(ref data, Right, basec2, mod, 2, 4, 0, 4);
            SetBaseColors(ref data, basec1, basec2);
            return data;
        }

        private static ulong GenVertical(SKColor[] Colors)
        {
            ulong data = 0;
            SetFlipMode(ref data, true);
            //Top
            SKColor[] Top = GetTopColors(Colors);
            SKColor basec1;
            int mod = GenModifier(out basec1, Top);
            SetTable1(ref data, mod);
            GenPixDiff(ref data, Top, basec1, mod, 0, 4, 0, 2);
            //Bottom
            SKColor[] Bottom = GetBottomColors(Colors);
            SKColor basec2;
            mod = GenModifier(out basec2, Bottom);
            SetTable2(ref data, mod);
            GenPixDiff(ref data, Bottom, basec2, mod, 0, 4, 2, 4);
            SetBaseColors(ref data, basec1, basec2);
            return data;
        }

        private static int GetScore(SKColor[] Original, SKColor[] Encode)
        {
            int Diff = 0;
            for (int i = 0; i < 4 * 4; i++)
            {
                Diff += System.Math.Abs(Encode[i].Red - Original[i].Red);
                Diff += System.Math.Abs(Encode[i].Green - Original[i].Green);
                Diff += System.Math.Abs(Encode[i].Blue - Original[i].Blue);
            }
            return Diff;
        }

        public static ulong GenETC1(SKColor[] Colors)
        {
            ulong Horizontal = GenHorizontal(Colors);
            ulong Vertical = GenVertical(Colors);
            int HorizontalScore = GetScore(Colors, DecodeETC1(Horizontal));
            int VerticalScore = GetScore(Colors, DecodeETC1(Vertical));
            return (HorizontalScore < VerticalScore) ? Horizontal : Vertical;
        }

        private static void GenPixDiff(ref ulong Data, SKColor[] Pixels, SKColor BaseColor, int Modifier, int XOffs, int XEnd, int YOffs, int YEnd)
        {
            int BaseMean = (BaseColor.Red + BaseColor.Green + BaseColor.Blue) / 3;
            int i = 0;
            for (int yy = YOffs; yy < YEnd; yy++)
            {
                for (int xx = XOffs; xx < XEnd; xx++)
                {
                    int Diff = ((Pixels[i].Red + Pixels[i].Green + Pixels[i].Blue) / 3) - BaseMean;

                    if (Diff < 0) Data |= 1ul << (xx * 4 + yy + 16);
                    int tbldiff1 = System.Math.Abs(Diff) - ETC1Modifiers[Modifier, 0];
                    int tbldiff2 = System.Math.Abs(Diff) - ETC1Modifiers[Modifier, 1];

                    if (System.Math.Abs(tbldiff2) < System.Math.Abs(tbldiff1)) Data |= 1ul << (xx * 4 + yy);
                    i++;
                }
            }
        }

        private static SKColor[] GetLeftColors(SKColor[] Pixels)
        {
            SKColor[] Left = new SKColor[4 * 2];
            for (int y = 0; y < 4; y++)
            {
                for (int x = 0; x < 2; x++)
                {
                    Left[y * 2 + x] = Pixels[y * 4 + x];
                }
            }
            return Left;
        }

        private static SKColor[] GetRightColors(SKColor[] Pixels)
        {
            SKColor[] Right = new SKColor[4 * 2];
            for (int y = 0; y < 4; y++)
            {
                for (int x = 2; x < 4; x++)
                {
                    Right[y * 2 + x - 2] = Pixels[y * 4 + x];
                }
            }
            return Right;
        }

        private static SKColor[] GetTopColors(SKColor[] Pixels)
        {
            SKColor[] Top = new SKColor[4 * 2];
            for (int y = 0; y < 2; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    Top[y * 4 + x] = Pixels[y * 4 + x];
                }
            }
            return Top;
        }

        private static SKColor[] GetBottomColors(SKColor[] Pixels)
        {
            SKColor[] Bottom = new SKColor[4 * 2];
            for (int y = 2; y < 4; y++)
            {
                for (int x = 0; x < 4; x++)
                {
                    Bottom[(y - 2) * 4 + x] = Pixels[y * 4 + x];
                }
            }
            return Bottom;
        }

        private static void SetFlipMode(ref ulong Data, bool Mode)
        {
            Data &= ~(1ul << 32);
            Data |= (Mode ? 1ul : 0ul) << 32;
        }

        private static void SetDiffMode(ref ulong Data, bool Mode)
        {
            Data &= ~(1ul << 33);
            Data |= (Mode ? 1ul : 0ul) << 33;
        }

        private static void SetTable1(ref ulong Data, int Table)
        {
            Data &= ~(7ul << 37);
            Data |= (ulong)(Table & 0x7) << 37;
        }

        private static void SetTable2(ref ulong Data, int Table)
        {
            Data &= ~(7ul << 34);
            Data |= (ulong)(Table & 0x7) << 34;
        }

        private static void SetBaseColors(ref ulong Data, SKColor Color1, SKColor Color2)
        {
            int R1 = Color1.Red;
            int G1 = Color1.Green;
            int B1 = Color1.Blue;
            int R2 = Color2.Red;
            int G2 = Color2.Green;
            int B2 = Color2.Blue;
            //First look if differencial is possible.
            int RDiff = (R2 - R1) / 8;
            int GDiff = (G2 - G1) / 8;
            int BDiff = (B2 - B1) / 8;
            if (RDiff > -4 && RDiff < 3 && GDiff > -4 && GDiff < 3 && BDiff > -4 && BDiff < 3)
            {
                SetDiffMode(ref Data, true);
                R1 /= 8;
                G1 /= 8;
                B1 /= 8;
                Data |= (ulong)R1 << 59;
                Data |= (ulong)G1 << 51;
                Data |= (ulong)B1 << 43;
                Data |= (ulong)(RDiff & 0x7) << 56;
                Data |= (ulong)(GDiff & 0x7) << 48;
                Data |= (ulong)(BDiff & 0x7) << 40;
            }
            else
            {
                Data |= (ulong)(R1 / 0x11) << 60;
                Data |= (ulong)(G1 / 0x11) << 52;
                Data |= (ulong)(B1 / 0x11) << 44;

                Data |= (ulong)(R2 / 0x11) << 56;
                Data |= (ulong)(G2 / 0x11) << 48;
                Data |= (ulong)(B2 / 0x11) << 40;
            }
        }

        public static SKColor[] DecodeETC1(ulong Data, ulong Alpha = ~0ul)
        {
            SKColor[] Result = new SKColor[4 * 4];
            bool diffbit = ((Data >> 33) & 1) == 1;
            bool flipbit = ((Data >> 32) & 1) == 1; //0: |||, 1: |-|
            int r1, r2, g1, g2, b1, b2;
            if (diffbit) //'differential' mode
            {
                int r = (int)((Data >> 59) & 0x1F);
                int g = (int)((Data >> 51) & 0x1F);
                int b = (int)((Data >> 43) & 0x1F);
                r1 = (r << 3) | ((r & 0x1C) >> 2);
                g1 = (g << 3) | ((g & 0x1C) >> 2);
                b1 = (b << 3) | ((b & 0x1C) >> 2);
                r += (int)((Data >> 56) & 0x7) << 29 >> 29;
                g += (int)((Data >> 48) & 0x7) << 29 >> 29;
                b += (int)((Data >> 40) & 0x7) << 29 >> 29;
                r2 = (r << 3) | ((r & 0x1C) >> 2);
                g2 = (g << 3) | ((g & 0x1C) >> 2);
                b2 = (b << 3) | ((b & 0x1C) >> 2);
            }
            else //'individual' mode
            {
                r1 = (int)((Data >> 60) & 0xF) * 0x11;
                g1 = (int)((Data >> 52) & 0xF) * 0x11;
                b1 = (int)((Data >> 44) & 0xF) * 0x11;
                r2 = (int)((Data >> 56) & 0xF) * 0x11;
                g2 = (int)((Data >> 48) & 0xF) * 0x11;
                b2 = (int)((Data >> 40) & 0xF) * 0x11;
            }
            int Table1 = (int)((Data >> 37) & 0x7);
            int Table2 = (int)((Data >> 34) & 0x7);
            for (int y3 = 0; y3 < 4; y3++)
            {
                for (int x3 = 0; x3 < 4; x3++)
                {
                    int val = (int)((Data >> (x3 * 4 + y3)) & 0x1);
                    bool neg = ((Data >> (x3 * 4 + y3 + 16)) & 0x1) == 1;
                    uint c;
                    if ((flipbit && y3 < 2) || (!flipbit && x3 < 2))
                    {
                        int add = ETC1Modifiers[Table1, val] * (neg ? -1 : 1);
                        c = GFXUtil.ToColorFormat((byte)(((Alpha >> ((x3 * 4 + y3) * 4)) & 0xF) * 0x11), (byte)ColorClamp(r1 + add), (byte)ColorClamp(g1 + add), (byte)ColorClamp(b1 + add), ColorFormat.ARGB8888);
                    }
                    else
                    {
                        int add = ETC1Modifiers[Table2, val] * (neg ? -1 : 1);
                        c = GFXUtil.ToColorFormat((byte)(((Alpha >> ((x3 * 4 + y3) * 4)) & 0xF) * 0x11), (byte)ColorClamp(r2 + add), (byte)ColorClamp(g2 + add), (byte)ColorClamp(b2 + add), ColorFormat.ARGB8888);
                    }
                    Result[y3 * 4 + x3] = new SKColor(c);
                }
            }
            return Result;
        }

        private static int ColorClamp(int Color)
        {
            if (Color > 255) Color = 255;
            if (Color < 0) Color = 0;
            return Color;
        }
    }
}
