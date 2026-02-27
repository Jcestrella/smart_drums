using UnityEngine;

public class MainMenuScreen : UIScreen
{
    [SerializeField] private GameObject connectivityIndicator;
    [SerializeField] private GameObject noConnectedDialog;
    [SerializeField] private GameObject bluetoothDialogObject;
    [SerializeField] private UIFlowController flowController;
    [SerializeField] private Transform dialogParent;
    
    [Header("Debug")]
    [SerializeField] private bool allowStartWithoutDevice = true;

    private BluetoothDialog _bluetoothDialog;

    public override void Show(){
        ScreenOrientationHelper.AllowAll();
        gameObject.SetActive(true);
    }

    public override void Hide(){
        gameObject.SetActive(false);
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
        if (allowStartWithoutDevice)
        {
            flowController.StartWorkout();
            return;
        }
        
        if (MidiDeviceManager.Instance != null && MidiDeviceManager.Instance.IsDeviceConnected)
        {
            flowController.StartWorkout();
        }
        else
        {
            noConnectedDialog.SetActive(true);
        }
    }

    public void BluetoothPressed()
    {
#if UNITY_IOS
    MidiBluethoothDevicesManager.Instance.OnClickConnectBluetooth();
#elif UNITY_EDITOR || UNITY_ANDROID
        if (_bluetoothDialog == null)
        {
            var dialogInstance = Instantiate(bluetoothDialogObject, dialogParent);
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

    public void OnNoConnectedDialogOkClicked(){
        noConnectedDialog.SetActive(false);
    }
    void HandleDeviceConnected(string name)
    {
        _bluetoothDialog?.SetDeviceName(name);
    }
}