using TMPro;
using UnityEngine;

public class WorkoutTimer : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    
    public void SetTime(float time)
    {
        int min = Mathf.FloorToInt(time / 60);
        int sec = Mathf.FloorToInt(time % 60);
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
