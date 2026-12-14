namespace SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands
{
    public class MonologueCommand : RawCommand, ISingleStringParamCommand
    {
        [CommandParameter(0)]
        public StringCommandParameter Line { get; set; } = new StringCommandParameter();

        public override string ToString() => $"Monologue \"{Line}\"";
    }
}
