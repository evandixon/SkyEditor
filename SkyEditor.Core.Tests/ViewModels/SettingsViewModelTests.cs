using AwesomeAssertions;
using Mimeo.DynamicUI;
using SkyEditor.Core;
using SkyEditor.Core.ViewModels;
using Xunit;

namespace SkyEditor.Core.Tests.ViewModels
{
    public class SettingsViewModelTests
    {
        [Fact]
        public void Constructor_InitializesThemeAndDeveloperModeFromOptions()
        {
            var options = new SkyEditorOptions
            {
                DeveloperMode = true,
                Theme = ThemeMode.Dark
            };

            var viewModel = new SettingsViewModel(options);

            viewModel.DeveloperMode.Should().BeTrue();
            viewModel.Theme.Should().Be(ThemeMode.Dark);
            viewModel.ThemeSelection.Should().Be(nameof(ThemeMode.Dark));
            viewModel.HasChanges.Should().BeFalse();
        }

        [Fact]
        public void ThemeSelection_UpdatesThemeAndTracksChanges()
        {
            var viewModel = new SettingsViewModel(new SkyEditorOptions());

            viewModel.Theme.Should().Be(ThemeMode.SystemDefault);
            viewModel.HasChanges.Should().BeFalse();

            viewModel.ThemeSelection = nameof(ThemeMode.Light);

            viewModel.Theme.Should().Be(ThemeMode.Light);
            viewModel.HasChanges.Should().BeTrue();

            var exported = viewModel.ToOptions();
            exported.Theme.Should().Be(ThemeMode.Light);

            viewModel.MarkSaved();
            viewModel.HasChanges.Should().BeFalse();
        }

        [Fact]
        public void GetEditFormFields_IncludesThemeToggleWithExpectedOptions()
        {
            var viewModel = new SettingsViewModel(new SkyEditorOptions());

            var fields = viewModel.GetEditForm();

            fields.Should().ContainKey(nameof(SettingsViewModel.ThemeSelection));
            var themeField = fields[nameof(SettingsViewModel.ThemeSelection)]
                .Should().BeOfType<SingleSelectFormFieldDefinition>().Subject;
            themeField.Orientation.Should().Be(SingleSelectFormFieldDefinition.OrientationValue.Horizontal);
            themeField.Items.Should().NotBeNull();
            themeField.Items!.Select(i => (i.Name, i.Value)).Should().Equal(
                ("System Default", nameof(ThemeMode.SystemDefault)),
                ("Light", nameof(ThemeMode.Light)),
                ("Dark", nameof(ThemeMode.Dark)));
        }
    }
}
