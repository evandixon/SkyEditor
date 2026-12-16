using SkyEditor.CtrToolkit;
using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.ViewModels.Ctr;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PsmdRomViewModel : ThreeDsRomViewModel
    {
        public const string ExpectedGameCode = "0004000000174600";

        public PsmdRomViewModel(ThreeDsRom model, CtrRomFormat format = CtrRomFormat.Ncsd) : base(model, format)
        {
            Backgrounds = new PsmdBackgroundsViewModel(model.FileSystem);
            Tabs.Add(Backgrounds);
        }

        public PsmdBackgroundsViewModel Backgrounds { get; }

        public static bool IsOfType(ThreeDsRom rom)
        {
            var gameCode = rom?.GetPartitionOrDefault(0)?.Header?.ProgramId.ToString("X16");
            return string.Equals(gameCode, ExpectedGameCode, StringComparison.OrdinalIgnoreCase);
        }

        public static async Task<bool> IsOfType(BinaryFile file)
        {
            if (!await ThreeDsRom.IsThreeDsRom(file).ConfigureAwait(false))
            {
                return false;
            }

            var rom = await ThreeDsRom.LoadFromFile(file).ConfigureAwait(false);
            return IsOfType(rom);
        }
    }
}
