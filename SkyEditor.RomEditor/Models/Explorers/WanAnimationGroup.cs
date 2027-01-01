using System.Collections.Generic;

namespace SkyEditor.RomEditor.Models.Explorers
{
    public class WanAnimationGroup
    {
        public ushort Unk16 { get; set; }
        public List<List<WanSequenceFrame>> Sequences { get; set; } = new List<List<WanSequenceFrame>>();
    }
}
