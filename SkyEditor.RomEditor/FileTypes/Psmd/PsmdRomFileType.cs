using SkyEditor.Core;
using SkyEditor.CtrToolkit;
using SkyEditor.CtrToolkit.Ctr;
using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.FileTypes.Ctr;
using SkyEditor.RomEditor.ViewModels.Ctr;
using SkyEditor.RomEditor.ViewModels.Psmd;

namespace SkyEditor.RomEditor.FileTypes.Psmd
{
    public class PsmdRomFileType : ThreeDsRomFileType
    {
        private readonly SkyEditorOptions? options;

        public PsmdRomFileType(SkyEditorOptions? options = null) : base(options)
        {
            this.options = options;
        }

        public override string Name => "Pokemon Super Mystery Dungeon ROM";

        public override Task<bool> CanLoad(BinaryFile file) => PsmdRomViewModel.IsOfType(file);

        public override async Task<ThreeDsRomViewModel> Load(BinaryFile file)
        {
            var format = await CiaFile.IsCia(file) ? CtrRomFormat.Cia : CtrRomFormat.Ncsd;
            return new PsmdRomViewModel(await ThreeDsRom.LoadFromFile(file), format, options);
        }
    }
}
