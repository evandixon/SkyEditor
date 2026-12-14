namespace SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands
{
    public class SwitchTalk : RawCommand
    {
        [CommandParameter(0)]
        public ushort CharacterID { get; set; }

        public bool IsMonologue
        {
            get => IsEoS ? CommandID == 0xAC : CommandID == 0x99;
            set
            {
                if (value)
                {
                    CommandID = IsEoS ? (ushort)0xAC : (ushort)0x99;
                }
                else
                {
                    CommandID = IsEoS ? (ushort)0xAD : (ushort)0x100;
                }
            }
        }

        public override string ToString() => $"{(IsMonologue ? "SwitchMonologue" : "SwitchTalk")}({CharacterID})";
    }
}
