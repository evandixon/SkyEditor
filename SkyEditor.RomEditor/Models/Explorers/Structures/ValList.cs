using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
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
    }
}
