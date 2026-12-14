using SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes;
using SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands;
using System.Reflection;

namespace SkyEditor.RomEditor.Domain.Explorers.Script
{
    public partial class Ssb
    {
        public class CommandInfo
        {
            public bool IsSky { get; set; }
            public ushort CommandID { get; set; }
            public ushort ParameterCount { get; set; }
            public TypeInfo CommandType { get; set; } = typeof(RawCommand).GetTypeInfo();

            public CommandInfo()
            {
            }

            public CommandInfo(bool isSky, ushort commandId, ushort parameterCount, Type commandType)
            {
                IsSky = isSky;
                CommandID = commandId;
                ParameterCount = parameterCount;
                CommandType = commandType.GetTypeInfo();
            }
        }

        public List<CommandInfo> CurrentCommandInfo { get; set; }

        private static List<CommandInfo> GetSkyCommandInfo()
        {
            return new List<CommandInfo>
            {
                new(true, 0x0, 0, typeof(NoParamCommand)),
                new(true, 0x1, 1, typeof(RawCommand)),
                new(true, 0x2, 1, typeof(RawCommand)),
                new(true, 0x3, 2, typeof(RawCommand)),
                new(true, 0x4, 2, typeof(RawCommand)),
                new(true, 0x5, 2, typeof(RawCommand)),
                new(true, 0x6, 6, typeof(RawCommand)),
                new(true, 0x7, 2, typeof(RawCommand)),
                new(true, 0x8, 2, typeof(RawCommand)),
                new(true, 0x9, 1, typeof(LoadBottomPic)),
                new(true, 0xA, 0, typeof(NoParamCommand)),
                new(true, 0xB, 2, typeof(RawCommand)),
                new(true, 0xC, 2, typeof(RawCommand)),
                new(true, 0xD, 2, typeof(RawCommand)),
                new(true, 0xE, 1, typeof(RawCommand)),
                new(true, 0xF, 1, typeof(RawCommand)),
                new(true, 0x10, 2, typeof(RawCommand)),
                new(true, 0x11, 2, typeof(RawCommand)),
                new(true, 0x12, 1, typeof(RawCommand)),
                new(true, 0x13, 2, typeof(RawCommand)),
                new(true, 0x14, 2, typeof(RawCommand)),
                new(true, 0x15, 2, typeof(RawCommand)),
                new(true, 0x16, 2, typeof(RawCommand)),
                new(true, 0x17, 1, typeof(LoadTopPic)),
                new(true, 0x18, 1, typeof(LoadTopPic)),
                new(true, 0x19, 3, typeof(RawCommand)),
                new(true, 0x1A, 1, typeof(RawCommand)),
                new(true, 0x1B, 1, typeof(RawCommand)),
                new(true, 0x1C, 2, typeof(RawCommand)),
                new(true, 0x1D, 2, typeof(RawCommand)),
                new(true, 0x1E, 1, typeof(RawCommand)),
                new(true, 0x1F, 1, typeof(RawCommand)),
                new(true, 0x20, 3, typeof(RawCommand)),
                new(true, 0x21, 0, typeof(NoParamCommand)),
                new(true, 0x22, 2, typeof(RawCommand)),
                new(true, 0x23, 1, typeof(RawCommand)),
                new(true, 0x24, 1, typeof(RawCommand)),
                new(true, 0x25, 3, typeof(BgmFadeIn)),
                new(true, 0x26, 0, typeof(NoParamCommand)),
                new(true, 0x27, 2, typeof(RawCommand)),
                new(true, 0x28, 3, typeof(RawCommand)),
                new(true, 0x29, 3, typeof(RawCommand)),
                new(true, 0x2A, 2, typeof(RawCommand)),
                new(true, 0x2B, 2, typeof(RawCommand)),
                new(true, 0x2C, 2, typeof(RawCommand)),
                new(true, 0x2D, 3, typeof(RawCommand)),
                new(true, 0x2E, 4, typeof(RawCommand)),
                new(true, 0x2F, 4, typeof(RawCommand)),
                new(true, 0x30, 4, typeof(RawCommand)),
                new(true, 0x31, 4, typeof(RawCommand)),
                new(true, 0x32, 4, typeof(RawCommand)),
                new(true, 0x33, 4, typeof(RawCommand)),
                new(true, 0x34, 4, typeof(RawCommand)),
                new(true, 0x35, 4, typeof(RawCommand)),
                new(true, 0x36, 2, typeof(RawCommand)),
                new(true, 0x37, 1, typeof(RawCommand)),
                new(true, 0x38, 1, typeof(RawCommand)),
                new(true, 0x39, 1, typeof(RawCommand)),
                new(true, 0x3A, 1, typeof(RawCommand)),
                new(true, 0x3B, 1, typeof(RawCommand)),
                new(true, 0x3C, 0, typeof(NoParamCommand)),
                new(true, 0x3D, 5, typeof(RawCommand)),
                new(true, 0x3E, 1, typeof(RawCommand)),
                new(true, 0x3F, 1, typeof(RawCommand)),
                new(true, 0x40, 1, typeof(RawCommand)),
                new(true, 0x41, 0, typeof(NoParamCommand)),
                new(true, 0x42, 5, typeof(RawCommand)),
                new(true, 0x43, 1, typeof(RawCommand)),
                new(true, 0x44, 1, typeof(RawCommand)),
                new(true, 0x45, 1, typeof(RawCommand)),
                new(true, 0x46, 0, typeof(NoParamCommand)),
                new(true, 0x47, 5, typeof(RawCommand)),
                new(true, 0x48, 0, typeof(NoParamCommand)),
                new(true, 0x49, 3, typeof(RawCommand)),
                new(true, 0x4A, 0, typeof(NoParamCommand)),
                new(true, 0x4B, 0, typeof(NoParamCommand)),
                new(true, 0x4C, 4, typeof(RawCommand)),
                new(true, 0x4D, 1, typeof(RawCommand)),
                new(true, 0x4E, 1, typeof(RawCommand)),
                new(true, 0x4F, 1, typeof(RawCommand)),
                new(true, 0x50, 0, typeof(NoParamCommand)),
                new(true, 0x51, 5, typeof(RawCommand)),
                new(true, 0x52, 1, typeof(RawCommand)),
                new(true, 0x53, 1, typeof(RawCommand)),
                new(true, 0x54, 1, typeof(RawCommand)),
                new(true, 0x55, 0, typeof(NoParamCommand)),
                new(true, 0x56, 5, typeof(RawCommand)),
                new(true, 0x57, 1, typeof(RawCommand)),
                new(true, 0x58, 1, typeof(RawCommand)),
                new(true, 0x59, 1, typeof(RawCommand)),
                new(true, 0x5A, 0, typeof(NoParamCommand)),
                new(true, 0x5B, 5, typeof(RawCommand)),
                new(true, 0x5C, 0, typeof(RawCommand)),
                new(true, 0x5D, 3, typeof(RawCommand)),
                new(true, 0x5E, 0, typeof(NoParamCommand)),
                new(true, 0x5F, 0, typeof(NoParamCommand)),
                new(true, 0x60, 4, typeof(ImagePos)),
                new(true, 0x61, 0, typeof(NoParamCommand)),
                new(true, 0x62, 1, typeof(RawCommand)),
                new(true, 0x63, 2, typeof(RawCommand)),
                new(true, 0x64, 2, typeof(RawCommand)),
                new(true, 0x65, 2, typeof(RawCommand)),
                new(true, 0x66, 3, typeof(RawCommand)),
                new(true, 0x67, 2, typeof(CaseText)),
                new(true, 0x68, 3, typeof(RawCommand)),
                new(true, 0x69, 3, typeof(RawCommand)),
                new(true, 0x6A, 1, typeof(RawCommand)),
                new(true, 0x6B, 1, typeof(RawCommand)),
                new(true, 0x6C, 2, typeof(RawCommand)),
                new(true, 0x6D, 2, typeof(RawCommand)),
                new(true, 0x6E, 1, typeof(CaseTextDefault)),
                new(true, 0x6F, 0, typeof(NoParamCommand)),
                new(true, 0x70, 0, typeof(NoParamCommand)),
                new(true, 0x71, 0, typeof(NoParamCommand)),
                new(true, 0x72, 1, typeof(RawCommand)),
                new(true, 0x73, 2, typeof(RawCommand)),
                new(true, 0x74, 3, typeof(RawCommand)),
                new(true, 0x75, 3, typeof(RawCommand)),
                new(true, 0x76, 3, typeof(RawCommand)),
                new(true, 0x77, 1, typeof(RawCommand)),
                new(true, 0x78, 1, typeof(RawCommand)),
                new(true, 0x79, 2, typeof(RawCommand)),
                new(true, 0x7A, 0, typeof(NoParamCommand)),
                new(true, 0x7B, 1, typeof(RawCommand)),
                new(true, 0x7C, 1, typeof(RawCommand)),
                new(true, 0x7D, 2, typeof(RawCommand)),
                new(true, 0x7E, 2, typeof(RawCommand)),
                new(true, 0x7F, 2, typeof(RawCommand)),
                new(true, 0x80, 3, typeof(RawCommand)),
                new(true, 0x81, 0, typeof(NoParamCommand)),
                new(true, 0x82, 0, typeof(NoParamCommand)),
                new(true, 0x83, 2, typeof(RawCommand)),
                new(true, 0x84, 3, typeof(RawCommand)),
                new(true, 0x85, 2, typeof(RawCommand)),
                new(true, 0x86, 2, typeof(RawCommand)),
                new(true, 0x87, 1, typeof(GotoCommandRaw)),
                new(true, 0x88, 1, typeof(RawCommand)),
                new(true, 0x89, 1, typeof(RawCommand)),
                new(true, 0x8A, 1, typeof(RawCommand)),
                new(true, 0x8B, 1, typeof(RawCommand)),
                new(true, 0x8C, 2, typeof(RawCommand)),
                new(true, 0x8D, 2, typeof(RawCommand)),
                new(true, 0x8E, 2, typeof(RawCommand)),
                new(true, 0x8F, 3, typeof(RawCommand)),
                new(true, 0x90, 1, typeof(RawCommand)),
                new(true, 0x91, 2, typeof(RawCommand)),
                new(true, 0x92, 2, typeof(RawCommand)),
                new(true, 0x93, 1, typeof(RawCommand)),
                new(true, 0x94, 1, typeof(RawCommand)),
                new(true, 0x95, 0, typeof(NoParamCommand)),
                new(true, 0x96, 0, typeof(NoParamCommand)),
                new(true, 0x97, 0, typeof(NoParamCommand)),
                new(true, 0x98, 1, typeof(RawCommand)),
                new(true, 0x99, 2, typeof(RawCommand)),
                new(true, 0x9A, 1, typeof(RawCommand)),
                new(true, 0x9B, 0, typeof(NoParamCommand)),
                new(true, 0x9C, 1, typeof(RawCommand)),
                new(true, 0x9D, 1, typeof(RawCommand)),
                new(true, 0x9E, 1, typeof(MonologueCommand)),
                new(true, 0x9F, 2, typeof(RawCommand)),
                new(true, 0xA0, 1, typeof(RawCommand)),
                new(true, 0xA1, 0, typeof(NoParamCommand)),
                new(true, 0xA2, 0, typeof(NoParamCommand)),
                new(true, 0xA3, 1, typeof(RawCommand)),
                new(true, 0xA4, 3, typeof(RawCommand)),
                new(true, 0xA5, 3, typeof(RawCommand)),
                new(true, 0xA6, 3, typeof(RawCommand)),
                new(true, 0xA7, 1, typeof(RawCommand)),
                new(true, 0xA8, 2, typeof(RawCommand)),
                new(true, 0xA9, 1, typeof(RawCommand)),
                new(true, 0xAA, 2, typeof(RawCommand)),
                new(true, 0xAB, 3, typeof(RawCommand)),
                new(true, 0xAC, 1, typeof(SwitchTalk)),
                new(true, 0xAD, 1, typeof(SwitchTalk)),
                new(true, 0xAE, 1, typeof(RawCommand)),
                new(true, 0xAF, 3, typeof(RawCommand)),
                new(true, 0xB0, 2, typeof(RawCommand)),
                new(true, 0xB1, 0, typeof(NoParamCommand)),
                new(true, 0xB2, 5, typeof(RawCommand)),
                new(true, 0xB3, 0, typeof(NoParamCommand)),
                new(true, 0xB4, 3, typeof(RawCommand)),
                new(true, 0xB5, 3, typeof(RawCommand)),
                new(true, 0xB6, 3, typeof(RawCommand)),
                new(true, 0xB7, 2, typeof(RawCommand)),
                new(true, 0xB8, 0, typeof(NoParamCommand)),
                new(true, 0xB9, 5, typeof(RawCommand)),
                new(true, 0xBA, 0, typeof(NoParamCommand)),
                new(true, 0xBB, 3, typeof(RawCommand)),
                new(true, 0xBC, 3, typeof(RawCommand)),
                new(true, 0xBD, 3, typeof(RawCommand)),
                new(true, 0xBE, 2, typeof(RawCommand)),
                new(true, 0xBF, 3, typeof(RawCommand)),
                new(true, 0xC0, 2, typeof(RawCommand)),
                new(true, 0xC1, 3, typeof(RawCommand)),
                new(true, 0xC2, 10, typeof(RawCommand)),
                new(true, 0xC3, 5, typeof(RawCommand)),
                new(true, 0xC4, 6, typeof(RawCommand)),
                new(true, 0xC5, 0, typeof(NoParamCommand)),
                new(true, 0xC6, 3, typeof(RawCommand)),
                new(true, 0xC7, 3, typeof(RawCommand)),
                new(true, 0xC8, 3, typeof(RawCommand)),
                new(true, 0xC9, 1, typeof(RawCommand)),
                new(true, 0xCA, 1, typeof(RawCommand)),
                new(true, 0xCB, 1, typeof(RawCommand)),
                new(true, 0xCC, 3, typeof(RawCommand)),
                new(true, 0xCD, 4, typeof(RawCommand)),
                new(true, 0xCE, 4, typeof(RawCommand)),
                new(true, 0xCF, 1, typeof(RawCommand)),
                new(true, 0xD0, 1, typeof(RawCommand)),
                new(true, 0xD1, 1, typeof(RawCommand)),
                new(true, 0xD2, 1, typeof(RawCommand)),
                new(true, 0xD3, 1, typeof(RawCommand)),
                new(true, 0xD4, 1, typeof(RawCommand)),
                new(true, 0xD5, 0, typeof(NoParamCommand)),
                new(true, 0xD6, 1, typeof(RawCommand)),
                new(true, 0xD7, 4, typeof(RawCommand)),
                new(true, 0xD8, 4, typeof(RawCommand)),
                new(true, 0xD9, 2, typeof(RawCommand)),
                new(true, 0xDA, 2, typeof(RawCommand)),
                new(true, 0xDB, 2, typeof(RawCommand)),
                new(true, 0xDC, 2, typeof(RawCommand)),
                new(true, 0xDD, 8, typeof(RawCommand)),
                new(true, 0xDE, 6, typeof(RawCommand)),
                new(true, 0xDF, 6, typeof(RawCommand)),
                new(true, 0xE0, 4, typeof(RawCommand)),
                new(true, 0xE1, 4, typeof(RawCommand)),
                new(true, 0xE2, 2, typeof(RawCommand)),
                new(true, 0xE3, 2, typeof(RawCommand)),
                new(true, 0xE4, 2, typeof(RawCommand)),
                new(true, 0xE5, 2, typeof(RawCommand)),
                new(true, 0xE6, 4, typeof(RawCommand)),
                new(true, 0xE7, 4, typeof(RawCommand)),
                new(true, 0xE8, 2, typeof(FadeTopBg)),
                new(true, 0xE9, 2, typeof(RawCommand)),
                new(true, 0xEA, 2, typeof(FadeTopBg)),
                new(true, 0xEB, 2, typeof(RawCommand)),
                new(true, 0xEC, 8, typeof(RawCommand)),
                new(true, 0xED, 6, typeof(RawCommand)),
                new(true, 0xEE, 6, typeof(RawCommand)),
                new(true, 0xEF, 4, typeof(RawCommand)),
                new(true, 0xF0, 4, typeof(RawCommand)),
                new(true, 0xF1, 2, typeof(RawCommand)),
                new(true, 0xF2, 2, typeof(RawCommand)),
                new(true, 0xF3, 2, typeof(RawCommand)),
                new(true, 0xF4, 2, typeof(RawCommand)),
                new(true, 0xF5, 3, typeof(RawCommand)),
                new(true, 0xF6, 3, typeof(RawCommand)),
                new(true, 0xF7, 2, typeof(RawCommand)),
                new(true, 0xF8, 1, typeof(RawCommand)),
                new(true, 0xF9, 3, typeof(RawCommand)),
                new(true, 0xFA, 2, typeof(RawCommand)),
                new(true, 0xFB, 2, typeof(RawCommand)),
                new(true, 0xFC, 1, typeof(RawCommand)),
                new(true, 0xFD, 1, typeof(RawCommand)),
                new(true, 0xFE, 1, typeof(RawCommand)),
                new(true, 0xFF, 2, typeof(RawCommand)),
                new(true, 0x100, 1, typeof(RawCommand)),
                new(true, 0x101, 2, typeof(RawCommand)),
                new(true, 0x102, 2, typeof(RawCommand)),
                new(true, 0x103, 1, typeof(RawCommand)),
                new(true, 0x104, 1, typeof(RawCommand)),
                new(true, 0x105, 1, typeof(RawCommand)),
                new(true, 0x106, 6, typeof(RawCommand)),
                new(true, 0x107, 1, typeof(RawCommand)),
                new(true, 0x108, 2, typeof(RawCommand)),
                new(true, 0x109, 0, typeof(NoParamCommand)),
                new(true, 0x10A, 1, typeof(RawCommand)),
                new(true, 0x10B, 4, typeof(RawCommand)),
                new(true, 0x10C, 2, typeof(RawCommand)),
                new(true, 0x10D, 2, typeof(RawCommand)),
                new(true, 0x10E, 1, typeof(RawCommand)),
                new(true, 0x10F, 3, typeof(RawCommand)),
                new(true, 0x110, 3, typeof(RawCommand)),
                new(true, 0x111, 2, typeof(RawCommand)),
                new(true, 0x112, 0, typeof(NoParamCommand)),
                new(true, 0x113, 5, typeof(RawCommand)),
                new(true, 0x114, 0, typeof(NoParamCommand)),
                new(true, 0x115, 3, typeof(RawCommand)),
                new(true, 0x116, 3, typeof(RawCommand)),
                new(true, 0x117, 3, typeof(RawCommand)),
                new(true, 0x118, 2, typeof(RawCommand)),
                new(true, 0x119, 0, typeof(NoParamCommand)),
                new(true, 0x11A, 5, typeof(RawCommand)),
                new(true, 0x11B, 0, typeof(NoParamCommand)),
                new(true, 0x11C, 3, typeof(RawCommand)),
                new(true, 0x11D, 3, typeof(RawCommand)),
                new(true, 0x11E, 2, typeof(RawCommand)),
                new(true, 0x11F, 3, typeof(RawCommand)),
                new(true, 0x120, 2, typeof(RawCommand)),
                new(true, 0x121, 3, typeof(RawCommand)),
                new(true, 0x122, 0, typeof(NoParamCommand)),
                new(true, 0x123, 5, typeof(RawCommand)),
                new(true, 0x124, 6, typeof(RawCommand)),
                new(true, 0x125, 0, typeof(NoParamCommand)),
                new(true, 0x126, 3, typeof(RawCommand)),
                new(true, 0x127, 1, typeof(RawCommand)),
                new(true, 0x128, 0, typeof(NoParamCommand)),
                new(true, 0x129, 0, typeof(NoParamCommand)),
                new(true, 0x12A, 1, typeof(RawCommand)),
                new(true, 0x12B, 1, typeof(RawCommand)),
                new(true, 0x12C, 3, typeof(RawCommand)),
                new(true, 0x12D, 3, typeof(RawCommand)),
                new(true, 0x12E, 1, typeof(RawCommand)),
                new(true, 0x12F, 1, typeof(RawCommand)),
                new(true, 0x130, 3, typeof(RawCommand)),
                new(true, 0x131, 2, typeof(RawCommand)),
                new(true, 0x132, 2, typeof(RawCommand)),
                new(true, 0x133, 3, typeof(RawCommand)),
                new(true, 0x134, 1, typeof(RawCommand)),
                new(true, 0x135, 1, typeof(RawCommand)),
                new(true, 0x136, 2, typeof(RawCommand)),
                new(true, 0x137, 1, typeof(RawCommand)),
                new(true, 0x138, 1, typeof(RawCommand)),
                new(true, 0x139, 1, typeof(RawCommand)),
                new(true, 0x13A, 3, typeof(RawCommand)),
                new(true, 0x13B, 1, typeof(RawCommand)),
                new(true, 0x13C, 1, typeof(RawCommand)),
                new(true, 0x13D, 1, typeof(RawCommand)),
                new(true, 0x13E, 3, typeof(RawCommand)),
                new(true, 0x13F, 1, typeof(RawCommand)),
                new(true, 0x140, 1, typeof(RawCommand)),
                new(true, 0x141, 1, typeof(RawCommand)),
                new(true, 0x142, 1, typeof(RawCommand)),
                new(true, 0x143, 4, typeof(RawCommand)),
                new(true, 0x144, 1, typeof(RawCommand)),
                new(true, 0x145, 1, typeof(RawCommand)),
                new(true, 0x146, 1, typeof(RawCommand)),
                new(true, 0x147, 1, typeof(RawCommand)),
                new(true, 0x148, 1, typeof(RawCommand)),
                new(true, 0x149, 0, typeof(NoParamCommand)),
                new(true, 0x14A, 3, typeof(RawCommand)),
                new(true, 0x14B, 3, typeof(RawCommand)),
                new(true, 0x14C, 3, typeof(RawCommand)),
                new(true, 0x14D, 3, typeof(RawCommand)),
                new(true, 0x14E, 3, typeof(RawCommand)),
                new(true, 0x14F, 8, typeof(RawCommand)),
                new(true, 0x150, 3, typeof(RawCommand)),
                new(true, 0x151, 4, typeof(RawCommand)),
                new(true, 0x152, 1, typeof(RawCommand)),
                new(true, 0x153, 2, typeof(RawCommand)),
                new(true, 0x154, 2, typeof(RawCommand)),
                new(true, 0x155, 5, typeof(RawCommand)),
                new(true, 0x156, 1, typeof(RawCommand)),
                new(true, 0x157, 1, typeof(Delay)),
                new(true, 0x158, 0, typeof(NoParamCommand)),
                new(true, 0x159, 0, typeof(NoParamCommand)),
                new(true, 0x15A, 0, typeof(NoParamCommand)),
                new(true, 0x15B, 1, typeof(RawCommand)),
                new(true, 0x15C, 1, typeof(RawCommand)),
                new(true, 0x15D, 0, typeof(NoParamCommand)),
                new(true, 0x15E, 0, typeof(NoParamCommand)),
                new(true, 0x15F, 0, typeof(NoParamCommand)),
                new(true, 0x160, 1, typeof(RawCommand)),
                new(true, 0x161, 1, typeof(RawCommand)),
                new(true, 0x162, 1, typeof(RawCommand)),
                new(true, 0x163, 0, typeof(NoParamCommand)),
                new(true, 0x164, 2, typeof(RawCommand)),
                new(true, 0x165, 2, typeof(RawCommand)),
                new(true, 0x166, 2, typeof(RawCommand)),
                new(true, 0x167, 1, typeof(RawCommand)),
                new(true, 0x168, 1, typeof(RawCommand)),
                new(true, 0x169, 0, typeof(NoParamCommand)),
                new(true, 0x16A, 0, typeof(NoParamCommand)),
                new(true, 0x16B, 2, typeof(RawCommand)),
                new(true, 0x16C, 0, typeof(NoParamCommand)),
                new(true, 0x16D, 0, typeof(NoParamCommand)),
                new(true, 0x16E, 0, typeof(NoParamCommand)),
                new(true, 0x16F, 1, typeof(RawCommand)),
                new(true, 0x170, 0, typeof(NoParamCommand)),
                new(true, 0x171, 0, typeof(NoParamCommand)),
                new(true, 0x172, 0, typeof(NoParamCommand)),
                new(true, 0x173, 1, typeof(RawCommand)),
                new(true, 0x174, 1, typeof(RawCommand)),
                new(true, 0x175, 0, typeof(NoParamCommand)),
                new(true, 0x176, 1, typeof(RawCommand)),
                new(true, 0x177, 0, typeof(NoParamCommand)),
                new(true, 0x178, 1, typeof(RawCommand)),
                new(true, 0x179, 1, typeof(RawCommand)),
                new(true, 0x17A, 1, typeof(RawCommand)),
                new(true, 0x17B, 1, typeof(RawCommand)),
                new(true, 0x17C, 1, typeof(RawCommand)),
                new(true, 0x17D, 1, typeof(RawCommand)),
                new(true, 0x17E, 1, typeof(RawCommand))
            };
        }

        public RawCommand CreateCommand(CommandInfo info)
        {
            var instance = (RawCommand)Activator.CreateInstance(info.CommandType.AsType())!;
            instance.CommandID = info.CommandID;
            instance.Params = Enumerable.Repeat((ushort)0, info.ParameterCount).ToList();

            foreach (var item in info.CommandType.GetProperties())
            {
                foreach (var attribute in item.GetCustomAttributes(true))
                {
                    if (attribute is CommandParameterAttribute)
                    {
                        if (item.PropertyType == typeof(StringCommandParameter))
                        {
                            item.SetValue(instance, IsMultiLang ? new MultiLangStringCommandParameter() : new StringCommandParameter());
                        }
                        else if (item.PropertyType == typeof(ConstantCommandParameter))
                        {
                            item.SetValue(instance, new ConstantCommandParameter());
                        }
                        else if (item.PropertyType == typeof(GotoTarget))
                        {
                            item.SetValue(instance, new GotoTarget());
                        }
                    }
                }
            }

            return instance;
        }

        private RawCommand CreateCommand(ushort commandId, List<ushort> cmdParams)
        {
            var commandType = CurrentCommandInfo.First(i => i.CommandID == commandId).CommandType.AsType();
            var cmd = (RawCommand)Activator.CreateInstance(commandType)!;
            cmd.CommandID = commandId;
            cmd.Params = cmdParams;
            cmd.IsEoS = true;

            foreach (var item in commandType.GetProperties())
            {
                foreach (var attribute in item.GetCustomAttributes(true))
                {
                    if (attribute is CommandParameterAttribute paramInfo)
                    {
                        if (item.PropertyType == typeof(ushort) || item.PropertyType == typeof(uint) || item.PropertyType == typeof(ulong))
                        {
                            item.SetValue(cmd, Convert.ChangeType(cmdParams[paramInfo.Index], item.PropertyType));
                        }
                        else if (item.PropertyType == typeof(short))
                        {
                            item.SetValue(cmd, unchecked((short)cmdParams[paramInfo.Index]));
                        }
                        else if (item.PropertyType == typeof(StringCommandParameter))
                        {
                            if (IsMultiLang)
                            {
                                item.SetValue(cmd, new MultiLangStringCommandParameter
                                {
                                    English = English[cmdParams[paramInfo.Index]],
                                    French = French[cmdParams[paramInfo.Index]],
                                    German = German[cmdParams[paramInfo.Index]],
                                    Italian = Italian[cmdParams[paramInfo.Index]],
                                    Spanish = Spanish[cmdParams[paramInfo.Index]]
                                });
                            }
                            else
                            {
                                item.SetValue(cmd, new StringCommandParameter
                                {
                                    English = English[cmdParams[paramInfo.Index]]
                                });
                            }
                            UnreferencedStringIndexes.Remove(cmdParams[paramInfo.Index]);
                        }
                        else if (item.PropertyType == typeof(ConstantCommandParameter))
                        {
                            item.SetValue(cmd, new ConstantCommandParameter
                            {
                                Constant = Constants[cmdParams[paramInfo.Index]]
                            });
                            UnreferencedConstantIndexes.Remove(cmdParams[paramInfo.Index]);
                        }
                        else if (item.PropertyType == typeof(GotoTarget))
                        {
                            if (!GotoTargetCommands.Contains(cmd))
                            {
                                GotoTargetCommands.Add(cmd);
                            }
                        }
                        else
                        {
                            throw new InvalidCastException("Invalid CommandParameter property type.");
                        }
                    }
                }
            }

            return cmd;
        }

        private byte[] GetCommandBytes(RawCommand command)
        {
            var commandType = command.GetType();
            var cmdParams = command.Params;

            foreach (var item in commandType.GetProperties())
            {
                foreach (var attribute in item.GetCustomAttributes(true))
                {
                    if (attribute is CommandParameterAttribute paramAttr)
                    {
                        int index = paramAttr.Index;
                        if (item.PropertyType == typeof(ushort) || item.PropertyType == typeof(uint) || item.PropertyType == typeof(ulong))
                        {
                            cmdParams[index] = Convert.ToUInt16(item.GetValue(command));
                        }
                        else if (item.PropertyType == typeof(short))
                        {
                            cmdParams[index] = unchecked((ushort)(short)item.GetValue(command)!);
                        }
                        else if (item.PropertyType == typeof(StringCommandParameter))
                        {
                            var stringParam = (StringCommandParameter)item.GetValue(command)!;
                            if (AvailableStringIndexes.Count > 0)
                            {
                                int stringIndex = AvailableStringIndexes[0];
                                AvailableStringIndexes.RemoveAt(0);
                                English[stringIndex] = stringParam.English;
                                if (IsMultiLang)
                                {
                                    if (stringParam is MultiLangStringCommandParameter multi)
                                    {
                                        French[stringIndex] = multi.French;
                                        German[stringIndex] = multi.German;
                                        Italian[stringIndex] = multi.Italian;
                                        Spanish[stringIndex] = multi.Spanish;
                                    }
                                    else
                                    {
                                        French[stringIndex] = stringParam.English;
                                        German[stringIndex] = stringParam.English;
                                        Italian[stringIndex] = stringParam.English;
                                        Spanish[stringIndex] = stringParam.English;
                                    }
                                }
                                cmdParams[index] = (ushort)stringIndex;
                            }
                            else
                            {
                                English.Add(stringParam.English);
                                if (IsMultiLang)
                                {
                                    if (stringParam is MultiLangStringCommandParameter multi)
                                    {
                                        French.Add(multi.French);
                                        German.Add(multi.German);
                                        Italian.Add(multi.Italian);
                                        Spanish.Add(multi.Spanish);
                                    }
                                    else
                                    {
                                        French.Add(stringParam.English);
                                        German.Add(stringParam.English);
                                        Italian.Add(stringParam.English);
                                        Spanish.Add(stringParam.English);
                                    }
                                }
                                cmdParams[index] = (ushort)(English.Count - 1);
                            }
                        }
                        else if (item.PropertyType == typeof(ConstantCommandParameter))
                        {
                            var constParam = (ConstantCommandParameter)item.GetValue(command)!;
                            if (AvailableConstantIndexes.Count > 0)
                            {
                                int constIndex = AvailableConstantIndexes[0];
                                AvailableConstantIndexes.RemoveAt(0);
                                Constants[constIndex] = constParam.Constant;
                                cmdParams[index] = (ushort)constIndex;
                            }
                            else
                            {
                                Constants.Add(constParam.Constant);
                                cmdParams[index] = (ushort)(Constants.Count - 1);
                            }
                        }
                        else if (item.PropertyType == typeof(GotoTarget))
                        {
                            // Already updated
                        }
                        else
                        {
                            throw new InvalidCastException("Invalid CommandParameter property type.");
                        }
                    }
                }
            }

            var buffer = new List<byte>(2 + cmdParams.Count * 2);
            buffer.AddRange(BitConverter.GetBytes(command.CommandID));
            foreach (var item in cmdParams)
            {
                buffer.AddRange(BitConverter.GetBytes(item));
            }
            return buffer.ToArray();
        }
    }
}
