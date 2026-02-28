using System;
using System.Collections.Generic;

namespace DotNetNdsToolkit.Subtypes
{
    public class FilenameTable
    {
        public FilenameTable()
        {
            FileIndex = -1;
            Children = new List<FilenameTable>();
        }

        public string? Name { get; set; }

        public int FileIndex { get; set; }

        public UInt16 DirectoryID { get; set; }

        public bool IsDirectory => FileIndex < 0;

        public List<FilenameTable> Children { get; set; }

        public override string? ToString()
        {
            return Name;
        }
    }
}
