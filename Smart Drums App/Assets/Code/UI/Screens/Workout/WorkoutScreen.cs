using UnityEngine;
using UnityEngine.InputSystem;

public class WorkoutScreen : UIScreen{
    [SerializeField] private UIFlowController flowController;
    [SerializeField] private DrumKitView drumKitView;
    [SerializeField] private DrumKitLayoutSO defaultLayout;

    [Header("UI")]
    [SerializeField] private GameObject drumArea;
    [SerializeField] private GameObject pausedDialog;
    [SerializeField] private GameObject workoutCompleted;
    
    [Header("Meters")]
    [SerializeField] private HitMeter leftMeter;
    [SerializeField] private HitMeter rightMeter;

    [Header("Timer")]
    [SerializeField] private WorkoutTimer timer;
    
    [SerializeField] private float workoutDuration = 60f;
    private float _elapsed;
    private bool _isPaused;
    
    public override void Show()
    {
        ScreenOrientationHelper.SetOrientationBasedOnDeviceType();
        
        gameObject.SetActive(true);
        
        DrumMappingRepository.Load();
        drumKitView.Build(defaultLayout);
        drumKitView.SetInteractable(false);
        drumKitView.ApplyMappings();
        drumKitView.EnterWorkoutMode();
        
        workoutCompleted.SetActive(false);
        pausedDialog.SetActive(false);
        drumArea.SetActive(true);
        
        StartWorkout();
    }

    public override void Hide()
    {
        ScreenOrientationHelper.AllowAll();

        gameObject.SetActive(false);
    }

    void Update(){
        if (_isPaused ||
            workoutCompleted.activeInHierarchy){
            return;
        }

        _elapsed += Time.deltaTime;
        timer.SetTime(_elapsed);
        
        if (_elapsed >= workoutDuration)
            EndWorkout();

        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame){
            //Vector2 posicion = Pointer.current.position.ReadValue();
            //Debug.Log("Detected touch at: " + posicion);
            PauseWorkout();
        }
    }
    
    void PauseWorkout()
    {
        _isPaused = true;
        pausedDialog.SetActive(true);
    }
    
    public void OnPausedDialogResumeClicked()
    {
        pausedDialog.SetActive(false);
        _isPaused = false;
    }

    public void OnPausedDialogLeaveWorkoutClicked()
    {
        pausedDialog.SetActive(false);
        workoutCompleted.SetActive(false);
        Hide();
        flowController.ShowMainMenu();
    }

    private void StartWorkout()
    {
        _elapsed = 0f;
        _isPaused = false;
        timer.Reset();
    }
    
    private void EndWorkout()
    {
        _isPaused = true;
        drumArea.SetActive(false);
        workoutCompleted.SetActive(true);
    }

    void OnEnable()
    {
        if (MidiDeviceManager.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn += OnMidiNote;
    }

    void OnDisable()
    {
        if (MidiDeviceManager.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn -= OnMidiNote;
    }

    void OnMidiNote(int note, int velocity)
    {
        if (pausedDialog.activeInHierarchy || workoutCompleted.activeInHierarchy)
            return;

        if (!DrumMappingRepository.TryGetPadByNote(note, out var pad))
            return;
        
        drumKitView.WorkoutHit(pad);
        
        if (IsLeftPad(pad))
            leftMeter.RegisterHit(velocity);
        else
            rightMeter.RegisterHit(velocity);
    }
    
    bool IsLeftPad(DrumPadType pad)
    {
        return pad is DrumPadType.Snare or DrumPadType.HiHat or DrumPadType.HiHatController;
    }
}