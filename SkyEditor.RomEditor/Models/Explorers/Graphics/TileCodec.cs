using SkiaSharp;

namespace SkyEditor.RomEditor.Models.Explorers.Graphics
{
    /// <summary>
    /// Encodes, decodes, and blits Nintendo DS 8x8 tiled 4bpp and 8bpp pixel data.
    /// </summary>
    public static class TileCodec
    {
        public const int TileSize = 8;
        public const int PixelsPerTile = TileSize * TileSize;
        public const int BytesPerTile4bpp = 32;
        public const int BytesPerTile8bpp = 64;

        /// <summary>
        /// Decodes a grid of 8x8 4bpp tiles into a row-major array of palette indices (0..15).
        /// </summary>
        public static void DecodeTiled4bpp(ReadOnlySpan<byte> tiledData, int tilesX, int tilesY, Span<byte> destIndices)
        {
            int width = tilesX * TileSize;
            int height = tilesY * TileSize;
            if (destIndices.Length < width * height)
            {
                throw new ArgumentException($"Destination buffer must hold at least {width * height} indices.", nameof(destIndices));
            }

            for (int ty = 0; ty < tilesY; ty++)
            {
                for (int tx = 0; tx < tilesX; tx++)
                {
                    int tileOffset = (ty * tilesX + tx) * BytesPerTile4bpp;
                    for (int py = 0; py < TileSize; py++)
                    {
                        int outRow = (ty * TileSize + py) * width + tx * TileSize;
                        for (int px = 0; px < TileSize; px += 2)
                        {
                            int byteIndex = tileOffset + py * 4 + (px / 2);
                            byte packed = byteIndex < tiledData.Length ? tiledData[byteIndex] : (byte)0;
                            destIndices[outRow + px] = (byte)(packed & 0x0F);
                            destIndices[outRow + px + 1] = (byte)((packed >> 4) & 0x0F);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Encodes a rectangular tile region from a row-major index buffer into 8x8 4bpp tiled pixel data.
        /// Out-of-bounds pixels are encoded as 0.
        /// </summary>
        public static void EncodeTiled4bpp(
            ReadOnlySpan<byte> srcIndices,
            int srcWidth,
            int srcHeight,
            int tilesX,
            int tilesY,
            Span<byte> destTiledData,
            int startTileX = 0,
            int startTileY = 0)
        {
            int requiredBytes = tilesX * tilesY * BytesPerTile4bpp;
            if (destTiledData.Length < requiredBytes)
            {
                throw new ArgumentException($"Destination buffer must hold at least {requiredBytes} bytes.", nameof(destTiledData));
            }

            int offset = 0;
            for (int ty = 0; ty < tilesY; ty++)
            {
                for (int tx = 0; tx < tilesX; tx++)
                {
                    int baseY = (startTileY + ty) * TileSize;
                    int baseX = (startTileX + tx) * TileSize;
                    for (int py = 0; py < TileSize; py++)
                    {
                        int sy = baseY + py;
                        for (int px = 0; px < TileSize; px += 2)
                        {
                            int sx0 = baseX + px;
                            int sx1 = sx0 + 1;
                            byte low = sy < srcHeight && sx0 < srcWidth ? (byte)(srcIndices[sy * srcWidth + sx0] & 0x0F) : (byte)0;
                            byte high = sy < srcHeight && sx1 < srcWidth ? (byte)(srcIndices[sy * srcWidth + sx1] & 0x0F) : (byte)0;
                            destTiledData[offset++] = (byte)(low | (high << 4));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Blits a grid of 8x8 4bpp or 8bpp tiles directly into a BGRA8888 pixel buffer.
        /// </summary>
        public static void BlitTiledToBgra(
            ReadOnlySpan<byte> tiledData,
            int tilesX,
            int tilesY,
            bool is8bpp,
            ReadOnlySpan<SKColor> palette,
            Span<byte> destPixels,
            int destRowBytes,
            int destWidth,
            int destHeight,
            int destX = 0,
            int destY = 0,
            bool flipX = false,
            bool flipY = false,
            bool transparentIndex0 = true)
        {
            int regionW = tilesX * TileSize;
            int regionH = tilesY * TileSize;
            int bytesPerTile = is8bpp ? BytesPerTile8bpp : BytesPerTile4bpp;

            for (int ty = 0; ty < tilesY; ty++)
            {
                for (int tx = 0; tx < tilesX; tx++)
                {
                    int tileByteStart = (ty * tilesX + tx) * bytesPerTile;
                    for (int py = 0; py < TileSize; py++)
                    {
                        int localY = ty * TileSize + py;
                        if (flipY)
                        {
                            localY = regionH - 1 - localY;
                        }

                        int drawY = destY + localY;
                        if (drawY < 0 || drawY >= destHeight)
                        {
                            continue;
                        }

                        int rowOffset = drawY * destRowBytes;
                        for (int px = 0; px < TileSize; px++)
                        {
                            int colorIdx = 0;
                            if (is8bpp)
                            {
                                int byteIdx = tileByteStart + py * TileSize + px;
                                if (byteIdx < tiledData.Length)
                                {
                                    colorIdx = tiledData[byteIdx];
                                }
                            }
                            else
                            {
                                int byteIdx = tileByteStart + py * 4 + (px / 2);
                                if (byteIdx < tiledData.Length)
                                {
                                    byte b = tiledData[byteIdx];
                                    colorIdx = (px & 1) == 0 ? (b & 0x0F) : ((b >> 4) & 0x0F);
                                }
                            }

                            if (transparentIndex0 && colorIdx == 0)
                            {
                                continue;
                            }

                            if ((uint)colorIdx >= (uint)palette.Length)
                            {
                                continue;
                            }

                            int localX = tx * TileSize + px;
                            if (flipX)
                            {
                                localX = regionW - 1 - localX;
                            }

                            int drawX = destX + localX;
                            if (drawX < 0 || drawX >= destWidth)
                            {
                                continue;
                            }

                            SKColor color = palette[colorIdx];
                            int pixelOffset = rowOffset + drawX * 4;
                            destPixels[pixelOffset + 0] = color.Blue;
                            destPixels[pixelOffset + 1] = color.Green;
                            destPixels[pixelOffset + 2] = color.Red;
                            destPixels[pixelOffset + 3] = color.Alpha;
                        }
                    }
                }
            }
        }
    }
}
