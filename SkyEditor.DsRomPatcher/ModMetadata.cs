namespace SkyEditor.DsRomPatcher
{
    public class ModMetadata
    {
        public List<string> ToAdd { get; set; } = [];
        public List<string> ToDelete { get; set; } = [];
        public Dictionary<string, string> ToRename { get; set; } = [];
        public List<string> ToUpdate { get; set; } = [];

        /// <summary>
        /// Unique identifier for the mod
        /// </summary>
        public string? ID { get; set; }
        public string? Name { get; set; }
        public string? Version { get; set; }
        public string? Author { get; set; }
        public string? Description { get; set; }
        public List<string> DependenciesBefore { get; set; } = [];
        public List<string> DependenciesAfter { get; set; } = [];
        public string? UpdateUrl { get; set; }
        public string? Filename { get; set; }
        public List<string> GameCodes { get; set; } = [];

        public string? GetDescription()
        {
            if (Name != null && Description != null)
            {
                return $"Name: {Name}\nAuthor: {Author}\nDescription: {Description}";
            }
            else if (string.IsNullOrEmpty(Name))
            {
                return Path.GetFileNameWithoutExtension(Filename);
            }
            else
            {
                return Name;
            }
        }
    }
}
