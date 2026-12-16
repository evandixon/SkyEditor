namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes.Commands
{
    public class LoadTopPic : RawCommand
    {
        [CommandParameter(0)]
        public ushort PictureID { get; set; }

        public override string ToString()
        {
            string name = (IsEoS ? CommandID == 0x17 : CommandID == 0x13) ? "LoadTopPic" : "LoadTopPic2";
            return $"{name}({PictureID})";
        }
    }
}
