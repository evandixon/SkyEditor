using SkyEditor.IO.FileSystem;

namespace SkyEditor.RomEditor.Infrastructure
{
    /// <summary>
    /// Wraps an <see cref="IFileSystem"/> rooted at a specific directory path.
    /// </summary>
    public class SubdirectoryFileSystem : IFileSystem
    {
        public SubdirectoryFileSystem(IFileSystem inner, string rootDirectory)
        {
            Inner = inner ?? throw new ArgumentNullException(nameof(inner));
            RootDirectory = rootDirectory.TrimEnd('/', '\\');
        }

        private IFileSystem Inner { get; }
        private string RootDirectory { get; }

        public string WorkingDirectory
        {
            get => "/";
            set { }
        }

        public void ResetWorkingDirectory() { }

        private string MapPath(string path)
        {
            var relative = path.Replace('\\', '/').TrimStart('/');
            return string.IsNullOrEmpty(relative) ? RootDirectory : Path.Combine(RootDirectory, relative);
        }

        private string UnmapPath(string fullPath)
        {
            var rel = Path.GetRelativePath(RootDirectory, fullPath).Replace('\\', '/');
            return rel == "." ? "/" : "/" + rel.TrimStart('/');
        }

        public long GetFileLength(string filename) => Inner.GetFileLength(MapPath(filename));
        public bool FileExists(string filename) => Inner.FileExists(MapPath(filename));
        public bool DirectoryExists(string path) => Inner.DirectoryExists(MapPath(path));
        public void CreateDirectory(string path) => Inner.CreateDirectory(MapPath(path));
        public string[] GetFiles(string path, string searchPattern, bool topDirectoryOnly) =>
            Inner.GetFiles(MapPath(path), searchPattern, topDirectoryOnly).Select(UnmapPath).ToArray();
        public string[] GetDirectories(string path, bool topDirectoryOnly) =>
            Inner.GetDirectories(MapPath(path), topDirectoryOnly).Select(UnmapPath).ToArray();
        public byte[] ReadAllBytes(string filename) => Inner.ReadAllBytes(MapPath(filename));
        public void WriteAllBytes(string filename, byte[] data) => Inner.WriteAllBytes(MapPath(filename), data);
        public void CopyFile(string sourceFilename, string destinationFilename) => Inner.CopyFile(MapPath(sourceFilename), MapPath(destinationFilename));
        public void DeleteFile(string filename) => Inner.DeleteFile(MapPath(filename));
        public void DeleteDirectory(string path) => Inner.DeleteDirectory(MapPath(path));
        public string GetTempFilename() => Inner.GetTempFilename();
        public string GetTempDirectory() => Inner.GetTempDirectory();
        public Stream OpenFile(string filename) => Inner.OpenFile(MapPath(filename));
        public Stream OpenFileReadOnly(string filename) => Inner.OpenFileReadOnly(MapPath(filename));
        public Stream OpenFileWriteOnly(string filename) => Inner.OpenFileWriteOnly(MapPath(filename));
    }
}
