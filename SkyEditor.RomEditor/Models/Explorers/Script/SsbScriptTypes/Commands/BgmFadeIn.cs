namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes.Commands
{
    /// <summary>
    /// Fades in background music in BGM 1 or BGM 2.
    /// </summary>
    public class BgmFadeIn : RawCommand
    {
        [CommandParameter(0)]
        public ushort SongID { get; set; }

        [CommandParameter(1)]
        public ushort Frames { get; set; }

        [CommandParameter(2)]
        public ushort Volume { get; set; }

        public override string ToString()
        {
            string name = (IsEoS ? CommandID == 0x21 : CommandID == 0x1C) ? "BgmFadeIn" : "Bgm2FadeIn";
            return $"{name}({SongID}, {Frames}, {Volume})";
        }
    }
}
