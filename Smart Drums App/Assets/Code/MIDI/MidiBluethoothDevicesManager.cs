using UnityEngine;                        
using UnityEngine.Android;
using System;
using System.Runtime.InteropServices;

public class MidiBluethoothDevicesManager : MonoBehaviour{
    public static MidiBluethoothDevicesManager Instance { get; private set; }
#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void InitMIDISystem();
    [DllImport("__Internal")] private static extern void OpenBluetoothPairing();
#elif UNITY_ANDROID && !UNITY_EDITOR
    private AndroidJavaObject _midiBridge;
#endif
    public string DeviceConnectedName;

    // MIDI device events
    public event Action<string> OnDeviceConnected;
    public event Action OnDeviceConnectionFailed;
    public event Action OnDeviceDisconnected;

    void Awake(){
        if (Instance!=null&&Instance!=this){
            Destroy(gameObject);
            return;
        }
        Instance=this;
        DontDestroyOnLoad(gameObject);
    }

    void Start(){
        #if UNITY_IOS && !UNITY_EDITOR
        InitMIDISystem();
        #elif UNITY_ANDROID&&!UNITY_EDITOR
        string[] permissions={ 
            "android.permission.BLUETOOTH_SCAN", 
            "android.permission.BLUETOOTH_CONNECT", 
            "android.permission.ACCESS_FINE_LOCATION" 
        };

        foreach(string p in permissions){
            if(!Permission.HasUserAuthorizedPermission(p)){
                Permission.RequestUserPermission(p);
            }
        }
        #endif
    }

    public void OnClickConnectBluetooth(){
        #if UNITY_IOS && !UNITY_EDITOR
        OpenBluetoothPairing();
        #elif UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass unityPlayer=new AndroidJavaClass("com.unity3d.player.UnityPlayer")){
            AndroidJavaObject currentActivity=unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject _midiBridge=new AndroidJavaObject("com.roland.smartdrumsapp.MidiBluethoothDevicesManager",currentActivity);
            _midiBridge.Call("startBluetoothScanAndConnect");
        }
        #else
        Debug.Log("MIDI pairing currently works on IOS and Android.");
        #endif
    }

    public void OnClickCancelBluetoothScan(){
#if UNITY_ANDROID && !UNITY_EDITOR                               
        if (_midiBridge!=null){
            _midiBridge.Call("stopScanning");
        }
#endif
    }

    public void OnBluetoothMidiConnected(string deviceName){
        this.DeviceConnectedName=deviceName;
        Debug.Log("C# Notification: Successfully connected to "+deviceName);
        OnDeviceConnected?.Invoke(deviceName);
    }

    public void OnBluetoothMidiDisconnected(string deviceName){
        Debug.LogError("MIDI disconnected "+deviceName);
        OnDeviceDisconnected?.Invoke();
    }

    public void OnBluetoothMidiError(string errorMessage){
        Debug.LogError("MIDI connection Error -> "+errorMessage);
        OnDeviceConnectionFailed?.Invoke();
    }

    void OnApplicationQuit(){
        #if UNITY_ANDROID&&!UNITY_EDITOR
        _midiBridge?.Call("disconnect");
        #endif
    }

    void OnApplicationPause(bool pauseStatus){
        #if UNITY_ANDROID&&!UNITY_EDITOR
        if(pauseStatus){
            _midiBridge?.Call("disconnect");
        }
        #endif
    }

    void Update(){
    }
}
