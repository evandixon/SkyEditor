namespace SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands
{
    public class CaseText : RawCommand
    {
        [CommandParameter(0)]
        public ushort CaseValue { get; set; }

        [CommandParameter(1)]
        public StringCommandParameter Text { get; set; } = new StringCommandParameter();

        public override string ToString() => $"CaseText({CaseValue}, \"{Text.English}\")";
    }
}
