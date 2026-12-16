using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.ViewModels.Nds;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class ExplorersSkyRomViewModel : NdsRomViewModel
    {
        public const string ExpectedGameCode = "C2SE";
        public const string ExpectedGameTitle = "POKEDUN SORA";

        public ExplorersSkyRomViewModel(NdsRom model) : base(model)
        {
            Backgrounds = new ExplorersSkyBackgroundsViewModel(model.FileSystem);
            Tabs.Add(Backgrounds);
        }

        public ExplorersSkyBackgroundsViewModel Backgrounds { get; }

        public static bool IsOfType(NdsRom rom)
        {
            if (rom?.Header == null)
            {
                return false;
            }

            return string.Equals(rom.Header.GameCode.TrimEnd('\0').Trim(), ExpectedGameCode, StringComparison.OrdinalIgnoreCase)
                && string.Equals(rom.Header.GameTitle.TrimEnd('\0').Trim(), ExpectedGameTitle, StringComparison.OrdinalIgnoreCase);
        }
    }
}
