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

        public required IFileType FileType { get; set; }
    }
}
