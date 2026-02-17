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

    private val MIDI_SERVICE_UUID_STR="03B80E5A-EDE8-4B33-A751-6CE34EC4C700"
    private val foundDevices = mutableSetOf<String>()
    private var connected = false

    fun startBluetoothScanAndConnect() {
        foundDevices.clear()
        connected = false
        Log.d("MIDI", "Scanning")

        val settings = ScanSettings.Builder()
            .setScanMode(ScanSettings.SCAN_MODE_LOW_LATENCY)
            .build()

        val scanCallback = object : ScanCallback() {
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
                /*
                else if (name.contains("V31", ignoreCase = true)) {
                    Log.d("MIDI", ">>> Connected by name: $name")
                    Connect(device, this)
                }*/
            }

            override fun onScanFailed(errorCode: Int) {
                Log.e("MIDI", "Error while scanning: $errorCode")
            }
        }

        scanner.startScan(null, settings, scanCallback)

        // Timeout
        Handler(Looper.getMainLooper()).postDelayed({
            if (!connected) {
                scanner.stopScan(scanCallback)
                Log.d("MIDI", "--- Scanning failed ---")
            }
        }, 12000)
    }

    private fun Connect(device: android.bluetooth.BluetoothDevice, callback: ScanCallback) {
        connected = true
        scanner.stopScan(callback)
        
        midiManager.openBluetoothDevice(device, { midiDevice ->
            if (midiDevice != null) {
                Log.d("MIDI", "Connected to: ${device.name}")
                activeMidiDevice = midiDevice
                UnityPlayer.UnitySendMessage("MidiBluethoothDevicesManager","OnMidiConnected",device.name?:"Unknown")
            } else {
                Log.e("MIDI", "Connection failed.")
                connected = false
                UnityPlayer.UnitySendMessage("MidiBluethoothDevicesManager","OnMidiError","Failed to open device")
            }
        }, Handler(Looper.getMainLooper()))
    }

    fun disconnect() {
        activeMidiDevice?.close()
        activeMidiDevice = null
        connected = false
        Log.d("MIDI", "Connection closed.")
    }
}