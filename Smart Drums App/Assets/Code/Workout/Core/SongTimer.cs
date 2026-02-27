using UnityEngine;

public class SongTimer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    
    private double _songStartDspTime;
    
    public double SongTime { get; private set; }
    public bool IsPlaying { get; private set; }

    public void StartSong()
    {
        _songStartDspTime = AudioSettings.dspTime;
        audioSource.Play();
        IsPlaying = true;
    }

    public void Pause()
    {
        if (!IsPlaying)
            return;

        IsPlaying = false;
    }

    public void Resume()
    {
        if (IsPlaying)
            return;
        
        _songStartDspTime = AudioSettings.dspTime - SongTime;
        IsPlaying = true;
    }

    public void Stop()
    {
        IsPlaying = false;
        SongTime = 0;
    }

    private void Update()
    {
        if (!IsPlaying) return;
        SongTime = AudioSettings.dspTime - _songStartDspTime;
    }
}
