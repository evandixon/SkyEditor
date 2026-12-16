namespace SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands
{
    /// <summary>
    /// A simple command without any parameters.
    /// </summary>
    public class NoParamCommand : RawCommand
    {
        public override string ToString()
        {
            if (IsEoS)
            {
                return CommandID switch
                {
                    0 => "NOP",
                    0x21 => "BgmStop",
                    0x26 => "Bgm2Stop",
                    0x6F => "DigAnim",
                    0x70 => "EndScript",
                    0x82 => "ReturnCommand",
                    0x96 => "PauseScript",
                    0xA2 => "DeletePicSpeak",
                    0x128 => "SoundStop",
                    0x149 => "SwitchParam",
                    0x158 => "ActRaiseHand",
                    0x15E => "NoRep",
                    0x171 => "MapWaitAnim",
                    0x175 => "MapArrowClear",
                    0x177 => "MapLabelClear",
                    _ => base.ToString()
                };
            }
            else
            {
                return CommandID switch
                {
                    0 => "NOP",
                    0x1D => "BgmStop",
                    0x22 => "Bgm2Stop",
                    0x62 => "DigAnim",
                    0x63 => "EndScript",
                    0x74 => "ReturnCommand",
                    0x84 => "PauseScript",
                    0x90 => "DeletePicSpeak",
                    0xFE => "SoundStop",
                    0x11C => "SwitchParam",
                    0x12A => "ActRaiseHand",
                    0x130 => "NoRep",
                    0x142 => "MapWaitAnim",
                    0x146 => "MapArrowClear",
                    0x148 => "MapLabelClear",
                    _ => base.ToString()
                };
            }
        }
    }
}
