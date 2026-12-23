using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Mimeo.DynamicUI;

namespace SkyEditor.Core.ViewModels
{
    public class SettingsViewModel : ViewModel
    {
        private static readonly List<ListItem> ThemeOptions =
        [
            new("System Default", nameof(ThemeMode.SystemDefault)),
            new("Light", nameof(ThemeMode.Light)),
            new("Dark", nameof(ThemeMode.Dark)),
        ];

        private bool savedDeveloperMode;
        private ThemeMode savedTheme;

        public SettingsViewModel(SkyEditorOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            savedDeveloperMode = options.DeveloperMode;
            DeveloperMode = options.DeveloperMode;
            savedTheme = options.Theme;
            Theme = options.Theme;
        }

        [Display(
            Name = "Theme",
            Description = "Controls whether the application uses the system theme, light mode, or dark mode.")]
        public string ThemeSelection
        {
            get => Theme.ToString();
            set
            {
                if (Enum.TryParse<ThemeMode>(value, out var parsed) && Theme != parsed)
                {
                    Theme = parsed;
                    RaisePropertyChanged(nameof(ThemeSelection));
                    RaisePropertyChanged(nameof(Theme));
                }
            }
        }

        public ThemeMode Theme { get; set; }

        [Display(
            Name = "Developer Mode",
            Description = "Enables experimental editors, tabs, and tools. Changes will not take effect until the application is restarted.")]
        public bool DeveloperMode { get; set; }

        public bool HasChanges => DeveloperMode != savedDeveloperMode || Theme != savedTheme;

        public void MarkSaved()
        {
            savedDeveloperMode = DeveloperMode;
            savedTheme = Theme;
        }

        public SkyEditorOptions ToOptions()
        {
            return new SkyEditorOptions
            {
                DeveloperMode = DeveloperMode,
                Theme = Theme
            };
        }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new SingleSelectFormFieldDefinition(
                () => ThemeSelection,
                ThemeOptions,
                SingleSelectFormFieldDefinition.OrientationValue.Horizontal);
            yield return FormField(() => DeveloperMode);
        }
    }
}
