using System;
using System.Threading.Tasks;

namespace SkyEditor.Core
{
    public interface IUserSettingsService
    {
        event Action<SkyEditorOptions>? SettingsSaved;
        bool CanEditUserSettings { get; }
        SkyEditorOptions LoadUserSettings();
        Task SaveUserSettingsAsync(SkyEditorOptions options);
    }
}
