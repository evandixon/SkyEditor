using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SkyEditor.Core.ViewModels;
using SkyEditor.IO.Binary;
using SkyEditor.Utilities.AsyncFor;

namespace SkyEditor.Core.FileTypes
{
    public class SettingsFileType : FileTypeBase<SettingsViewModel>
    {
        private readonly IUserSettingsService userSettingsService;

        public SettingsFileType(IUserSettingsService userSettingsService)
        {
            this.userSettingsService = userSettingsService ?? throw new ArgumentNullException(nameof(userSettingsService));
        }

        public override string Name => "Settings";
        public override List<string> FileExtensions { get; } = [];
        public override List<string> FileMimeTypes { get; } = [];
        public override bool SupportsFiles => false;

        public override bool CanSave(FileViewModel file) => userSettingsService.CanEditUserSettings;

        public override bool CanSaveAs(FileViewModel file) => false;

        public override bool ShouldConfirmClose(SettingsViewModel file) => file.HasChanges;

        public override async Task SaveToFile(SettingsViewModel file, string filename, ProgressReportToken? progressReportToken = null)
        {
            await userSettingsService.SaveUserSettingsAsync(file.ToOptions()).ConfigureAwait(false);
            file.MarkSaved();
        }
    }
}
