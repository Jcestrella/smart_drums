using UnityEngine;
using System.Runtime.InteropServices;

public class MidiBluethoothDevicesManager : MonoBehaviour{
    #if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void InitMIDISystem();
    [DllImport("__Internal")] private static extern void OpenBluetoothPairing();
    #endif

    void Start(){
        #if UNITY_IOS && !UNITY_EDITOR
        InitMIDISystem();
        #endif
    }

    public void OnClickConnectBluetooth(){
        #if UNITY_IOS && !UNITY_EDITOR
        OpenBluetoothPairing();
        #else
        Debug.Log("MIDI pairing currently works on IOS only.");
        #endif
    }

    void Update(){
    }
}
