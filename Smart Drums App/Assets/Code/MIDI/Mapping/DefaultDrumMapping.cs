using System.Collections.Generic;

public static class DefaultDrumMapping
{
    private static readonly Dictionary<int, DrumPadType> NoteMap =
        new Dictionary<int, DrumPadType>()
        {
            // Kick
            { 35, DrumPadType.Kick },
            { 36, DrumPadType.Kick },

            // Snare
            { 38, DrumPadType.Snare },
            { 40, DrumPadType.Snare },

            // HiHat strike
            { 42, DrumPadType.HiHat },
            { 46, DrumPadType.HiHat },

            // HiHat pedal
            { 44, DrumPadType.HiHatControl },

            // Crash
            { 49, DrumPadType.Crash },
            { 57, DrumPadType.Crash },

            // Ride
            { 51, DrumPadType.Ride },
            { 59, DrumPadType.Ride },

            // Toms
            { 48, DrumPadType.Tom1 },
            { 50, DrumPadType.Tom1 },
            { 45, DrumPadType.Tom2 },
            { 47, DrumPadType.Tom2 },
            { 43, DrumPadType.Tom3 },
            { 41, DrumPadType.Tom3 }
        };

    public static bool TryGetPad(int note, out DrumPadType pad)
    {
        return NoteMap.TryGetValue(note, out pad);
    }
}
