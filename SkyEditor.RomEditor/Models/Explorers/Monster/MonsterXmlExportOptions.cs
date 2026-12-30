namespace SkyEditor.RomEditor.Models.Explorers.Monster
{
    public sealed class MonsterXmlExportOptions
    {
        public bool IncludeNames { get; set; } = true;
        public bool IncludeStatGrowth { get; set; } = true;
        public bool IncludeMovesetEos { get; set; } = true;
        public bool IncludeMovesetEotEod { get; set; } = true;
        public bool IncludePortraits { get; set; } = true;
    }
}
