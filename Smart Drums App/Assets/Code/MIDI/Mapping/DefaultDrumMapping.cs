using System.Collections.Generic;

public static class DefaultDrumMapping
{
    private static readonly Dictionary<int, DrumPadType> NoteMap =
        new Dictionary<int, DrumPadType>()
        {
            { 36, DrumPadType.Kick },
            { 38, DrumPadType.Snare },
            { 42, DrumPadType.HiHatClosed },
            { 46, DrumPadType.HiHat },
            { 49, DrumPadType.Crash },
            { 51, DrumPadType.Ride },
            { 48, DrumPadType.Tom1 },
            { 45, DrumPadType.Tom2 },
            { 43, DrumPadType.Tom3 }
        };

    public static bool TryGetPad(int note, out DrumPadType pad)
    {
        return NoteMap.TryGetValue(note, out pad);
    }
}
