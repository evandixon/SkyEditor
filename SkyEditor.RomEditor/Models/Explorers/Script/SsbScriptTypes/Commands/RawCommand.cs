namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes.Commands
{
    /// <summary>
    /// An unknown command in an SSB script.
    /// </summary>
    public class RawCommand : LogicalCommand
    {
        public ushort CommandID { get; set; }

        /// <summary>
        /// The parameters for the command if there are no properties with the appropriate attribute.
        /// In any case, this must be the proper size for the command.
        /// </summary>
        public List<ushort> Params { get; set; } = new List<ushort>();

        /// <summary>
        /// Gets or sets whether or not this command is a command for Explorers of Sky. If false, it's for Explorers of Time/Darkness.
        /// </summary>
        public bool IsEoS { get; set; }

        public override string ToString() => $"Raw {CommandID}";
    }
}
