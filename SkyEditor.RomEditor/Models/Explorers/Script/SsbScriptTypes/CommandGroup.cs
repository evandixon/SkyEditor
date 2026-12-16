namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes
{
    public class CommandGroup
    {
        /// <summary>
        /// Points to a command in SSB.Commands
        /// </summary>
        public ushort CommandNumber { get; set; }
        public ushort Type { get; set; }
        public ushort Unknown { get; set; }
    }
}
