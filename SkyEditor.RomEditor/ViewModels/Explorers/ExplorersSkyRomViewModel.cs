using SkyEditor.Core;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.NdsToolkit;
using SkyEditor.RomEditor.ViewModels.Nds;

namespace SkyEditor.RomEditor.ViewModels.Explorers
{
    public class ExplorersSkyRomViewModel : NdsRomViewModel
    {
        public const string ExpectedGameCode = "C2SE";
        public const string ExpectedGameTitle = "POKEDUN SORA";

        public ExplorersSkyRomViewModel(NdsRom model, SkyEditorOptions? options = null) : base(model, options)
        {
            Backgrounds = new ExplorersSkyBackgroundsViewModel(model.FileSystem);
            if (options?.DeveloperMode == true)
            {
                Tabs.Add(Backgrounds);
            }
        }

        public ExplorersSkyBackgroundsViewModel Backgrounds { get; }

        public static bool IsOfType(NdsRom rom)
        {
            if (rom?.Header == null)
            {
                return false;
            }

            return IsOfType(rom.Header.GameTitle, rom.Header.GameCode);
        }

        private static bool IsHeaderOfType(ReadOnlySpan<byte> headerBytes)
        {
            if (headerBytes.Length < 0x10)
            {
                return false;
            }

            var gameTitle = System.Text.Encoding.ASCII.GetString(headerBytes[..12]);
            var gameCode = System.Text.Encoding.ASCII.GetString(headerBytes.Slice(12, 4));
            return IsOfType(gameTitle, gameCode);
        }

        public static async Task<bool> IsOfType(BinaryFile file)
        {
            if (!await NdsRom.IsOfType(file).ConfigureAwait(false) || file.Length < 0x10)
            {
                return false;
            }

            var headerBytes = await file.ReadArrayAsync(0, 0x10).ConfigureAwait(false);
            return IsHeaderOfType(headerBytes);
        }

        public static bool IsOfType(string directoryPath, IFileSystem fileSystem)
        {
            var headerPath = Path.Combine(directoryPath, "header.bin");
            if (!fileSystem.FileExists(headerPath))
            {
                return false;
            }

            return IsHeaderOfType(fileSystem.ReadAllBytes(headerPath));
        }

        private static bool IsOfType(string gameTitle, string gameCode)
        {
            return string.Equals(gameCode.TrimEnd('\0').Trim(), ExpectedGameCode, StringComparison.OrdinalIgnoreCase)
                && string.Equals(gameTitle.TrimEnd('\0').Trim(), ExpectedGameTitle, StringComparison.OrdinalIgnoreCase);
        }
    }
}
