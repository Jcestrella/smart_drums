using System;

namespace SmartDrums.Workout.Chart
{
    [Serializable]
    public class NoteData
    {
        public float time;
        public string pad;
    }
    
    [Serializable]
    public class NotesWrapper
    {
        public NoteData[] notes;
    }
}