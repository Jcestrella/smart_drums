using UnityEngine;
using UnityEngine.InputSystem;

public class WorkoutScreen : UIScreen{
    [SerializeField] private UIFlowController flowController;
    [SerializeField] private DrumKitView drumKitView;
    [SerializeField] private DrumKitLayoutSO defaultLayout;
    [SerializeField] private AudioSource audioSource;

    [Header("UI")]
    [SerializeField] private GameObject drumArea;
    [SerializeField] private GameObject hitMeters;
    [SerializeField] private GameObject topBar;
    [SerializeField] private GameObject pausedDialog;
    [SerializeField] private GameObject workoutCompleted;
    
    [Header("Meters")]
    [SerializeField] private HitMeter leftMeter;
    [SerializeField] private HitMeter rightMeter;

    [Header("Timer")]
    [SerializeField] private WorkoutTimer timer;
    
    private float _elapsed;
    private bool _isPaused;
    private AudioClip _song;
    private const string HardcodedSongPath = "Audio/Music/pixabay-drum-beat-music";

    public override void Show()
    {
        ScreenOrientationHelper.SetOrientationBasedOnDeviceType();
        
        gameObject.SetActive(true);
        
        drumKitView.Build(defaultLayout);
        drumKitView.SetInteractable(false);
        drumKitView.ApplyMappings();
        drumKitView.EnterWorkoutMode();
        
        workoutCompleted.SetActive(false);
        pausedDialog.SetActive(false);
        drumArea.SetActive(true);
        hitMeters.SetActive(true);
        topBar.SetActive(true);

        StartWorkout();
    }

    public override void Hide()
    {
        ScreenOrientationHelper.AllowAll();
        StopSong();
        gameObject.SetActive(false);
    }

    void Update(){
        if (_isPaused ||
            workoutCompleted.activeInHierarchy){
            return;
        }

        //Pause if screen is touched.
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame){
            PauseWorkout();
            return;
        }

        _elapsed += Time.deltaTime;
        timer.SetTime(_elapsed);

        if (!audioSource.isPlaying){
            EndWorkout();
        }
    }
    
    void PauseWorkout()
    {
        _isPaused = true;
        audioSource.Pause();
        pausedDialog.SetActive(true);
    }
    
    public void OnPausedDialogResumeClicked()
    {
        pausedDialog.SetActive(false);
        _isPaused = false;
        audioSource.UnPause();
        return;
    }

    public void OnPausedDialogLeaveWorkoutClicked()
    {
        pausedDialog.SetActive(false);
        workoutCompleted.SetActive(false);
        Hide();
        flowController.ShowMainMenu();
    }

    void PlaySong()
    {
        _song = Resources.Load<AudioClip>(HardcodedSongPath);
        if (_song == null)
        {
            Debug.Log("Could not load: " + HardcodedSongPath);
        }
        audioSource.clip = _song;
        audioSource.loop = false;
        audioSource.Play();
    }
    public void StopSong()
    {
        audioSource.Stop();
    }

    private void StartWorkout()
    {
        _elapsed = 0f;
        _isPaused = false;
        PlaySong();
        timer.Reset();
    }
    
    private void EndWorkout()
    {
        _isPaused = true;
        StopSong();
        drumArea.SetActive(false);
        hitMeters.SetActive(false);
        workoutCompleted.SetActive(true);
        topBar.SetActive(false);
    }

    void OnEnable()
    {
        if (MidiDeviceManager.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn += OnMidiNote;
        if (MidiDeviceManager.Instance){
            MidiDeviceManager.Instance.OnDeviceConnected+=HandleConnected;
            MidiDeviceManager.Instance.OnDeviceDisconnected+=HandleDisconnected;
        }   
    }

    void OnDisable()
    {
        if (MidiDeviceManager.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn -= OnMidiNote;
        if (MidiDeviceManager.Instance){
            MidiDeviceManager.Instance.OnDeviceConnected-=HandleConnected;
            MidiDeviceManager.Instance.OnDeviceDisconnected-=HandleDisconnected;
        }
    }

    void OnMidiNote(int note, int velocity)
    {
        if (pausedDialog.activeInHierarchy || workoutCompleted.activeInHierarchy)
            return;

        if (!DrumNoteResolver.TryResolve(note, out var pad))
            return;
        
        drumKitView.WorkoutHit(pad);
        
        if (IsLeftPad(pad))
            leftMeter.RegisterHit(velocity);
        else
            rightMeter.RegisterHit(velocity);
    }

    void HandleConnected(){
        if (pausedDialog.activeInHierarchy && !workoutCompleted.activeInHierarchy){
            pausedDialog.SetActive(false);
        }
    }

    void HandleDisconnected(){
        PauseWorkout();
    }

    bool IsLeftPad(DrumPadType pad)
    {
        return pad is DrumPadType.Snare or DrumPadType.HiHat or DrumPadType.HiHatClosed;
    }
}