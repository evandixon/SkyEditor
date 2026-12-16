namespace SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands
{
    public class FadeTopBg : RawCommand
    {
        public bool IsFadeIn
        {
            get => IsEoS ? CommandID == 0xE8 : CommandID == 0xCB;
            set => CommandID = IsEoS ? (ushort)0xE8 : (ushort)0xCB;
        }

        [CommandParameter(0)]
        public ushort Block { get; set; }

        [CommandParameter(1)]
        public ushort Frames { get; set; }

        public override string ToString() => $"{(IsFadeIn ? "FadeInTopBg" : "FadeOutTopBg")}({Block}, {Frames})";
    }
}
