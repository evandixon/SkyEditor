using SkyEditor.IO.Binary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SkyEditor.Core
{
    public class EditorViewModel
    {
        protected readonly List<IFileType> fileTypes = [];

        public ObservableCollection<FileViewModel> OpenFiles { get; set; } = [];

        public void RegisterModule(SkyEditorModule module)
        {
            foreach (var fileType in module.FileTypes)
            {
                fileTypes.Add(fileType);
            }
        }

        public async Task<bool> OpenFile(Uri filename)
        {
            var binaryFile = new BinaryFile(filename.LocalPath);
            return await OpenFile(binaryFile);
        }

        public async Task<bool> OpenFile(Stream stream, string? filename = null)
        {
            var binaryFile = new BinaryFile(stream)
            {
                Filename = filename
            };
            return await OpenFile(binaryFile);
        }

        public async Task<bool> OpenFile(byte[] rawData, string? filename = null)
        {
            var binaryFile = new BinaryFile(rawData)
            {
                Filename = filename
            };
            return await OpenFile(binaryFile);
        }

        public async Task<bool> OpenFile(BinaryFile binaryFile)
        {
            var fileExtension = Path.GetExtension(binaryFile.Filename)?.TrimStart('.') ?? string.Empty;

            // Prioritize file types with the appropriate extension
            foreach (var fileType in fileTypes.OrderByDescending(f => f.FileExtensions.Contains(fileExtension) ? 1 : 0))
            {
                if (await fileType.CanLoad(binaryFile))
                {
                    OpenFiles.Add(new FileViewModel
                    {
                        Name = Path.GetFileName(binaryFile.Filename) ?? string.Empty,
                        Filename = binaryFile.Filename,
                        File = await fileType.Load(binaryFile),
                        FileType = fileType
                    });
                    return true;
                }
            }

            return false;
        }
    }
}
