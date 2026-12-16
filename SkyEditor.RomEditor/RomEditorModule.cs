using SkyEditor.Core;
using SkyEditor.Core.FileTypes;
using SkyEditor.Core.MenuItems;
using SkyEditor.RomEditor.FileTypes.Ctr;
using SkyEditor.RomEditor.FileTypes.Explorers;
using SkyEditor.RomEditor.FileTypes.Gti;
using SkyEditor.RomEditor.FileTypes.Nds;
using SkyEditor.RomEditor.FileTypes.Psmd;
using SkyEditor.RomEditor.FileTypes.Rescue;
using SkyEditor.RomEditor.FileTypes.Rtdx;
using SkyEditor.RomEditor.MenuItems;

namespace SkyEditor.RomEditor
{
    public class RomEditorModule : SkyEditorModule
    {
        public override IEnumerable<IFileType> FileTypes { get; } =
        [
            // Nds
            new NdsRomFileType(),

            // Explorers
            new ExplorersSkyRomFileType(),
            new ItemPFileType(),
            new ItemSPFileType(),
            new LanguageStringFileType(),
            new MappaFileType(),
            new MonsterMDFileType(),
            new Overlay13FileType(),
            new TableDatItemListFileType(),
            new WazaPFileType(),
            new SsbFileType(),
            new BgpFileType(),

            // Rescue
            new BlueNorthAmericanArm9BinFileType(),
            new SBinFileType(),

            // Ctr
            new ThreeDsRomFileType(),

            // Gti
            new ActorDataInfoGtiFileType(),
            new CodeBinGtiUSFileType(),

            // Psmd
            new PsmdRomFileType(),
            new FarcFileType(),
            new FarcFat5FileType(),
            new BGRSFileType(),
            new PokemonGraphicsDatabaseFileType(),
            new SAJDFileType(),
            new CteImageFileType(),
            new MessageBinFileType(),
            new MessageBinDebugFileType(),
            new FixedPokemonFileType(),
            new ActorDataInfoFileType(),
            new ActDataInfoFileType(),
            new ActHitCountTableDataInfoFileType(),
            new ActXlWazaFileType(),
            new DatabaseBinFileType(),
            new DungeonDataInfoFileType(),
            new ExperienceFileType(),
            new FlowDataFileType(),
            new ItemDataInfoFileType(),
            new JukeboxBinFileType(),
            new WazaDataInfoFileType(),
            new PokemonDataInfoFileType(),
            new PokemonFormDatabaseFileType(),

            // Rtdx
            new RtdxRomFileType()
        ];

        public override IEnumerable<IEditorMenuItem> MenuItems { get; } =
        [
            new ExtractRomMenuItem()
        ];
    }
}
