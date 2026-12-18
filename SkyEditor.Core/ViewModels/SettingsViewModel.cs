using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Mimeo.DynamicUI;

namespace SkyEditor.Core.ViewModels
{
    public class SettingsViewModel : ViewModel
    {
        private bool savedDeveloperMode;

        public SettingsViewModel(SkyEditorOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            savedDeveloperMode = options.DeveloperMode;
            DeveloperMode = options.DeveloperMode;
        }

        [Display(
            Name = "Developer Mode",
            Description = "Enables experimental editors, tabs, and tools. Changes will not take effect until the application is restarted.")]
        public bool DeveloperMode { get; set; }

        public bool HasChanges => DeveloperMode != savedDeveloperMode;

        public void MarkSaved()
        {
            savedDeveloperMode = DeveloperMode;
        }

        public SkyEditorOptions ToOptions()
        {
            return new SkyEditorOptions
            {
                DeveloperMode = DeveloperMode
            };
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return FormField(() => DeveloperMode);
        }
    }
}
