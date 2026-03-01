namespace SkyEditor.DsRomPatcher.ConsoleApp
{
    public class FilePatcherOldMetadata
    {
        /// <summary>
        /// Regular expression matching all file paths of a ROM that this patcher supports.
        /// </summary>
        public string? FilePath { get; set; }

        /// <summary>
        /// Relative path of the program used to create patches
        /// </summary>
        public string? CreatePatchProgram { get; set; }

        /// <summary>
        /// Arguments for the CreatePatchProgram.
        /// {0} is a placeholder for the original file, 
        /// {1} is a placeholder for the updated file, 
        /// and {2} is a placeholder for the output patch file.
        /// </summary>
        public string? CreatePatchArguments { get; set; }

        /// <summary>
        /// Relative path of the program used to apply patches.
        /// </summary>
        public string? ApplyPatchProgram { get; set; }

        /// <summary>
        /// Arguments for the ApplyPatchProgram.
        /// {0} is a placeholder for the original file, 
        /// {1} is a placeholder for the patch file, 
        /// and {2} is a placeholder for the output file.
        /// </summary>
        public string? ApplyPatchArguments { get; set; }

        /// <summary>
        /// Whether or not multiple patches can be applied to the same file.
        /// </summary>
        public bool IsPatchMergeSafe { get; set; }

        /// <summary>
        /// Extension of the patch file
        /// </summary>
        public string? PatchExtension { get; set; }

        /// <summary>
        /// Relative paths of dependency files required by either the 
        /// CreatePatchProgram or the ApplyPatchProgram.
        /// </summary>
        public List<string> Dependencies { get; set; } = [];

        public override bool Equals(object? obj)
        {
            if (obj is FilePatcherOldMetadata other)
            {
                return FilePath == other.FilePath &&
                       CreatePatchProgram == other.CreatePatchProgram &&
                       CreatePatchArguments == other.CreatePatchArguments &&
                       ApplyPatchProgram == other.ApplyPatchProgram &&
                       ApplyPatchArguments == other.ApplyPatchArguments &&
                       IsPatchMergeSafe == other.IsPatchMergeSafe &&
                       PatchExtension == other.PatchExtension &&
                       ((Dependencies == null && other.Dependencies == null) ||
                        (Dependencies != null && other.Dependencies != null &&
                         Dependencies.SequenceEqual(other.Dependencies)));
            }

            return false;
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(FilePath);
            hash.Add(CreatePatchProgram);
            hash.Add(CreatePatchArguments);
            hash.Add(ApplyPatchProgram);
            hash.Add(ApplyPatchArguments);
            hash.Add(IsPatchMergeSafe);
            hash.Add(PatchExtension);

            if (Dependencies != null)
            {
                foreach (var dep in Dependencies)
                {
                    hash.Add(dep);
                }
            }

            return hash.ToHashCode();
        }
    }
}
