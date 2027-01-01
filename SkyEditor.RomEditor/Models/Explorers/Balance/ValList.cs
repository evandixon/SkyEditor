using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Balance
{
    /// <summary>
    /// Represents headerless u16 lookup tables such as BALANCE/m2n_*.bin and BALANCE/n2m_*.bin.
    /// </summary>
    public class ValList
    {
        public List<ushort> Values { get; set; } = new List<ushort>();

        public static ValList FromBytes(byte[] rawData)
        {
            if (rawData == null)
            {
                throw new ArgumentNullException(nameof(rawData));
            }
            if (rawData.Length % 2 != 0)
            {
                throw new InvalidDataException($"ValList byte length ({rawData.Length}) must be even.");
            }

            int count = rawData.Length / 2;
            var result = new ValList
            {
                Values = new List<ushort>(count)
            };

            for (int i = 0; i < count; i++)
            {
                result.Values.Add(BinaryPrimitives.ReadUInt16LittleEndian(rawData.AsSpan(i * 2, 2)));
            }

            return result;
        }

        public static async Task<ValList> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData);
        }

        public byte[] ToByteArray()
        {
            var output = new byte[Values.Count * 2];
            var span = output.AsSpan();
            for (int i = 0; i < Values.Count; i++)
            {
                BinaryPrimitives.WriteUInt16LittleEndian(span.Slice(i * 2, 2), Values[i]);
            }
            return output;
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }

        public static (ValList M2N, ValList N2M) RegenerateSortLists(
            IReadOnlyList<string> pokemonNames,
            int numEntities = MonsterConstants.DefaultNumEntities,
            int maxPossible = MonsterConstants.MaxPossibleSortEntries)
        {
            int count = Math.Min(numEntities, pokemonNames.Count);
            var indexed = new List<(int Index, byte[] SortKey)>(count);
            for (int i = 0; i < count; i++)
            {
                string normalized = (pokemonNames[i] ?? string.Empty).ToLowerInvariant().Normalize(NormalizationForm.FormKD);
                var asciiBytes = new List<byte>(normalized.Length);
                foreach (char c in normalized)
                {
                    if (c <= 0x7F)
                    {
                        asciiBytes.Add((byte)c);
                    }
                }
                indexed.Add((i, asciiBytes.ToArray()));
            }

            // OrderBy is a stable sort in .NET, preserving ascending index order on ties.
            var sorted = indexed.OrderBy(x => x.SortKey, ByteArrayComparer.Instance).ToList();

            var n2m = new ValList
            {
                Values = sorted.Select(x => (ushort)x.Index).ToList()
            };

            var reverseLookup = new Dictionary<int, ushort>(sorted.Count);
            for (int pos = 0; pos < sorted.Count; pos++)
            {
                if (!reverseLookup.ContainsKey(sorted[pos].Index))
                {
                    reverseLookup[sorted[pos].Index] = (ushort)pos;
                }
            }

            int m2nCount = Math.Min(maxPossible, count);
            var m2n = new ValList
            {
                Values = new List<ushort>(m2nCount)
            };
            for (int i = 0; i < m2nCount; i++)
            {
                m2n.Values.Add(reverseLookup.TryGetValue(i, out ushort pos) ? pos : (ushort)0);
            }

            return (m2n, n2m);
        }
    }
}
