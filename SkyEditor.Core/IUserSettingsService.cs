using System.Threading.Tasks;

namespace SkyEditor.Core
{
    public interface IUserSettingsService
    {
        bool CanEditUserSettings { get; }
        SkyEditorOptions LoadUserSettings();
        Task SaveUserSettingsAsync(SkyEditorOptions options);
    }
}
