package com.roland.smartdrumsapp

import android.bluetooth.le.ScanCallback
import android.bluetooth.le.ScanResult
import android.bluetooth.le.ScanSettings
import android.content.Context
import android.media.midi.MidiManager
import android.media.midi.MidiDevice
import android.os.Handler
import android.os.Looper
import android.util.Log
import com.unity3d.player.UnityPlayer

class MidiBluethoothDevicesManager(private val context: Context) {

    private val midiManager = context.getSystemService(Context.MIDI_SERVICE) as MidiManager
    private val bluetoothManager = context.getSystemService(Context.BLUETOOTH_SERVICE) as android.bluetooth.BluetoothManager
    private val adapter = bluetoothManager.adapter
    private val scanner = adapter.bluetoothLeScanner
    private var activeMidiDevice: MidiDevice? = null
    private var connectedDeviceName: String="UnknownDevice"

    private val MIDI_SERVICE_UUID_STR="03B80E5A-EDE8-4B33-A751-6CE34EC4C700"
    private val foundDevices = mutableSetOf<String>()
    private var connected = false
    private var currentScanCallback: ScanCallback? = null
    private val handler = Handler(Looper.getMainLooper())
    private var timeoutRunnable: Runnable? = null

    fun startBluetoothScanAndConnect(){
        val scanner = adapter?.bluetoothLeScanner
        if (adapter == null || !adapter.isEnabled || scanner == null) {
            Log.e("MIDI", "Bluetooth adapter not available or disabled")
            UnityPlayer.UnitySendMessage("UIFlowController", "OnBluetoothMidiError", "Bluetooth Disabled")
            return
        }

        stopScanning();
        foundDevices.clear()
        connected = false
        Log.d("MIDI", "Scanning")

        val settings = ScanSettings.Builder()
            .setScanMode(ScanSettings.SCAN_MODE_LOW_LATENCY)
            .build()

        currentScanCallback = object : ScanCallback() {
            override fun onScanResult(callbackType: Int, result: ScanResult) {
                if (connected) return

                val device = result.device
                val name = device.name ?: "Unknown"
                val address = device.address
                
                // Extract UUIDs
                val serviceUuids = result.scanRecord?.serviceUuids
                val uuidString = if (serviceUuids != null && serviceUuids.isNotEmpty()) {
                    serviceUuids.joinToString(", ") { it.uuid.toString().uppercase() }
                } else {
                    "NO-UUID"
                }

                // Debug string
                val logEntry = "Name: $name | MAC: $address | UUID: $uuidString"
                
                if (foundDevices.add(logEntry)) {
                    Log.d("MIDI", logEntry)
                }
                val hasUUID = uuidString.contains(MIDI_SERVICE_UUID_STR, ignoreCase = true)

                if (hasUUID) {
                    Log.d("MIDI", ">>> Connected UUID MIDI: $name")
                    Connect(device, this)
                } 
                //Code to be added if we need to filter by name
                //else if (name.contains("V31", ignoreCase = true)) {
                //    Log.d("MIDI", ">>> Connected by name: $name")
                //    Connect(device, this)
                //}
            }

            override fun onScanFailed(errorCode: Int) {
                Log.e("MIDI", "Error while scanning: $errorCode")
            }
        }

        timeoutRunnable = Runnable {
            if (!connected) {
                Log.d("MIDI","Scanning failed by timeout.")
                stopScanning()
                com.unity3d.player.UnityPlayer.UnitySendMessage("UIFlowController","OnBluetoothMidiError","Scanning failed by timeout.")
            }
        }

        scanner.startScan(null, settings, currentScanCallback)
        handler.postDelayed(timeoutRunnable!!,12000)
    }

    private val deviceCallback=object:MidiManager.DeviceCallback() {
        override fun onDeviceRemoved(deviceInfo: android.media.midi.MidiDeviceInfo) {
            super.onDeviceRemoved(deviceInfo)
            val name=deviceInfo.properties.getString(android.media.midi.MidiDeviceInfo.PROPERTY_NAME)
            if (activeMidiDevice!=null&&name==connectedDeviceName) {
                Log.d("MIDI", "Device disconnected: $name")
                activeMidiDevice?.close()
                activeMidiDevice = null
                connected = false
                UnityPlayer.UnitySendMessage("UIFlowController","OnBluetoothMidiDisconnected",name?:"Unknown")
            }
        }
    }
    init{
        midiManager.registerDeviceCallback(deviceCallback,handler)
    }

    private fun Connect(device: android.bluetooth.BluetoothDevice, callback: ScanCallback) {
        connected = true
        scanner.stopScan(callback)
        
        midiManager.openBluetoothDevice(device, { midiDevice ->
            if (midiDevice != null) {
                connectedDeviceName=device.name?:"UnknownDevice" 
                activeMidiDevice = midiDevice
                Log.d("MIDI", "Connected to: $connectedDeviceName")
                UnityPlayer.UnitySendMessage("UIFlowController","OnBluetoothMidiConnected",connectedDeviceName)
            } else {
                Log.e("MIDI", "Connection failed.")
                connected = false
                UnityPlayer.UnitySendMessage("UIFlowController","OnBluetoothMidiError","Failed to open device")
            }
        },handler)
    }

    fun stopScanning(){
        currentScanCallback?.let{
            scanner.stopScan(it)
            currentScanCallback=null
        }
        timeoutRunnable?.let {
            handler.removeCallbacks(it)
            timeoutRunnable = null
        }
        Log.d("MIDI","Scan interrupted/stopped manually.")
    }

    fun onDestroy() {
        midiManager.unregisterDeviceCallback(deviceCallback)
        disconnect()
    }

    fun disconnect(){
        activeMidiDevice?.close()
        activeMidiDevice = null
        connected = false
        Log.d("MIDI", "Connection closed.")
        UnityPlayer.UnitySendMessage("UIFlowController","OnBluetoothMidiDisconnected",connectedDeviceName)
    }
}