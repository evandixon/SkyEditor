using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Infrastructure;
using SkyEditor.RomEditor.Models.Explorers.Structures.Compression;
using System.Buffers.Binary;

namespace SkyEditor.RomEditor.Models.Explorers.Structures
{
    /// <summary>
    /// Represents FONT/kaomado.kao (Pokémon portrait archive).
    /// </summary>
    public class Kao
    {
        public const int SubEntriesPerPokemon = 40;
        public const int NullHeaderSize = SubEntriesPerPokemon * 4; // 160 bytes

        private delegate bool CompressionPredicate(ReadOnlySpan<byte> data);
        private delegate byte[] DecompressionHandler(ReadOnlySpan<byte> data);

        private sealed record CompressionFormat(
            string Name,
            Func<Kao?, bool> IsAllowed,
            Func<byte[], byte[]> Compress,
            CompressionPredicate CanDecompress,
            DecompressionHandler Decompress);

        private static readonly IReadOnlyList<CompressionFormat> CompressionFormats =
        [
            new("AT4PX", _ => true, d => At4px.Compress(d), d => At4px.IsOfType(d), d => At4px.Decompress(d)),
            new("PKDPX", _ => true, d => Pkdpx.Compress(d), d => Pkdpx.IsOfType(d), d => Pkdpx.Decompress(d))
        ];

        /// <summary>
        /// Portraits indexed by [pokemonIndex][subSlotIndex (0..39)]. Null elements represent empty slots.
        /// </summary>
        public List<KaoImage?[]> Entries { get; set; } = new List<KaoImage?[]>();

        public static KaoImage DecompressImage(ReadOnlySpan<byte> data)
        {
            if (data.Length < KaoImage.PaletteSize)
            {
                throw new InvalidDataException("KaoImage data is shorter than 48-byte palette.");
            }

            var image = new KaoImage();
            data.Slice(0, KaoImage.PaletteSize).CopyTo(image.Palette);

            var compressed = data.Slice(KaoImage.PaletteSize);
            foreach (var format in CompressionFormats)
            {
                if (format.CanDecompress(compressed))
                {
                    image.PixelData = format.Decompress(compressed);
                    return image;
                }
            }

            throw new InvalidDataException("Unknown compression format in KaoImage.");
        }

        public byte[] CompressImage(KaoImage image) => CompressImage(image, this);

        public static byte[] CompressImage(KaoImage image, Kao? container = null)
        {
            byte[]? smallest = null;
            foreach (var format in CompressionFormats)
            {
                if (!format.IsAllowed(container))
                {
                    continue;
                }

                byte[] candidate = format.Compress(image.PixelData);
                if (smallest == null || candidate.Length < smallest.Length)
                {
                    smallest = candidate;
                }
            }

            if (smallest == null)
            {
                throw new InvalidOperationException("No compression formats are enabled for KaoImage.");
            }

            var output = new byte[KaoImage.PaletteSize + smallest.Length];
            image.Palette.AsSpan(0, KaoImage.PaletteSize).CopyTo(output.AsSpan(0, KaoImage.PaletteSize));
            smallest.CopyTo(output.AsSpan(KaoImage.PaletteSize));
            return output;
        }

        public static Kao FromBytes(byte[] rawData)
        {
            if (rawData == null)
            {
                throw new ArgumentNullException(nameof(rawData));
            }
            if (rawData.Length < NullHeaderSize + SubEntriesPerPokemon * 4)
            {
                throw new InvalidDataException("kaomado.kao is too short.");
            }

            // Determine first_pointer from TOC starting at 0xA0
            int firstPointer = 0;
            for (int pos = NullHeaderSize; pos + 4 <= rawData.Length; pos += 4)
            {
                int val = BinaryPrimitives.ReadInt32LittleEndian(rawData.AsSpan(pos, 4));
                if (val > 0)
                {
                    firstPointer = val;
                    break;
                }
                if (pos == NullHeaderSize && val < 0)
                {
                    firstPointer = -val;
                    break;
                }
            }

            if (firstPointer < NullHeaderSize || firstPointer > rawData.Length)
            {
                throw new InvalidDataException($"Invalid kaomado.kao first_pointer: 0x{firstPointer:X}.");
            }

            int tocBytes = firstPointer - NullHeaderSize;
            int numEntries = tocBytes / (SubEntriesPerPokemon * 4);

            // Collect all positive pointers to determine slice bounds
            var allPositivePtrs = new List<int>();
            var rawPointers = new int[numEntries, SubEntriesPerPokemon];
            for (int e = 0; e < numEntries; e++)
            {
                for (int s = 0; s < SubEntriesPerPokemon; s++)
                {
                    int tocPos = NullHeaderSize + (e * SubEntriesPerPokemon + s) * 4;
                    int ptr = BinaryPrimitives.ReadInt32LittleEndian(rawData.AsSpan(tocPos, 4));
                    rawPointers[e, s] = ptr;
                    if (ptr > 0)
                    {
                        allPositivePtrs.Add(ptr);
                    }
                }
            }

            allPositivePtrs.Sort();
            var nextPtrMap = new Dictionary<int, int>();
            for (int i = 0; i < allPositivePtrs.Count; i++)
            {
                int cur = allPositivePtrs[i];
                if (!nextPtrMap.ContainsKey(cur))
                {
                    int next = rawData.Length;
                    for (int j = i + 1; j < allPositivePtrs.Count; j++)
                    {
                        if (allPositivePtrs[j] > cur)
                        {
                            next = allPositivePtrs[j];
                            break;
                        }
                    }
                    nextPtrMap[cur] = next;
                }
            }

            var result = new Kao();
            for (int e = 0; e < numEntries; e++)
            {
                var slots = new KaoImage?[SubEntriesPerPokemon];
                for (int s = 0; s < SubEntriesPerPokemon; s++)
                {
                    int ptr = rawPointers[e, s];
                    if (ptr > 0)
                    {
                        int end = nextPtrMap[ptr];
                        slots[s] = DecompressImage(rawData.AsSpan(ptr, end - ptr));
                    }
                }
                result.Entries.Add(slots);
            }

            return result;
        }

        public static async Task<Kao> OpenFile(string filename, IFileSystem provider)
        {
            var rawData = await provider.ReadAllBytesAsync(filename).ConfigureAwait(false);
            return FromBytes(rawData);
        }

        public byte[] ToByteArray()
        {
            int firstPointer = NullHeaderSize + Entries.Count * SubEntriesPerPokemon * 4;
            var toc = new int[Entries.Count * SubEntriesPerPokemon];
            var imageBlobs = new List<byte[]>();

            int currentOffset = firstPointer;
            int lastEndNeg = -firstPointer;

            for (int e = 0; e < Entries.Count; e++)
            {
                var slots = Entries[e];
                for (int s = 0; s < SubEntriesPerPokemon; s++)
                {
                    int tocIdx = e * SubEntriesPerPokemon + s;
                    var img = slots != null && s < slots.Length ? slots[s] : null;
                    if (img == null)
                    {
                        toc[tocIdx] = lastEndNeg;
                    }
                    else
                    {
                        byte[] blob = CompressImage(img);
                        toc[tocIdx] = currentOffset;
                        imageBlobs.Add(blob);
                        currentOffset += blob.Length;
                        lastEndNeg = -currentOffset;
                    }
                }
            }

            int paddedTotal = (currentOffset + 15) & ~15;
            var output = new byte[paddedTotal];
            var span = output.AsSpan();

            // 0x00000..0x0009F is already zero-filled
            for (int i = 0; i < toc.Length; i++)
            {
                BinaryPrimitives.WriteInt32LittleEndian(span.Slice(NullHeaderSize + i * 4, 4), toc[i]);
            }

            int writePos = firstPointer;
            foreach (var blob in imageBlobs)
            {
                blob.CopyTo(span.Slice(writePos, blob.Length));
                writePos += blob.Length;
            }

            return output;
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(destination, ToByteArray()).ConfigureAwait(false);
        }
    }
}
