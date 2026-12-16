using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.Models.Psmd.Structures;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class JukeboxBinFileType : BinaryFileTypeBase<JukeboxBinViewModel>
    {
        public override string Name => "PSMD Jukebox Bin";
        public override List<string> FileExtensions { get; } = ["bin"];

        public override Task<bool> CanLoad(BinaryFile file) => HasFilenameAsync(file, "jukebox.bin");

        public override async Task<JukeboxBinViewModel> Load(BinaryFile file)
        {
            return new JukeboxBinViewModel(await JukeboxBin.OpenFile(file).ConfigureAwait(false));
        }
    }
}
