using System.Linq;
using SmartDrums.Workout.Chart;
using UnityEngine;

public class ChartLoader : MonoBehaviour
{
    [SerializeField] private TextAsset chartJson;
    
    public NoteData[] LoadedNotes { get; private set; }

    private void Awake()
    {
        if (chartJson == null)
        {
            Debug.LogError("Chart JSON is NULL!");
            return;
        }

        // Wrap manual porque Unity no soporta array root
        string wrappedJson = "{ \"notes\": " + chartJson.text + "}";

        var wrapper = JsonUtility.FromJson<NotesWrapper>(wrappedJson);

        LoadedNotes = wrapper.notes;

        Debug.Log($"[ChartLoader] Total Notes: {LoadedNotes.Length}");
    }
}
