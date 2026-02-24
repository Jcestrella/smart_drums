using UnityEngine;

public class MainMenuScreen : UIScreen
{
    [SerializeField] private GameObject connectivityIndicator;
    [SerializeField] private GameObject noConnectedDialog;
    [SerializeField] private GameObject bluetoothDialogObject;
    [SerializeField] private UIFlowController flowController;
    private BluetoothDialog _bluetoothDialog;

    public override void Show(){
        ScreenOrientationHelper.AllowAll();
        gameObject.SetActive(true);
    }

    public override void Hide(){
        gameObject.SetActive(false);
    }

    void Start(){
        _bluetoothDialog=bluetoothDialogObject.GetComponent<BluetoothDialog>();
    }

    void OnEnable(){
        if (MidiDeviceManager.Instance == null) return;

        MidiDeviceManager.Instance.OnDeviceConnected += HandleConnected;
        MidiDeviceManager.Instance.OnDeviceDisconnected += HandleDisconnected;
        MidiBluethoothDevicesManager.Instance.OnDeviceConnected+=HandleDeviceConnected;
        Refresh();
    }

    void OnDisable(){
        if (MidiDeviceManager.Instance == null) return;

        MidiDeviceManager.Instance.OnDeviceConnected -= HandleConnected;
        MidiDeviceManager.Instance.OnDeviceDisconnected -= HandleDisconnected;
        MidiBluethoothDevicesManager.Instance.OnDeviceConnected-=HandleDeviceConnected;
    }

    void Refresh()
    {
        connectivityIndicator.SetActive(
            MidiDeviceManager.Instance != null &&
            MidiDeviceManager.Instance.IsDeviceConnected
        );
    }

    void HandleConnected(string deviceName)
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
    #if UNITY_IOS
        MidiBluethoothDevicesManager.Instance.OnClickConnectBluetooth();
    #elif UNITY_EDITOR || UNITY_ANDROID
        if (MidiDeviceManager.Instance.IsDeviceConnected){
            //Just show the dialog.
        }else{
            _bluetoothDialog.Reset();
            MidiBluethoothDevicesManager.Instance.OnClickConnectBluetooth();
        }
        _bluetoothDialog.Show();
    #endif
    }

    public void OnNoConnectedDialogOkClicked(){
        noConnectedDialog.SetActive(false);
    }
    void HandleDeviceConnected(string name)
    {
        _bluetoothDialog?.SetDeviceName(name);
    }
    public void OnBluetoothDialogCancelClicked(){
        _bluetoothDialog.Hide();
        MidiBluethoothDevicesManager.Instance.OnClickCancelBluetoothScan();
    }
    public void OnBluetoothDialogOkClicked(){
        _bluetoothDialog.Hide();
    }

}