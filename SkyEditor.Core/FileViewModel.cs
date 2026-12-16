using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyEditor.Core
{
    public class FileViewModel
    {
        public required string Name { get; set; }
        public string? Filename { get; set; }
        public required object File { get; set; }

        /// <summary>
        /// The original binary file that was opened, if any.
        /// </summary>
        public BinaryFile? BinaryFile { get; set; }

        /// <summary>
        /// The file system from which this file or directory was opened, if any.
        /// </summary>
        public IFileSystem? FileSystem { get; set; }

        /// <summary>
        /// The file type used to load and save <see cref="File"/>, or null if this "file" isn't backed by a file or file type.
        /// </summary>
        public IFileType? FileType { get; set; }

        /// <summary>
        /// True if this file can be saved. Currently, that means it has a file type.
        /// </summary>
        public bool CanSave => FileType != null;

        /// <summary>
        /// Returns true if closing this file in the UI should prompt for confirmation.
        /// </summary>
        public bool ShouldConfirmClose()
        {
            return FileType?.ShouldConfirmClose(File) ?? false;
        }
    }
}
