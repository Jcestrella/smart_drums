using UnityEngine;

public class MainMenuScreen : UIScreen
{
    [SerializeField] private GameObject connectivityIndicator;
    [SerializeField] private GameObject noConnectedDialog;
    [SerializeField] private UIFlowController flowController;

    public override void Show()
    {
        ScreenOrientationHelper.AllowAll();
        gameObject.SetActive(true);
    }

    public override void Hide()
    {
        gameObject.SetActive(false);
    }
    
    void OnEnable()
    {
        if (MidiDeviceManager.Instance == null) return;

        MidiDeviceManager.Instance.OnDeviceConnected += HandleConnected;
        MidiDeviceManager.Instance.OnDeviceDisconnected += HandleDisconnected;
        
        Refresh();
    }

    void OnDisable()
    {
        if (MidiDeviceManager.Instance == null) return;

        MidiDeviceManager.Instance.OnDeviceConnected -= HandleConnected;
        MidiDeviceManager.Instance.OnDeviceDisconnected -= HandleDisconnected;
    }

    void Refresh()
    {
        if (MidiDeviceManager.Instance.IsDeviceConnected)
            HandleConnected();
        else
            HandleDisconnected();
    }

    void HandleConnected()
    {
        connectivityIndicator.SetActive(true);
    }

    void HandleDisconnected()
    {
        connectivityIndicator.SetActive(false);
    }

    public void StartWorkoutPressed()
    {
        if(MidiDeviceManager.Instance.IsDeviceConnected)
        {
            flowController.StartWorkout();
        }
        else
        {
            noConnectedDialog.SetActive(true);
        }
    }

    public void OnNoConnectedDialogOkClicked(){
        noConnectedDialog.SetActive(false);
    }

}