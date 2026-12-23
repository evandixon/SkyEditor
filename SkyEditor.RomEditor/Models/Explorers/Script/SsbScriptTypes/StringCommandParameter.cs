namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes
{
    /// <summary>
    /// The parameter of a command that stores a game string.
    /// </summary>
    public class StringCommandParameter
    {
        /// <summary>
        /// The default value of the string.
        /// In US and European games, this is the English value of the string.
        /// In Japanese games, this stores the Japanese value.
        /// </summary>
        public string English { get; set; } = string.Empty;

        public override string ToString() => English;
    }
}
