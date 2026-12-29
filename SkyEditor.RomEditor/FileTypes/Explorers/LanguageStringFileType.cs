using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Explorers.Structures;
using SkyEditor.RomEditor.ViewModels.Explorers.Structures;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.RomEditor.FileTypes.Explorers
{
    public class LanguageStringFileType : BinaryFileTypeBase<LanguageStringViewModel>
    {
        public override string Name => "Explorers Language String (text_*.str)";
        public override List<string> FileExtensions { get; } = ["str"];

        public override async Task<LanguageStringViewModel> Load(BinaryFile file)
        {
            return new LanguageStringViewModel(LanguageString.OpenFile(await ReadAllBytesAsync(file).ConfigureAwait(false)));
        }

        public override Task<BinaryFile> SaveAsNew(LanguageStringViewModel file, ProgressReportToken? progressReportToken = null)
        {
            return Task.FromResult(new BinaryFile(file.ToModel().ToByteArray()));
        }
    }
}
