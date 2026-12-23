namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes.Commands
{
    public class ImagePos : RawCommand
    {
        [CommandParameter(0)] public ushort C { get; set; }
        [CommandParameter(1)] public ushort R { get; set; }
        [CommandParameter(2)] public ushort X { get; set; }
        [CommandParameter(3)] public ushort Y { get; set; }

        public override string ToString() => $"ImagePos({C}, {R}, {X}, {Y})";
    }
}
