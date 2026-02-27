using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;

namespace SmartDrums.Workout.Midi
{
    public class MidiChartLoader : MonoBehaviour
    {
        [SerializeField] private string midiFileName = "seven-nation-army.mid";

        public List<MidiNoteData> LoadedNotes { get; private set; }

        private void Awake()
        {
            LoadMidiFromResources();
        }

        private void LoadMidiFromResources()
        {
            // Expect file at Assets/Resources/Midi/seven-nation-army.mid
            string resourcePath = "Midi/" + System.IO.Path.GetFileNameWithoutExtension(midiFileName);

            TextAsset midiAsset = Resources.Load<TextAsset>(resourcePath);

            if (midiAsset == null)
            {
                Debug.LogError("MIDI not found in Resources at: " + resourcePath);
                return;
            }

            using (var stream = new System.IO.MemoryStream(midiAsset.bytes))
            {
                var midi = MidiFile.Read(stream);
                ProcessMidi(midi);
            }
        }

        private void ProcessMidi(MidiFile midi)
        {
            Debug.Log("Tracks count: " + midi.GetTrackChunks().Count());

            var tempoMap = midi.GetTempoMap();
            var notes = midi.GetNotes();

            LoadedNotes = new List<MidiNoteData>();

            foreach (var note in notes)
            {
                var metricTime = TimeConverter.ConvertTo<MetricTimeSpan>(note.Time, tempoMap);

                double seconds =
                    metricTime.Minutes * 60 +
                    metricTime.Seconds +
                    metricTime.Milliseconds / 1000.0;

                LoadedNotes.Add(new MidiNoteData
                {
                    time = seconds,
                    midiNote = note.NoteNumber,
                    velocity = note.Velocity,
                    channel = note.Channel
                });
            }

            LoadedNotes = LoadedNotes
                .OrderBy(n => n.time)
                .ToList();

            Debug.Log($"[MidiChartLoader] Total Notes: {LoadedNotes.Count}");
        }
    }

    public class MidiNoteData
    {
        public double time;
        public int midiNote;
        public int velocity;
        public int channel;
    }
}