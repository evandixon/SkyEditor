namespace SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands
{
    public class Delay : RawCommand
    {
        [CommandParameter(0)]
        public ushort Frames { get; set; }

        public override string ToString() => $"Delay({Frames})";
    }
}
