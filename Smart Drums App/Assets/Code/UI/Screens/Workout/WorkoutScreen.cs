using System.Collections.Generic;
using SmartDrums.Workout.Midi;
using UnityEngine;
using UnityEngine.InputSystem;

public class WorkoutScreen : UIScreen{
    [SerializeField] private UIFlowController flowController;
    [SerializeField] private DrumKitView drumKitView;
    [SerializeField] private DrumKitLayoutSO defaultLayout;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private SongTimer songTimer;
    
    [Header("Chart")]
    [SerializeField] private MidiChartLoader midiChartLoader;

    [SerializeField] private NoteHighwayController noteHighway;

    [Header("UI")]
    [SerializeField] private GameObject drumArea;
    [SerializeField] private GameObject hitMeters;
    [SerializeField] private GameObject topBar;
    [SerializeField] private GameObject bluetoothDialogObject;
    [SerializeField] private GameObject pausedDialog;
    [SerializeField] private GameObject pausedDialogResumeButton;
    [SerializeField] private GameObject pausedDialogBluetoothButton;
    [SerializeField] private GameObject pausedDialogDescription;
    [SerializeField] private GameObject workoutCompleted;
    private BluetoothDialog _bluetoothDialog;


    [Header("End Stats UI")]
    [SerializeField] private TMPro.TextMeshProUGUI finalScoreText;
    [SerializeField] private TMPro.TextMeshProUGUI finalComboText;
    [SerializeField] private TMPro.TextMeshProUGUI perfectText;
    [SerializeField] private TMPro.TextMeshProUGUI earlyLateText;
    [SerializeField] private TMPro.TextMeshProUGUI missText;

    [SerializeField] private GameObject hitFeedbackPrefab;
    [SerializeField] private Transform hitFeedbackParent;
    
    [Header("Meters")]
    [SerializeField] private HitMeter leftMeter;
    [SerializeField] private HitMeter rightMeter;

    [Header("Timer")]
    [SerializeField] private WorkoutTimer timer;
    
    [Header("Debug")]
    [SerializeField] private bool enableKeyboardDebug = true;
    
    private float _elapsed;
    private bool _isPaused;
    private AudioClip _song;
    private const string HardcodedSongPath = "Audio/Music/seven-nation";
    
    private int _score = 0;
    private int _combo = 0;
    private int _maxCombo = 0;
    private int _perfectCount = 0;
    private int _earlyCount = 0;
    private int _lateCount = 0;
    private int _missCount = 0;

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
            pausedDialogDescription.SetActive(false);
            pausedDialogResumeButton.SetActive(true);
            pausedDialogBluetoothButton.SetActive(false);
            PauseWorkout();
            return;
        }

        // DEBUG: Simulate MIDI input with keyboard
        if (enableKeyboardDebug && Keyboard.current != null)
        {
            if (Keyboard.current.aKey.wasPressedThisFrame)
                OnMidiNote(36, 100); // Kick

            if (Keyboard.current.sKey.wasPressedThisFrame)
                OnMidiNote(38, 100); // Snare

            if (Keyboard.current.dKey.wasPressedThisFrame)
                OnMidiNote(43, 100); // Tom3

            if (Keyboard.current.fKey.wasPressedThisFrame)
                OnMidiNote(49, 100); // Crash
        }
        
        timer.SetTime((float)songTimer.SongTime);

        if (!audioSource.isPlaying){
            EndWorkout();
        }
    }
    
    void PauseWorkout()
    {
        _isPaused = true;
        audioSource.Pause();
        if (songTimer != null)
            songTimer.Pause();
        if (noteHighway != null)
            noteHighway.enabled = false;
        pausedDialog.SetActive(true);
    }
    
    public void OnPausedDialogResumeClicked()
    {
        pausedDialog.SetActive(false);
        _isPaused = false;
        audioSource.UnPause();
        if (songTimer != null)
            songTimer.Resume();
        if (noteHighway != null)
            noteHighway.enabled = true;
        return;
    }

    public void OnPausedDialogLeaveWorkoutClicked()
    {
        pausedDialog.SetActive(false);
        workoutCompleted.SetActive(false);
        Hide();
        flowController.ShowMainMenu();
    }

    public void OnPausedDialogBluetoothClicked()
    {
#if UNITY_IOS
        MidiBluethoothDevicesManager.Instance.OnClickConnectBluetooth();
#elif UNITY_EDITOR || UNITY_ANDROID

        if (_bluetoothDialog == null)
        {
            var dialogInstance = Instantiate(bluetoothDialogObject, transform);
            _bluetoothDialog = dialogInstance.GetComponent<BluetoothDialog>();
        }

        if (MidiDeviceManager.Instance != null &&
            !MidiDeviceManager.Instance.IsDeviceConnected)
        {
            _bluetoothDialog.Reset();
            MidiBluethoothDevicesManager.Instance.OnClickConnectBluetooth();
        }

        _bluetoothDialog.Show();
#endif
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
        _isPaused = false;
        
        var workoutNotes = new List<WorkoutNote>();

        foreach (var note in midiChartLoader.LoadedNotes)
        {
            if (DefaultDrumMapping.TryGetPad(note.midiNote, out var pad))
            {
                workoutNotes.Add(new WorkoutNote(note.time, pad));
            }
        }
        
        noteHighway.Initialize(songTimer, workoutNotes);
        if (noteHighway != null)
            noteHighway.enabled = true;
        if (noteHighway != null)
            noteHighway.gameObject.SetActive(true);
        PlaySong();
        songTimer.StartSong();
        
        timer.Reset();
    }
    
    private void EndWorkout()
    {
        _isPaused = true;
        StopSong();
        if (songTimer != null)
            songTimer.Stop();
        if (noteHighway != null)
            noteHighway.enabled = false;
        if (noteHighway != null)
            noteHighway.gameObject.SetActive(false);
        drumArea.SetActive(false);
        hitMeters.SetActive(false);

        if (finalScoreText != null)
            finalScoreText.text = $"SCORE: {_score}";

        if (finalComboText != null)
            finalComboText.text = $"MAX COMBO: {_maxCombo}";

        if (perfectText != null)
            perfectText.text = $"PERFECT: {_perfectCount}";

        if (earlyLateText != null)
            earlyLateText.text = $"EARLY/LATE: {_earlyCount + _lateCount}";

        if (missText != null)
            missText.text = $"MISS: {_missCount}";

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
        
        noteHighway.OnNoteMissed += HandleMiss;
    }

    void OnDisable()
    {
        if (MidiDeviceManager.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn -= OnMidiNote;
        if (MidiDeviceManager.Instance){
            MidiDeviceManager.Instance.OnDeviceConnected-=HandleConnected;
            MidiDeviceManager.Instance.OnDeviceDisconnected-=HandleDisconnected;
        }
        
        noteHighway.OnNoteMissed -= HandleMiss;
    }

    void OnMidiNote(int note, int velocity)
    {
        if (pausedDialog.activeInHierarchy || workoutCompleted.activeInHierarchy)
            return;

        if (!DrumNoteResolver.TryResolve(note, out var pad))
            return;
        
        double currentTime = songTimer.SongTime;

        HitResult result = noteHighway.TryHit(pad, currentTime);

        drumKitView.WorkoutHit(pad);
        
        if (IsLeftPad(pad))
            leftMeter.RegisterHit(velocity);
        else
            rightMeter.RegisterHit(velocity);

        // Visual feedback logic
        string message = "";
        Color color = Color.white;

        switch (result)
        {
            case HitResult.Perfect:
                _perfectCount++;
                AddScore(100);
                message = "PERFECT";
                color = Color.green;
                break;

            case HitResult.Early:
                _earlyCount++;
                AddScore(50);
                message = "EARLY";
                color = Color.yellow;
                break;

            case HitResult.Late:
                _lateCount++;
                AddScore(50);
                message = "LATE";
                color = Color.yellow;
                break;

            case HitResult.None:
                _missCount++;
                BreakCombo();
                message = "MISS";
                color = Color.gray;
                break;
        }

        Transform padTransform = drumKitView.GetPadTransform(pad);

        if (padTransform != null)
        {
            var go = Instantiate(hitFeedbackPrefab, hitFeedbackParent);

            RectTransform padRect = padTransform as RectTransform;
            RectTransform feedbackRect = go.GetComponent<RectTransform>();

            // Convert pad world position into local space of feedback parent
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                hitFeedbackParent as RectTransform,
                RectTransformUtility.WorldToScreenPoint(null, padRect.position),
                null,
                out localPoint
            );

            feedbackRect.anchoredPosition = localPoint;

            go.GetComponent<HitFeedbackUI>().Show(message, color);
        }
    }

    void HandleConnected(string deviceName){
        if (pausedDialog.activeInHierarchy && !workoutCompleted.activeInHierarchy){
            _bluetoothDialog?.SetDeviceName(deviceName);
            pausedDialogResumeButton.SetActive(true);
            pausedDialogDescription.SetActive(false);
            pausedDialogBluetoothButton.SetActive(false);
        }
    }

    void HandleDisconnected(){
        pausedDialogDescription.SetActive(true);
        pausedDialogResumeButton.SetActive(false);
        pausedDialogBluetoothButton?.SetActive(true);
        PauseWorkout();
    }

    bool IsLeftPad(DrumPadType pad)
    {
        return pad is DrumPadType.Kick;
    }
    
    private void AddScore(int basePoints)
    {
        _combo++;
        _score += basePoints * Mathf.Max(1, _combo / 10);

        if (_combo > _maxCombo)
            _maxCombo = _combo;

        Debug.Log($"Score: {_score} | Combo: {_combo}");
    }

    private void BreakCombo()
    {
        _combo = 0;
    }
    
    private void HandleMiss(DrumPadType pad)
    {
        _missCount++;
        BreakCombo();
    }
}