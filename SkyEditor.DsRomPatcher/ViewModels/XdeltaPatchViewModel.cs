namespace SkyEditor.DsRomPatcher.ViewModels
{
    public class XdeltaPatchViewModel
    {
        public XdeltaPatchViewModel(string fileName, byte[] patchBytes, string? filePath = null)
        {
            FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
            PatchBytes = patchBytes ?? throw new ArgumentNullException(nameof(patchBytes));
            FilePath = filePath;
        }

        public string FileName { get; }
        public byte[] PatchBytes { get; }
        public string? FilePath { get; }
    }
}
