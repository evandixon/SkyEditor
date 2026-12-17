// Ported from PsyCommando's ppmdu (src/ppmdu/fmts/px_compression.hpp & px_compression.cpp)
// Original license: Creative Commons 0 (Public Domain)

using System;
using System.Collections.Generic;
using System.IO;

namespace SkyEditor.RomEditor.Domain.Explorers.Structures.Compression
{
    public enum PxCompLevel
    {
        /// <summary>
        /// No compression - all command bytes are 0xFF, and values are stored uncompressed.
        /// </summary>
        Level0,

        /// <summary>
        /// Low compression - handles 4-nybble identical patterns using control flag 0.
        /// </summary>
        Level1,

        /// <summary>
        /// Medium compression - handles 4-nybble patterns using all 9 control flags.
        /// </summary>
        Level2,

        /// <summary>
        /// Full compression - handles 4-nybble patterns and repeating sequences in the lookback buffer.
        /// </summary>
        Level3,
    }

    public struct PxInfoHeader
    {
        public const int NbFlags = 9;

        public ushort CompressedSize { get; set; }
        public byte[] ControlFlags { get; set; }
        public uint DecompressedSize { get; set; }
    }

    public static class PxCompression
    {
        public const int MinimumCompressedSize = 9;
        public const int LookbackBufferSize = 4096;
        public const int MaxMatchSeqLen = 18;
        public const int MinMatchSeqLen = 3;
        public const int NbPossibleSeqLen = 7;

        private enum PxOperation : sbyte
        {
            CopyAsIs = -1,
            CopyNybble4Times = 0,
            CopyNybble4TimesExIncrAllDecrNybble0 = 1,
            CopyNybble4TimesExDecrNybble1 = 2,
            CopyNybble4TimesExDecrNybble2 = 3,
            CopyNybble4TimesExDecrNybble3 = 4,
            CopyNybble4TimesExDecrAllIncrNybble0 = 5,
            CopyNybble4TimesExIncrNybble1 = 6,
            CopyNybble4TimesExIncrNybble2 = 7,
            CopyNybble4TimesExIncrNybble3 = 8,
            CopySequence = 9,
        }

        private struct CompOp
        {
            public PxOperation Type;
            public byte HighNybble;
            public byte LowNybble;
            public byte NextByteValue;
        }

        public static byte[] DecompressPx(PxInfoHeader info, ReadOnlySpan<byte> compressedData)
        {
            if (info.ControlFlags == null || info.ControlFlags.Length != PxInfoHeader.NbFlags)
            {
                throw new ArgumentException($"ControlFlags must contain {PxInfoHeader.NbFlags} elements.", nameof(info));
            }

            var output = new byte[info.DecompressedSize];
            int inPos = 0;
            int outPos = 0;

            while (inPos < compressedData.Length && outPos < output.Length)
            {
                byte cmdByte = compressedData[inPos++];

                for (int mask = 0x80; mask > 0 && outPos < output.Length && inPos < compressedData.Length; mask >>= 1)
                {
                    if ((mask & cmdByte) != 0)
                    {
                        output[outPos++] = compressedData[inPos++];
                    }
                    else
                    {
                        byte nextByte = compressedData[inPos++];
                        byte nbHigh = (byte)((nextByte >> 4) & 0xF);
                        byte nbLow = (byte)(nextByte & 0xF);

                        int indexControlFlag = Array.IndexOf(info.ControlFlags, nbHigh);
                        if (indexControlFlag >= 0)
                        {
                            var (b0, b1) = Compute4NybblesPattern(indexControlFlag, nbLow);
                            if (outPos < output.Length)
                            {
                                output[outPos++] = b0;
                            }
                            if (outPos < output.Length)
                            {
                                output[outPos++] = b1;
                            }
                        }
                        else
                        {
                            if (inPos >= compressedData.Length)
                            {
                                throw new InvalidDataException("Unexpected end of PX compressed data while reading sequence offset.");
                            }

                            int offset = -0x1000 + ((nbLow << 8) | compressedData[inPos++]);
                            if (offset < -LookbackBufferSize || outPos + offset < 0)
                            {
                                throw new InvalidDataException($"Sequence to copy out of bounds. Offset: {offset}, outPos: {outPos}.");
                            }

                            int seqLen = nbHigh + MinMatchSeqLen;
                            int srcPos = outPos + offset;
                            for (int i = 0; i < seqLen && outPos < output.Length; i++)
                            {
                                output[outPos++] = output[srcPos + i];
                            }
                        }
                    }
                }
            }

            return output;
        }

        private static (byte, byte) Compute4NybblesPattern(int indexControlFlag, byte ctrlLowNybble)
        {
            if (indexControlFlag == 0)
            {
                byte val = (byte)((ctrlLowNybble << 4) | ctrlLowNybble);
                return (val, val);
            }

            byte nybbleVal = ctrlLowNybble;
            if (indexControlFlag == 1)
            {
                nybbleVal++;
            }
            else if (indexControlFlag == 5)
            {
                nybbleVal--;
            }

            Span<byte> nybbles = stackalloc byte[4];
            nybbles.Fill(nybbleVal);

            if (indexControlFlag >= 1 && indexControlFlag <= 4)
            {
                nybbles[indexControlFlag - 1]--;
            }
            else
            {
                nybbles[indexControlFlag - 5]++;
            }

            byte b0 = (byte)((nybbles[0] << 4) | nybbles[1]);
            byte b1 = (byte)((nybbles[2] << 4) | nybbles[3]);
            return (b0, b1);
        }

        public static byte[] CompressPx(
            ReadOnlySpan<byte> input,
            out PxInfoHeader info,
            PxCompLevel compressionLevel = PxCompLevel.Level3,
            bool zealousSearch = true)
        {
            var compressor = new PxCompressor();
            return compressor.Compress(input, out info, compressionLevel, zealousSearch);
        }

        private sealed class PxCompressor
        {
            private readonly List<byte> _highNybbleLengthsPossible = new(NbPossibleSeqLen);
            private readonly Queue<CompOp> _pendingOperations = new();
            private byte[] _controlFlags = new byte[PxInfoHeader.NbFlags];

            public byte[] Compress(
                ReadOnlySpan<byte> input,
                out PxInfoHeader info,
                PxCompLevel compressionLevel,
                bool zealousSearch)
            {
                _highNybbleLengthsPossible.Clear();
                _pendingOperations.Clear();
                _controlFlags = new byte[PxInfoHeader.NbFlags];

                // Reserve 0 and 0xF by default to cover the shortest and longest sequence lengths.
                _highNybbleLengthsPossible.Add(0);
                _highNybbleLengthsPossible.Add(0xF);

                int inPos = 0;
                while (inPos < input.Length)
                {
                    for (int i = 0; i < 8 && inPos < input.Length; i++)
                    {
                        var op = DetermineBestOperation(input, ref inPos, compressionLevel, zealousSearch);
                        _pendingOperations.Enqueue(op);
                    }
                }

                BuildCtrlFlagsList();

                var output = new List<byte>(input.Length + (input.Length / 8) + 1);
                OutputAllOperations(output);

                if (output.Count > ushort.MaxValue)
                {
                    throw new OverflowException($"PX Compression Error: Compressed size ({output.Count}) exceeds UInt16.MaxValue ({ushort.MaxValue}).");
                }

                info = new PxInfoHeader
                {
                    CompressedSize = (ushort)output.Count,
                    ControlFlags = _controlFlags,
                    DecompressedSize = (uint)input.Length
                };

                return output.ToArray();
            }

            private CompOp DetermineBestOperation(
                ReadOnlySpan<byte> input,
                ref int inPos,
                PxCompLevel compressionLevel,
                bool zealousSearch)
            {
                var op = new CompOp();
                int advance;

                if (zealousSearch && compressionLevel >= PxCompLevel.Level3 && TryMatchSequence(input, inPos, out op))
                {
                    advance = op.HighNybble + MinMatchSeqLen;
                }
                else if (compressionLevel >= PxCompLevel.Level1 && TryCompress2In1Byte(input, inPos, out op))
                {
                    advance = 2;
                }
                else if (compressionLevel >= PxCompLevel.Level2 && TryCompress2In1ByteWithManipulation(input, inPos, out op))
                {
                    advance = 2;
                }
                else if (!zealousSearch && compressionLevel >= PxCompLevel.Level3 && TryMatchSequence(input, inPos, out op))
                {
                    advance = op.HighNybble + MinMatchSeqLen;
                }
                else
                {
                    byte b = input[inPos];
                    op = new CompOp
                    {
                        Type = PxOperation.CopyAsIs,
                        HighNybble = (byte)((b >> 4) & 0x0F),
                        LowNybble = (byte)(b & 0x0F)
                    };
                    advance = 1;
                }

                inPos += advance;
                return op;
            }

            private static bool TryCompress2In1Byte(ReadOnlySpan<byte> input, int inPos, out CompOp result)
            {
                result = default;
                if (inPos + 1 >= input.Length)
                {
                    return false;
                }

                int bothBytes = (input[inPos] << 8) | input[inPos + 1];
                byte lowNybble = (byte)(bothBytes & 0x0F);

                for (int i = 3; i >= 0; i--)
                {
                    if (((bothBytes >> (4 * i)) & 0x0F) != lowNybble)
                    {
                        return false;
                    }
                }

                result = new CompOp
                {
                    Type = PxOperation.CopyNybble4Times,
                    LowNybble = lowNybble
                };
                return true;
            }

            private static bool TryCompress2In1ByteWithManipulation(ReadOnlySpan<byte> input, int inPos, out CompOp result)
            {
                result = default;
                if (inPos + 1 >= input.Length)
                {
                    return false;
                }

                Span<byte> nybbles =
                [
                    (byte)((input[inPos] >> 4) & 0x0F),
                    (byte)(input[inPos] & 0x0F),
                    (byte)((input[inPos + 1] >> 4) & 0x0F),
                    (byte)(input[inPos + 1] & 0x0F)
                ];

                int threeMatchesCount = 0;
                byte minVal = 0xFF;
                byte maxVal = 0;
                int indexSmallest = 0;
                int indexLargest = 0;
                int smallestMatchCount = 0;

                for (int i = 0; i < 4; i++)
                {
                    int matches = 0;
                    for (int j = 0; j < 4; j++)
                    {
                        if (nybbles[j] == nybbles[i])
                        {
                            matches++;
                        }
                    }

                    if (matches == 3)
                    {
                        threeMatchesCount++;
                    }

                    if (nybbles[i] < minVal)
                    {
                        minVal = nybbles[i];
                        indexSmallest = i;
                        smallestMatchCount = matches;
                    }

                    if (nybbles[i] > maxVal)
                    {
                        maxVal = nybbles[i];
                        indexLargest = i;
                    }
                }

                if (threeMatchesCount == 3 && (maxVal - minVal) == 1)
                {
                    if (smallestMatchCount == 1)
                    {
                        result.Type = (PxOperation)(indexSmallest + (int)PxOperation.CopyNybble4TimesExIncrAllDecrNybble0);
                        result.LowNybble = indexSmallest == 0
                            ? nybbles[indexSmallest]
                            : (byte)(nybbles[indexSmallest] + 1);
                    }
                    else
                    {
                        result.Type = (PxOperation)(indexLargest + (int)PxOperation.CopyNybble4TimesExDecrAllIncrNybble0);
                        result.LowNybble = indexLargest == 0
                            ? nybbles[indexLargest]
                            : (byte)(nybbles[indexLargest] - 1);
                    }

                    return true;
                }

                return false;
            }

            private bool TryMatchSequence(ReadOnlySpan<byte> input, int inPos, out CompOp result)
            {
                result = default;

                int curSeqLen = Math.Min(MaxMatchSeqLen, input.Length - inPos);
                if (curSeqLen < MinMatchSeqLen)
                {
                    return false;
                }

                int lbBeg = inPos > LookbackBufferSize ? inPos - LookbackBufferSize : 0;
                var (matchPos, matchLen) = FindLongestMatchingSequence(input, lbBeg, inPos, inPos, curSeqLen);

                if (matchLen >= MinMatchSeqLen)
                {
                    byte validHighNybble = (byte)(matchLen - MinMatchSeqLen);

                    if (!CheckSequenceHighNybbleValidOrAdd(validHighNybble))
                    {
                        for (int i = 0; i < _highNybbleLengthsPossible.Count && (_highNybbleLengthsPossible[i] + MinMatchSeqLen) < matchLen; i++)
                        {
                            validHighNybble = _highNybbleLengthsPossible[i];
                        }
                    }

                    short signedOffset = (short)(matchPos - inPos);
                    result = new CompOp
                    {
                        Type = PxOperation.CopySequence,
                        HighNybble = validHighNybble,
                        LowNybble = (byte)((signedOffset >> 8) & 0x0F),
                        NextByteValue = (byte)(signedOffset & 0xFF)
                    };
                    return true;
                }

                return false;
            }

            private static (int Pos, int Length) FindLongestMatchingSequence(
                ReadOnlySpan<byte> input,
                int searchBeg,
                int searchEnd,
                int toFindBeg,
                int toFindLen)
            {
                int bestPos = searchEnd;
                int bestLen = 0;

                ReadOnlySpan<byte> shortTarget = input.Slice(toFindBeg, MinMatchSeqLen);
                int curPos = searchBeg;

                while (curPos < searchEnd)
                {
                    int remainingSearch = searchEnd - curPos;
                    if (remainingSearch < MinMatchSeqLen)
                    {
                        break;
                    }

                    int foundRel = input.Slice(curPos, remainingSearch).IndexOf(shortTarget);
                    if (foundRel < 0)
                    {
                        break;
                    }

                    curPos += foundRel;

                    int maxPossible = Math.Min(MaxMatchSeqLen, Math.Min(searchEnd - curPos, toFindLen));
                    int matches = 0;
                    while (matches < maxPossible && input[curPos + matches] == input[toFindBeg + matches])
                    {
                        matches++;
                    }

                    if (bestLen < matches)
                    {
                        bestLen = matches;
                        bestPos = curPos;
                    }

                    if (matches == MaxMatchSeqLen)
                    {
                        return (bestPos, bestLen);
                    }

                    curPos++;
                }

                return (bestPos, bestLen);
            }

            private bool CheckSequenceHighNybbleValidOrAdd(byte highNybble)
            {
                if (_highNybbleLengthsPossible.Contains(highNybble))
                {
                    return true;
                }

                if (_highNybbleLengthsPossible.Count < NbPossibleSeqLen)
                {
                    _highNybbleLengthsPossible.Add(highNybble);
                    _highNybbleLengthsPossible.Sort();
                    return true;
                }

                return false;
            }

            private void BuildCtrlFlagsList()
            {
                for (byte nybbleVal = 0; nybbleVal < 0xF && _highNybbleLengthsPossible.Count < NbPossibleSeqLen; nybbleVal++)
                {
                    if (!_highNybbleLengthsPossible.Contains(nybbleVal))
                    {
                        _highNybbleLengthsPossible.Add(nybbleVal);
                    }
                }

                int flagInsertIdx = 0;
                for (byte flagVal = 0; flagVal < 0xF && flagInsertIdx < _controlFlags.Length; flagVal++)
                {
                    if (!_highNybbleLengthsPossible.Contains(flagVal))
                    {
                        _controlFlags[flagInsertIdx++] = flagVal;
                    }
                }
            }

            private void OutputAllOperations(List<byte> output)
            {
                while (_pendingOperations.Count > 0)
                {
                    byte commandByte = 0;
                    int count = Math.Min(8, _pendingOperations.Count);
                    var batch = new CompOp[count];

                    for (int i = 0; i < count; i++)
                    {
                        var op = _pendingOperations.Dequeue();
                        batch[i] = op;
                        if (op.Type == PxOperation.CopyAsIs)
                        {
                            commandByte |= (byte)(1 << (7 - i));
                        }
                    }

                    output.Add(commandByte);

                    for (int i = 0; i < count; i++)
                    {
                        OutputOperation(output, batch[i]);
                    }
                }
            }

            private void OutputOperation(List<byte> output, CompOp op)
            {
                if (op.Type == PxOperation.CopyAsIs || op.Type == PxOperation.CopySequence)
                {
                    output.Add((byte)(((op.HighNybble << 4) & 0xF0) | op.LowNybble));
                    if (op.Type == PxOperation.CopySequence)
                    {
                        output.Add(op.NextByteValue);
                    }
                }
                else
                {
                    output.Add((byte)((_controlFlags[(int)op.Type] << 4) | op.LowNybble));
                }
            }
        }
    }
}
