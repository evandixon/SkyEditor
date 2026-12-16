namespace SkyEditor.RomEditor.ViewModels.Rtdx
{
    public sealed class RtdxListItem<T>(string displayName, T value)
    {
        public string DisplayName { get; } = displayName;
        public T Value { get; } = value;

        public override string ToString() => DisplayName;
    }
}
