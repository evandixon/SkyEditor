using SkiaSharp;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.Models.Explorers.Compression;
using SkyEditor.RomEditor.Models.Explorers.Graphics;
using System.Buffers.Binary;

namespace SkyEditor.RomEditor.Models.Explorers
{
    public class Bgp
    {
        private const int HeaderSize = 0x20;
        private const int PaletteOffset = 0x20;
        private const int PaletteLength = 0x400;
        private const int PaletteColorCount = 256;
        private const int SubPaletteCount = 16;
        private const int ColorsPerSubPalette = 16;
        private const int MapOffset = 0x420;
        private const int MapLength = 0x600;
        private const int MapRegionLength = 0x800;
        private const int TileDataOffset = 0xC20;
        private const int TileDataLength = 0x8000;
        private const int ImageDataOffset = 0xC40;
        private const int TilesX = 32;
        private const int TilesY = 24;
        private const int MaxChunks = 0x1400;

        public Bgp(byte[] rawData)
        {
            _rawData = rawData ?? throw new ArgumentNullException(nameof(rawData));
        }

        private byte[] _rawData;

        public int Width => TilesX * TileCodec.TileSize;
        public int Height => TilesY * TileCodec.TileSize;

        public static async Task<bool> IsOfType(IBinaryDataAccessor file)
        {
            if (file == null || !await PxContainer.IsCompressedAsync(file).ConfigureAwait(false))
            {
                return false;
            }

            try
            {
                var decompressed = await PxContainer.DecompressAsync(file).ConfigureAwait(false);
                return IsDecompressedBgp(decompressed);
            }
            catch
            {
                return false;
            }
        }

        private static bool IsDecompressedBgp(ReadOnlySpan<byte> data)
        {
            return data.Length >= ImageDataOffset
                && BinaryPrimitives.ReadInt32LittleEndian(data.Slice(0x00, 4)) == PaletteOffset
                && BinaryPrimitives.ReadInt32LittleEndian(data.Slice(0x04, 4)) == PaletteLength
                && BinaryPrimitives.ReadInt32LittleEndian(data.Slice(0x10, 4)) == MapOffset;
        }

        public static async Task<Bgp> OpenFile(string filename, IFileSystem provider)
        {
            using var file = new BinaryFile(filename, provider);
            return await OpenFile(file).ConfigureAwait(false);
        }

        public static async Task<Bgp> OpenFile(IBinaryDataAccessor file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            var data = await file.ReadArrayAsync(0, (int)file.Length).ConfigureAwait(false);
            var rawData = PxContainer.DecompressIfCompressed(data);
            return new Bgp(rawData);
        }

        public byte[] ToBytes(PxCompLevel compressionLevel = PxCompLevel.Level3, bool zealousSearch = true)
        {
            return At4px.Compress(_rawData, compressionLevel, zealousSearch);
        }

        public async Task Save(string destination, IFileSystem provider, PxCompLevel compressionLevel = PxCompLevel.Level3, bool zealousSearch = true)
        {
            var compressed = ToBytes(compressionLevel, zealousSearch);
            await Task.Run(() => provider.WriteAllBytes(destination, compressed)).ConfigureAwait(false);
        }

        public SKBitmap ToSKBitmap()
        {
            var bitmap = SkiaBitmapExtensions.CreateBgraBitmap(Width, Height);
            bitmap.Erase(SKColors.Transparent);

            if (_rawData.Length < MapOffset + MapLength || _rawData.Length <= ImageDataOffset)
            {
                return bitmap;
            }

            ReadOnlySpan<byte> paletteBytes = _rawData.AsSpan(PaletteOffset, PaletteLength);
            ReadOnlySpan<byte> mapBytes = _rawData.AsSpan(MapOffset, MapLength);
            ReadOnlySpan<byte> imageBytes = _rawData.AsSpan(ImageDataOffset);

            Span<SKColor> palette = stackalloc SKColor[PaletteColorCount];
            for (int i = 0; i < PaletteColorCount; i++)
            {
                palette[i] = PaletteEncoding.ReadRgbx32(paletteBytes, i, transparentIndex0: false);
            }

            int chunkCount = Math.Min((imageBytes.Length + TileCodec.BytesPerTile4bpp - 1) / TileCodec.BytesPerTile4bpp, MaxChunks + 1);
            Span<byte> destPixels = bitmap.GetPixelSpan();
            int rowBytes = bitmap.RowBytes;

            int dataIndex = 0;
            for (int ty = 0; ty < TilesY; ty++)
            {
                for (int tx = 0; tx < TilesX; tx++)
                {
                    byte lo = mapBytes[dataIndex * 2];
                    byte hi = mapBytes[dataIndex * 2 + 1];
                    int tileIndex = lo | ((hi & 0x03) << 8);

                    if (tileIndex > 0 && tileIndex - 1 < chunkCount)
                    {
                        int chunkOffset = (tileIndex - 1) * TileCodec.BytesPerTile4bpp;
                        int chunkLen = Math.Min(TileCodec.BytesPerTile4bpp, imageBytes.Length - chunkOffset);
                        if (chunkLen < TileCodec.BytesPerTile4bpp)
                        {
                            throw new InvalidDataException("The tile size is too small.");
                        }

                        int paletteIndex = (hi >> 4) & 0x0F;
                        bool flipX = (hi & 0x04) != 0;
                        bool flipY = (hi & 0x08) != 0;

                        TileCodec.BlitTiledToBgra(
                            imageBytes.Slice(chunkOffset, TileCodec.BytesPerTile4bpp),
                            tilesX: 1,
                            tilesY: 1,
                            is8bpp: false,
                            palette.Slice(paletteIndex * ColorsPerSubPalette, ColorsPerSubPalette),
                            destPixels,
                            rowBytes,
                            Width,
                            Height,
                            destX: tx * TileCodec.TileSize,
                            destY: ty * TileCodec.TileSize,
                            flipX: flipX,
                            flipY: flipY,
                            transparentIndex0: false);
                    }

                    dataIndex++;
                }
            }

            return bitmap;
        }

        public SKBitmap GetImage() => ToSKBitmap();

        public byte[] ToPngBytes(int scale = 1)
        {
            using var bitmap = ToSKBitmap();
            return bitmap.ToPngBytes(scale);
        }

        public void LoadFromPng(byte[] pngBytes)
        {
            if (pngBytes == null)
            {
                throw new ArgumentNullException(nameof(pngBytes));
            }

            using var decoded = SKBitmap.Decode(pngBytes)
                ?? throw new InvalidDataException("Could not decode the selected PNG file.");

            if (decoded.Width != Width || decoded.Height != Height)
            {
                throw new InvalidDataException($"BGP images must be {Width}x{Height} pixels (got {decoded.Width}x{decoded.Height}).");
            }

            var converted = FromSKBitmap(decoded);
            _rawData = converted._rawData;
        }

        /// <summary>
        /// Creates a new <see cref="Bgp"/> from a 256x192 <see cref="SKBitmap"/>.
        /// Each 8x8 tile must use 1 of 16 palettes, each with 16 colors.
        /// Throws <see cref="InvalidDataException"/> if there is not enough room in the palette for all colors.
        /// </summary>
        public static Bgp FromSKBitmap(SKBitmap image)
        {
            if (image == null)
            {
                throw new ArgumentNullException(nameof(image));
            }

            const int totalTiles = TilesX * TilesY;
            int width = image.Width;
            SKColor[] pixels = image.Pixels;

            // 1. Collect unique colors per 8x8 tile in a single pass
            var tileColors = new List<SKColor>[totalTiles];
            var tileOrder = new int[totalTiles];
            for (int ty = 0; ty < TilesY; ty++)
            {
                for (int tx = 0; tx < TilesX; tx++)
                {
                    int tileIdx = ty * TilesX + tx;
                    tileOrder[tileIdx] = tileIdx;
                    var unique = new List<SKColor>(ColorsPerSubPalette);
                    var seen = new HashSet<SKColor>();

                    for (int py = 0; py < TileCodec.TileSize; py++)
                    {
                        int rowStart = (ty * TileCodec.TileSize + py) * width + tx * TileCodec.TileSize;
                        for (int px = 0; px < TileCodec.TileSize; px++)
                        {
                            SKColor c = pixels[rowStart + px];
                            if (seen.Add(c))
                            {
                                unique.Add(c);
                            }
                        }
                    }

                    tileColors[tileIdx] = unique;
                }
            }

            // 2. Pack tile palettes largest-first into 16 sub-palettes of 16 colors
            Array.Sort(tileOrder, (a, b) => tileColors[b].Count.CompareTo(tileColors[a].Count));
            var palettePacker = new SubPalettePacker();
            var tilePaletteIndices = new byte[totalTiles];
            foreach (int tileIdx in tileOrder)
            {
                tilePaletteIndices[tileIdx] = palettePacker.AssignSubPalette(tileColors[tileIdx]);
            }

            // 3. Allocate output buffer and write header + palette + map + tile chunks
            var output = new byte[HeaderSize + PaletteLength + MapRegionLength + TileDataLength];
            var span = output.AsSpan();

            // Header (32 bytes)
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(0x00, 4), PaletteOffset);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(0x04, 4), PaletteLength);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(0x08, 4), TileDataOffset);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(0x0C, 4), TileDataLength);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(0x10, 4), MapOffset);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(0x14, 4), MapRegionLength);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(0x18, 4), 1);
            BinaryPrimitives.WriteInt32LittleEndian(span.Slice(0x1C, 4), 0);

            palettePacker.WriteTo(span.Slice(PaletteOffset, PaletteLength));

            Span<byte> mapSpan = span.Slice(MapOffset, MapLength);
            Span<byte> chunkSpan = span.Slice(ImageDataOffset);
            Span<byte> tileIndices = stackalloc byte[TileCodec.PixelsPerTile];

            for (int ty = 0; ty < TilesY; ty++)
            {
                for (int tx = 0; tx < TilesX; tx++)
                {
                    int chunkIndex = ty * TilesX + tx;
                    byte paletteOffset = tilePaletteIndices[chunkIndex];

                    ushort tileRef = (ushort)(chunkIndex + 1);
                    mapSpan[chunkIndex * 2 + 0] = (byte)(tileRef & 0xFF);
                    mapSpan[chunkIndex * 2 + 1] = (byte)(((tileRef >> 8) & 0x03) | ((paletteOffset & 0x0F) << 4));

                    int idx = 0;
                    for (int py = 0; py < TileCodec.TileSize; py++)
                    {
                        int rowStart = (ty * TileCodec.TileSize + py) * width + tx * TileCodec.TileSize;
                        for (int px = 0; px < TileCodec.TileSize; px++)
                        {
                            tileIndices[idx++] = palettePacker.GetColorIndex(paletteOffset, pixels[rowStart + px]);
                        }
                    }

                    TileCodec.EncodeTiled4bpp(
                        tileIndices,
                        TileCodec.TileSize,
                        TileCodec.TileSize,
                        tilesX: 1,
                        tilesY: 1,
                        chunkSpan.Slice(chunkIndex * TileCodec.BytesPerTile4bpp, TileCodec.BytesPerTile4bpp));
                }
            }

            return new Bgp(output);
        }

        public static Bgp ConvertFromBitmap(SKBitmap image) => FromSKBitmap(image);

        private sealed class SubPalettePacker
        {
            private readonly List<SKColor>[] _subPalettes;
            private readonly Dictionary<SKColor, byte>[] _colorMaps;

            public SubPalettePacker()
            {
                _subPalettes = new List<SKColor>[SubPaletteCount];
                _colorMaps = new Dictionary<SKColor, byte>[SubPaletteCount];
                for (int i = 0; i < SubPaletteCount; i++)
                {
                    _subPalettes[i] = new List<SKColor>(ColorsPerSubPalette);
                    _colorMaps[i] = new Dictionary<SKColor, byte>(ColorsPerSubPalette);
                }
            }

            public byte AssignSubPalette(List<SKColor> localColors)
            {
                for (int i = 0; i < SubPaletteCount; i++)
                {
                    var map = _colorMaps[i];
                    var list = _subPalettes[i];

                    int missingCount = 0;
                    foreach (var color in localColors)
                    {
                        if (!map.ContainsKey(color))
                        {
                            missingCount++;
                        }
                    }

                    if (missingCount == 0)
                    {
                        return (byte)i;
                    }

                    if (list.Count + missingCount <= ColorsPerSubPalette)
                    {
                        foreach (var color in localColors)
                        {
                            if (!map.ContainsKey(color))
                            {
                                map[color] = (byte)list.Count;
                                list.Add(color);
                            }
                        }
                        return (byte)i;
                    }
                }

                throw new InvalidDataException("There was not enough space in the palette for all the colors.");
            }

            public byte GetColorIndex(byte subPaletteIndex, SKColor color)
            {
                return _colorMaps[subPaletteIndex].TryGetValue(color, out byte idx) ? idx : (byte)0;
            }

            public void WriteTo(Span<byte> destination)
            {
                for (int p = 0; p < SubPaletteCount; p++)
                {
                    var list = _subPalettes[p];
                    for (int c = 0; c < ColorsPerSubPalette; c++)
                    {
                        SKColor color = c < list.Count ? list[c] : SKColors.Black;
                        PaletteEncoding.WriteRgbx32(destination, p * ColorsPerSubPalette + c, color, x: 0x80);
                    }
                }
            }
        }
    }
}
