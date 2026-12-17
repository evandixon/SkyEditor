using SkyEditor.Blazor.Client.Services;
using SkyEditor.DsRomPatcher;

namespace SkyEditor.Blazor.Client.Components.DsRomPatcher
{
    public class RomSelectionInfo
    {
        public IPickedFile? File { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public RomType RomType { get; set; } = RomType.None;
        public string NdsGameTitle { get; set; } = string.Empty;
        public string GameCode { get; set; } = string.Empty;
        public string ThreeDsProductCode { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;
    }
}
