using Mimeo.DynamicUI;

namespace SkyEditor.DsRomPatcher.ViewModels
{
    public class ModFileGeneralViewModel : SectionViewModel
    {
        public ModFileGeneralViewModel(ModFileViewModel parent)
        {
            Parent = parent ?? throw new ArgumentNullException(nameof(parent));
        }

        public ModFileViewModel Parent { get; }

        public override string? HeaderName => "General";

        public override bool HideFieldNames => true;

        public ModFileGeneralViewModel Self => this;

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Self, nameof(ModFileGeneralViewModel));
        }
    }

    public class ModFileFilesViewModel : SectionViewModel
    {
        public ModFileFilesViewModel(ModMetadata metadata)
        {
            ArgumentNullException.ThrowIfNull(metadata);

            UpdateTab = new ModFileListTabViewModel("Update", metadata.ToUpdate);
            AddTab = new ModFileListTabViewModel("Add", metadata.ToAdd);
            RenameTab = new ModFileRenameTabViewModel(metadata.ToRename);
            DeleteTab = new ModFileListTabViewModel("Delete", metadata.ToDelete);
            Tabs = [UpdateTab, AddTab, RenameTab, DeleteTab];
        }

        public override string? HeaderName => "Files";

        public override bool HideFieldNames => true;

        public ModFileListTabViewModel UpdateTab { get; }
        public ModFileListTabViewModel AddTab { get; }
        public ModFileRenameTabViewModel RenameTab { get; }
        public ModFileListTabViewModel DeleteTab { get; }

        public List<ViewModel> Tabs { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new TabsFieldDefinition(() => Tabs)
            {
                TabPosition = TabsFieldDefinition.TabPositionValue.Top
            };
        }
    }

    public class ModFileListTabViewModel : SectionViewModel
    {
        public ModFileListTabViewModel(string headerName, IReadOnlyList<string>? paths)
        {
            HeaderName = headerName;
            Paths = paths ?? [];
        }

        public override string? HeaderName { get; }

        public override bool HideFieldNames => true;

        public IReadOnlyList<string> Paths { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Paths, "pathtree");
        }
    }

    public record ModRenameEntry(string BeforePath, string AfterPath);

    public class ModFileRenameTabViewModel : SectionViewModel
    {
        public ModFileRenameTabViewModel(IReadOnlyDictionary<string, string>? renames)
        {
            Entries = (renames ?? new Dictionary<string, string>())
                .Select(kvp => new ModRenameEntry(kvp.Value, kvp.Key))
                .ToList();
        }

        public override string? HeaderName => "Rename";

        public override bool HideFieldNames => true;

        public IReadOnlyList<ModRenameEntry> Entries { get; }

        protected override IEnumerable<FormFieldDefinition> GetEditFormFields()
        {
            yield return new CustomFormFieldDefinition(() => Entries, "renametable");
        }
    }
}
