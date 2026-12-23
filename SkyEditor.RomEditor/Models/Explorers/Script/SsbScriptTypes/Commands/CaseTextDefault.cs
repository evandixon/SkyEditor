namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes.Commands
{
    public class CaseTextDefault : RawCommand, ISingleStringParamCommand
    {
        [CommandParameter(0)]
        public StringCommandParameter Line { get; set; } = new StringCommandParameter();

        public override string ToString() => $"CaseTextDefault(\"{Line.English}\")";
    }
}
