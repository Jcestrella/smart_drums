using System;

[Serializable]
public class WorkoutNote
{
    public double time;
    public DrumPadType pad;

    public WorkoutNote(double time, DrumPadType pad)
    {
        this.time = time;
        this.pad = pad;
    }
}