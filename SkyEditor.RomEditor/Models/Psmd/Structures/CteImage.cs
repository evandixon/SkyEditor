using SkiaSharp;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Models.Psmd.Structures
{
    public class CteImage : IDisposable
    {
        public SKBitmap? ContainedImage { get; set; }

        private int ImageFormat { get; set; }

        /// <summary>
        /// Gets the length in bits of each pixel.
        /// </summary>
        private int PixelLength { get; set; }

        public int Width { get; private set; }

        public int Height { get; private set; }

        public static async Task<CteImage> OpenFile(string filename, IFileSystem provider)
        {
            using var file = new BinaryFile(filename, provider);
            return await OpenFile(file).ConfigureAwait(false);
        }

        public static async Task<CteImage> OpenFile(IBinaryDataAccessor file)
        {
            var result = new CteImage
            {
                ImageFormat = await file.ReadInt32Async(0x4).ConfigureAwait(false),
                Width = await file.ReadInt32Async(0x8).ConfigureAwait(false),
                Height = await file.ReadInt32Async(0xC).ConfigureAwait(false),
                PixelLength = await file.ReadInt32Async(0x10).ConfigureAwait(false)
            };

            var dataStart = await file.ReadInt32Async(0x18).ConfigureAwait(false);
            var data = await file.ReadArrayAsync(0, (int)file.Length).ConfigureAwait(false);

            var image = new SKBitmap(result.Width, result.Height, SKColorType.Bgra8888, SKAlphaType.Unpremul);
            var pixelIndex = 0;
            for (int y = (result.Height / 8) - 1; y >= 0; y--)
            {
                for (int x = 0; x < result.Width / 8; x++)
                {
                    DrawTile(image, x * 8, y * 8, pixelIndex, result.PixelLength, dataStart, 8, data);
                    pixelIndex += 64;
                }
            }

            result.ContainedImage = image;
            return result;
        }

        private static SKColor GetColor(byte[] data, int pixelIndex, int pixelLength, int dataStart)
        {
            int offset = pixelIndex * (pixelLength / 8) + dataStart;
            if (pixelLength == 0x20) // 32 bit
            {
                return new SKColor(data[offset + 3], data[offset + 2], data[offset + 1], data[offset + 0]);
            }
            else if (pixelLength == 0x18)
            {
                return new SKColor(data[offset + 2], data[offset + 1], data[offset + 0], 255);
            }
            else if (pixelLength == 8)
            {
                byte value = data[offset];
                byte a = (byte)(((value & 0xF0) >> 4) * 17);
                byte c = (byte)((value & 0xF) * 17);
                return new SKColor(c, c, c, a);
            }
            else
            {
                throw new NotImplementedException("Unsupported pixel length: " + pixelLength);
            }
        }

        private static void DrawTile(SKBitmap target, int offsetX, int offsetY, int pixelIndex, int pixelLength, int dataStart, int tileSize, byte[] data)
        {
            if (tileSize == 2)
            {
                target.SetPixel(offsetX + 0, offsetY + 1, GetColor(data, pixelIndex + 0, pixelLength, dataStart));
                target.SetPixel(offsetX + 1, offsetY + 1, GetColor(data, pixelIndex + 1, pixelLength, dataStart));
                target.SetPixel(offsetX + 0, offsetY + 0, GetColor(data, pixelIndex + 2, pixelLength, dataStart));
                target.SetPixel(offsetX + 1, offsetY + 0, GetColor(data, pixelIndex + 3, pixelLength, dataStart));
            }
            else
            {
                int half = tileSize / 2;
                int childPixelCount = half * half;
                DrawTile(target, offsetX + 0, offsetY + half, pixelIndex + childPixelCount * 0, pixelLength, dataStart, half, data);
                DrawTile(target, offsetX + half, offsetY + half, pixelIndex + childPixelCount * 1, pixelLength, dataStart, half, data);
                DrawTile(target, offsetX + 0, offsetY + 0, pixelIndex + childPixelCount * 2, pixelLength, dataStart, half, data);
                DrawTile(target, offsetX + half, offsetY + 0, pixelIndex + childPixelCount * 3, pixelLength, dataStart, half, data);
            }
        }

        public async Task Save(string destination, IFileSystem provider)
        {
            if (ContainedImage == null)
            {
                throw new InvalidOperationException("ContainedImage must not be null when saving.");
            }

            using var file = new BinaryFile(Array.Empty<byte>());
            var empty64 = new byte[64];
            var dataLength = Width * Height * PixelLength;
            file.SetLength(dataLength + 0x80);
            await file.WriteAsync(0, 0).ConfigureAwait(false);
            await file.WriteAsync(1, 0x63).ConfigureAwait(false);
            await file.WriteAsync(2, 0x74).ConfigureAwait(false);
            await file.WriteAsync(3, 0x65).ConfigureAwait(false);
            await file.WriteInt32Async(4, ImageFormat).ConfigureAwait(false);
            await file.WriteInt32Async(8, Width).ConfigureAwait(false);
            await file.WriteInt32Async(0xC, Height).ConfigureAwait(false);
            await file.WriteInt32Async(0x10, PixelLength).ConfigureAwait(false);
            await file.WriteInt32Async(0x14, 0).ConfigureAwait(false);
            await file.WriteInt32Async(0x18, 0x80).ConfigureAwait(false);
            await file.WriteAsync(0x1C, empty64).ConfigureAwait(false);

            int offset = 0x80;
            int chunkLength = (PixelLength * 64) / 8;
            for (int y = (Height / 8) - 1; y >= 0; y--)
            {
                for (int x = 0; x < Width / 8; x++)
                {
                    var tileBytes = GetTileData(ContainedImage, x * 8, y * 8, 8, PixelLength).ToArray();
                    await file.WriteAsync(offset, tileBytes.AsMemory(0, chunkLength)).ConfigureAwait(false);
                    offset += chunkLength;
                }
            }

            provider.WriteAllBytes(destination, await file.ReadArrayAsync(0, (int)file.Length).ConfigureAwait(false));
        }

        private static byte[] GetColorData(SKColor color, int pixelLength)
        {
            if (pixelLength == 0x20)
            {
                return new[] { color.Alpha, color.Blue, color.Green, color.Red };
            }
            else if (pixelLength == 0x18)
            {
                return new[] { color.Blue, color.Green, color.Red };
            }
            else
            {
                throw new NotImplementedException("Unsupported pixel length: " + pixelLength);
            }
        }

        private static List<byte> GetTileData(SKBitmap image, int offsetX, int offsetY, int tileSize, int pixelLength)
        {
            var result = new List<byte>();
            if (tileSize == 2)
            {
                result.AddRange(GetColorData(image.GetPixel(offsetX + 0, offsetY + 1), pixelLength));
                result.AddRange(GetColorData(image.GetPixel(offsetX + 1, offsetY + 1), pixelLength));
                result.AddRange(GetColorData(image.GetPixel(offsetX + 0, offsetY + 0), pixelLength));
                result.AddRange(GetColorData(image.GetPixel(offsetX + 1, offsetY + 0), pixelLength));
            }
            else
            {
                int half = tileSize / 2;
                result.AddRange(GetTileData(image, offsetX + 0, offsetY + half, half, pixelLength));
                result.AddRange(GetTileData(image, offsetX + half, offsetY + half, half, pixelLength));
                result.AddRange(GetTileData(image, offsetX + 0, offsetY + 0, half, pixelLength));
                result.AddRange(GetTileData(image, offsetX + half, offsetY + 0, half, pixelLength));
            }
            return result;
        }

        public static async Task<bool> IsOfType(IBinaryDataAccessor file)
        {
            if (file.Length < 4)
            {
                return false;
            }
            var header = await file.ReadArrayAsync(0, 4).ConfigureAwait(false);
            return header[0] == 0 && header[1] == 0x63 && header[2] == 0x74 && header[3] == 0x65;
        }

        public byte[] ToPngBytes()
        {
            if (ContainedImage == null)
            {
                throw new InvalidOperationException("ContainedImage must not be null.");
            }

            using var skImage = SKImage.FromBitmap(ContainedImage);
            using var data = skImage.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }

        public void LoadFromPng(byte[] pngBytes)
        {
            if (pngBytes == null)
            {
                throw new ArgumentNullException(nameof(pngBytes));
            }

            var decoded = SKBitmap.Decode(pngBytes)
                ?? throw new InvalidDataException("Could not decode the selected PNG file.");

            if (Width > 0 && Height > 0 && (decoded.Width != Width || decoded.Height != Height))
            {
                decoded.Dispose();
                throw new InvalidDataException($"CTE images must be {Width}x{Height} pixels (got {decoded.Width}x{decoded.Height}).");
            }

            if (Width == 0 || Height == 0)
            {
                Width = decoded.Width;
                Height = decoded.Height;
            }

            ContainedImage?.Dispose();
            ContainedImage = decoded;
        }

        public void Dispose()
        {
            ContainedImage?.Dispose();
            ContainedImage = null;
            GC.SuppressFinalize(this);
        }
    }
}
