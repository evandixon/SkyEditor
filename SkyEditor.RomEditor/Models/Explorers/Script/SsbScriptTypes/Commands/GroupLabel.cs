namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes.Commands
{
    /// <summary>
    /// The start of a group.
    /// </summary>
    public class GroupLabel : LogicalCommand
    {
        public ushort GroupIndex { get; set; }
        public ushort Type { get; set; }
        public ushort Unknown { get; set; }

        public override string ToString() => $"GroupLabel({GroupIndex}, {Type}, {Unknown})";
    }
}
