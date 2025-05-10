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
            var fileExtension = Path.GetExtension(filename.LocalPath).TrimStart('.');
            var binaryFile = new BinaryFile(filename.LocalPath);

            // Prioritize file types with the appropriate extension
            foreach (var fileType in fileTypes.OrderByDescending(f => f.FileExtensions.Contains(fileExtension) ? 1 : 0))
            {
                if (await fileType.CanLoad(binaryFile))
                {
                    OpenFiles.Add(new FileViewModel
                    {
                        Name = Path.GetFileName(filename.LocalPath),
                        Filename = filename.LocalPath,
                        File = await fileType.Load(binaryFile)
                    });
                    return true;
                }
            }

            return false;
        }
    }
}
