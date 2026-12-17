namespace SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands
{
    /// <summary>
    /// Represents a command with a single parameter of type <see cref="StringCommandParameter"/>.
    /// </summary>
    public interface ISingleStringParamCommand
    {
        StringCommandParameter Line { get; set; }
    }
}
