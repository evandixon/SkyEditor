using System;
using System.Collections.Generic;
using System.Linq;

namespace SkyEditor.RomEditor.Models.Explorers
{
    public class WanImage
    {
        public List<WanImageStrip> Strips { get; set; } = new List<WanImageStrip>();

        public byte[] UnpackBytes()
        {
            int total = Strips.Sum(s => s.IsZeroFill ? s.Amount : s.Pixels.Length);
            var buffer = new byte[total];
            int offset = 0;
            foreach (var strip in Strips)
            {
                if (strip.IsZeroFill)
                {
                    offset += strip.Amount;
                }
                else
                {
                    Buffer.BlockCopy(strip.Pixels, 0, buffer, offset, strip.Pixels.Length);
                    offset += strip.Pixels.Length;
                }
            }
            return buffer;
        }
    }
}
