namespace SkyEditor.RomEditor.Models.Explorers
{
    public class WanImage
    {
        public List<WanImageStrip> Strips { get; set; } = new List<WanImageStrip>();

        public WanImage Clone() => new()
        {
            Strips = Strips.Select(s => new WanImageStrip
            {
                Pixels = s.Pixels.ToArray(),
                IsZeroFill = s.IsZeroFill,
                Amount = s.Amount,
                Unk14 = s.Unk14,
                ZSort = s.ZSort
            }).ToList()
        };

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
