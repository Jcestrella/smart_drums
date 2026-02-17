using UnityEngine;

public class MainMenuScreen : UIScreen
{
    [SerializeField] private GameObject connectivityIndicator;
    [SerializeField] private GameObject noConnectedDialog;
    [SerializeField] private GameObject bluetoohDialog;
    [SerializeField] private UIFlowController flowController;

    public override void Show()
    {
        ScreenOrientationHelper.AllowAll();
        gameObject.SetActive(true);
        
    }

    public override void Hide(){
        gameObject.SetActive(false);
    }
    
    void OnEnable()
    {
        if (MidiDeviceManager.Instance == null) return;

        MidiDeviceManager.Instance.OnDeviceConnected += HandleConnected;
        MidiDeviceManager.Instance.OnDeviceDisconnected += HandleDisconnected;
        MidiBluethoothDevicesManager.Instance.OnDeviceConnected+=HandleDeviceConnected;
        Refresh();
    }

    void OnDisable()
    {
        if (MidiDeviceManager.Instance == null) return;

        MidiDeviceManager.Instance.OnDeviceConnected -= HandleConnected;
        MidiDeviceManager.Instance.OnDeviceDisconnected -= HandleDisconnected;
        MidiBluethoothDevicesManager.Instance.OnDeviceConnected-=HandleDeviceConnected;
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

    public void StartWorkoutPressed(){
        if (MidiDeviceManager.Instance.IsDeviceConnected){
            flowController.StartWorkout();
        }else{
            noConnectedDialog.SetActive(true);
        }
    }

    public void BluetoothPressed(){
    #if UNITY_EDITOR||UNITY_ANDROID
        bluetoohDialog.SetActive(true); 
    #endif
        MidiBluethoothDevicesManager.Instance.OnClickConnectBluetooth();
    }

    void HandleDeviceConnected(string name){
        bluetoohDialog.SetActive(false);
    }

    public void OnNoConnectedDialogOkClicked(){
        noConnectedDialog.SetActive(false);
    }

    public void OnBluetoothDialogCancelClicked(){
        bluetoohDialog.SetActive(false);
    }

}