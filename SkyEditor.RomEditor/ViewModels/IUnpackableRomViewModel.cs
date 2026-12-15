using SkyEditor.IO.FileSystem;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.ViewModels
{
    public interface IUnpackableRomViewModel
    {
        Task Unpack(string directoryName, ProgressReportToken? progressReportToken = null);
        Task Unpack(string directoryName, IFileSystem fileSystem, ProgressReportToken? progressReportToken = null);
    }
}
