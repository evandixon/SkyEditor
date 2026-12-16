namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes.Commands
{
    /// <summary>
    /// Represents a compiled Goto command, pointing to the address of a specific command.
    /// </summary>
    public class GotoCommandRaw : RawCommand
    {
        [CommandParameter(0)]
        public GotoTarget Target { get; set; } = new GotoTarget();
    }
}
