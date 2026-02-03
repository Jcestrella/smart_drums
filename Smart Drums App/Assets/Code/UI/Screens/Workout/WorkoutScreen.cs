using UnityEngine;
using UnityEngine.InputSystem;

public class WorkoutScreen : UIScreen{
    [SerializeField] private UIFlowController flowController;
    [SerializeField] private DrumKitView drumKitView;
    [SerializeField] private DrumKitLayoutSO defaultLayout;
    [SerializeField] private GameObject drumArea;
    [SerializeField] private GameObject pausedDialog;
    [SerializeField] private GameObject workoutCompleted;

    private float _currentTime = 0.0f;
    private const float _targetTime = 5.0f;

    public override void Show()
    {
        ScreenOrientationHelper.SetOrientationBasedOnDeviceType();
        
        gameObject.SetActive(true);
        drumKitView.Build(defaultLayout);
        workoutCompleted.SetActive(false);
        drumArea.SetActive(true);
        StartWorkout();
    }

    public override void Hide()
    {
        ScreenOrientationHelper.AllowAll();

        gameObject.SetActive(false);
    }

    void Update(){
        if (pausedDialog.activeInHierarchy||
            workoutCompleted.activeInHierarchy){
            return;
        }

        _currentTime += Time.deltaTime;
        if (_currentTime>=_targetTime){
            EndWorkout();
        }

        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame){
            Vector2 posicion = Pointer.current.position.ReadValue();
            Debug.Log("Detected touch at: " + posicion);
            pausedDialog.SetActive(true);
        }
    }
    private void OnPausedDialogResumeClicked()
    {
        pausedDialog.SetActive(false);
    }

    public void OnPausedDialogLeaveWorkoutClicked()
    {
        pausedDialog.SetActive(false);
        gameObject.SetActive(false);
        workoutCompleted.SetActive(false);
        flowController.ShowMainMenu();
    }

    private void StartWorkout(){
        _currentTime=0.0f;
    }
    private void EndWorkout() {
        drumArea.SetActive(false);
        workoutCompleted.SetActive(true);
    }

}