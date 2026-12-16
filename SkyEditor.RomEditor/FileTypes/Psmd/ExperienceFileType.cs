using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class ExperienceFileType : BinaryFileTypeBase<ExperienceViewModel>
    {
        public override string Name => "PSMD Experience Table";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override async Task<ExperienceViewModel> Load(BinaryFile file)
        {
            return new ExperienceViewModel(await Experience.OpenFile(file).ConfigureAwait(false));
        }
    }
}
