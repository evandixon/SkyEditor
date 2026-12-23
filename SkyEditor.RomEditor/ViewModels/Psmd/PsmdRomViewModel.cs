using SkyEditor.Core;
using SkyEditor.CtrToolkit;
using SkyEditor.IO.Binary;
using SkyEditor.RomEditor.ViewModels.Ctr;

namespace SkyEditor.RomEditor.ViewModels.Psmd
{
    public class PsmdRomViewModel : ThreeDsRomViewModel
    {
        public const string ExpectedGameCode = "0004000000174600";

        public PsmdRomViewModel(ThreeDsRom model, CtrRomFormat format = CtrRomFormat.Ncsd, SkyEditorOptions? options = null) : base(model, format, options)
        {
            Backgrounds = new PsmdBackgroundsViewModel(model.FileSystem);
            Messages = new PsmdMessagesViewModel(model.FileSystem);
            Scripts = new PsmdScriptsViewModel(model.FileSystem, Messages);
            if (options?.DeveloperMode == true)
            {
                Tabs.Add(Backgrounds);
                Tabs.Add(Scripts);
            }
        }

        public PsmdBackgroundsViewModel Backgrounds { get; }
        public PsmdMessagesViewModel Messages { get; }
        public PsmdScriptsViewModel Scripts { get; }

        public override async Task PrepareForSaveAsync(CancellationToken cancellationToken = default)
        {
            await Scripts.CommitModifiedScriptsAsync().ConfigureAwait(false);
            await base.PrepareForSaveAsync(cancellationToken).ConfigureAwait(false);
        }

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
