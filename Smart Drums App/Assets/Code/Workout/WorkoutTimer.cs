using TMPro;
using UnityEngine;

public class WorkoutTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    
    private const int SecondsInMinute = 60;
    
    public void SetTime(float time)
    {
        int min = Mathf.FloorToInt(time / SecondsInMinute);
        int sec = Mathf.FloorToInt(time % SecondsInMinute);
        label.text = $"{min:00}:{sec:00}";
    }

    public void Reset()
    {
        SetTime(0);
    }

    string Format(float t)
    {
        int min = Mathf.FloorToInt(t / 60);
        int sec = Mathf.FloorToInt(t % 60);
        return $"{min:00}:{sec:00}";
    }
}
