namespace SkyEditor.RomEditor.Models.Explorers.Script.SsbScriptTypes.Commands
{
    public class LoadBottomPic : RawCommand
    {
        [CommandParameter(0)]
        public ushort PictureID { get; set; }

        public override string ToString() => $"LoadBottomPic({PictureID})";
    }
}
