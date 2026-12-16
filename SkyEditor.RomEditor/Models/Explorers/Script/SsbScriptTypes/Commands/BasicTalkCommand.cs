namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes.Commands
{
    public class BasicTalkCommand : RawCommand, ISingleStringParamCommand
    {
        [CommandParameter(0)]
        public StringCommandParameter Line { get; set; } = new StringCommandParameter();
    }
}
