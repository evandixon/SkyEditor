namespace SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands
{
    /// <summary>
    /// The target of a logical Goto statement.
    /// </summary>
    public class GotoLabel : LogicalCommand
    {
        public string Name { get; set; } = string.Empty;
    }
}
