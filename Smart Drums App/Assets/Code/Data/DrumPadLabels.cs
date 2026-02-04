public static class DrumPadLabels
{
    public static string Get(DrumPadType pad)
    {
        return pad switch
        {
            DrumPadType.HiHat => "HH",
            DrumPadType.HiHatController => "HHC",
            DrumPadType.Crash => "CR",
            DrumPadType.Ride => "RD",
            DrumPadType.Snare => "SNR",
            DrumPadType.Kick => "KICK",
            DrumPadType.Tom1 => "T1",
            DrumPadType.Tom2 => "T2",
            DrumPadType.Tom3 => "T3",
            _ => pad.ToString()
        };
    }
}