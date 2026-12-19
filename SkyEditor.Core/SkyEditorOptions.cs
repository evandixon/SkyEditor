using System.Text.Json.Serialization;

namespace SkyEditor.Core
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ThemeMode
    {
        SystemDefault = 0,
        Light = 1,
        Dark = 2
    }

    public class SkyEditorOptions
    {
        public bool DeveloperMode { get; set; }
        public ThemeMode Theme { get; set; } = ThemeMode.SystemDefault;
    }
}
