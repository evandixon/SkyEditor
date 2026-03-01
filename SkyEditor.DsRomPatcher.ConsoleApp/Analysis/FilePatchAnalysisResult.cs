using SkyEditor.DsRomPatcher.ConsoleApp.FilePatchers;

namespace SkyEditor.DsRomPatcher.ConsoleApp.Analysis
{
    public class FilePatchAnalysisResult
    {
        /// <summary>
        /// Relative path of the file to be patched
        /// </summary>
        public string? SourceFile { get; set; }

        /// <summary>
        /// Dictionary matching relative paths of patch files to the patcher used to apply them.
        /// </summary>
        public Dictionary<string, IFilePatcher> Patches { get; set; } = [];

        /// <summary>
        /// List of relative paths of patches without an available patcher.
        /// </summary>
        public List<string> MissingPatchers { get; set; } = [];
    }
}
