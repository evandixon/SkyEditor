namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CommandParameterAttribute : Attribute
    {
        public int Index { get; }

        /// <summary>
        /// Marks a property as a Command Parameter.
        /// </summary>
        /// <param name="index">Index of the parameter to store in this property.</param>
        public CommandParameterAttribute(int index)
        {
            Index = index;
        }
    }
}
