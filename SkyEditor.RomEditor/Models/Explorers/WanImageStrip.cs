using System;

namespace SkyEditor.RomEditor.Models.Explorers
{
    public class WanImageStrip
    {
        /// <summary>
        /// Pixel data (4bpp or 8bpp). If <see cref="IsZeroFill"/> is true, represents <see cref="Amount"/> zero bytes.
        /// </summary>
        public byte[] Pixels { get; set; } = Array.Empty<byte>();
        public ushort Amount { get; set; }
        public bool IsZeroFill { get; set; }
        public ushort Unk14 { get; set; }
        public uint ZSort { get; set; }
    }
}
