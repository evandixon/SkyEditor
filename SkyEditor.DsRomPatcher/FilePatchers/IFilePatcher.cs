namespace SkyEditor.DsRomPatcher.FilePatchers
{
    public interface IFilePatcher
    {
        bool SupportsFilePath(string filePath);
        Task ApplyPatch(Stream inputStream, Stream delta, Stream outputStream);
    }
}
