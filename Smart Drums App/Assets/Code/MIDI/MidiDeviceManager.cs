using RtMidi;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

public class MidiDeviceManager : MonoBehaviour
{
    public static MidiDeviceManager Instance { get; private set; }
    
    // MIDI
    public event Action<int, int> OnNoteOn;
    
    // MIDI device events
    public event Action<string> OnDeviceConnected;
    public event Action OnDeviceDisconnected;

    public bool IsDeviceConnected { get; private set; }

    [Header("Settings")]
    [SerializeField] private bool useCallback = false;

    MidiIn _probe;
    readonly List<(MidiIn device, string name)> _ports = new();
    readonly ConcurrentQueue<string> _logLines = new();

    #region Unity lifecycle

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        _probe = MidiIn.Create();
        _probe.ErrorReceived = (type, text) =>
            AddLog($"[Probe] Error {type}: {text}");

        TryInitAndroidMidi();
        RefreshPorts();

        bool connectedNow = _probe.PortCount > 0;
        IsDeviceConnected = connectedNow;

        if (connectedNow)
        {
            string deviceName = GetPrimaryDeviceName();
            Debug.Log("Initial device detected: " + deviceName);
            OnDeviceConnected?.Invoke(deviceName);
        }
    }

    void Update()
    {
        int currentPortCount = _probe.PortCount;
        bool connectedNow = currentPortCount > 0;

        // Detect change
        if (connectedNow != IsDeviceConnected)
        {
            IsDeviceConnected = connectedNow;

            // Always refresh ports first
            RefreshPorts();

            if (IsDeviceConnected)
            {
                // Get first valid port name
                string deviceName = GetPrimaryDeviceName();
                OnDeviceConnected?.Invoke(deviceName);
            }
            else
            {
                OnDeviceDisconnected?.Invoke();
            }
        }

        // Polling Midi
        if (useCallback) return;
        
        foreach (var p in _ports)
            PollPort(p.device, p.name);
    }

    #endregion

    #region Android init

    void TryInitAndroidMidi()
    {
        try
        {
            using var jc =
                new AndroidJavaClass("com.yellowlab.rtmidi.MidiDeviceOpenedListener");

            Debug.Log("MIDI Android bridge OK");
        }
        catch (Exception e)
        {
            Debug.LogError("MIDI Android bridge error: " + e.Message);
        }
    }

    #endregion

    #region MIDI messages

    void OnMessageReceived(ReadOnlySpan<byte> msg, string name)
    {
        if (msg.Length < 3) return;

        byte status = (byte)(msg[0] >> 4);
        byte channel = (byte)(msg[0] & 0xF);
        int note = msg[1];
        int value = msg[2];

        if (status == 0x9 && value > 0)
        {
            OnNoteOn?.Invoke(note, value);
        }

        AddLog($"{name} ch:{channel} status:{status} note:{note} val:{value}");
    }

    unsafe void PollPort(MidiIn dev, string name)
    {
        if (dev == null) return;

        var buffer = stackalloc byte[32];
        double time;

        while (true)
        {
            var msg = dev.GetMessage(new Span<byte>(buffer, 32), out time);
            if (msg.Length == 0) return;

            OnMessageReceived(msg, name);
        }
    }

    #endregion

    #region Ports management

    void RefreshPorts()
    {
        CloseAllPorts();
        OpenAvailablePorts();
    }

    void OpenAvailablePorts()
    {
        for (int i = 0; i < _probe.PortCount; i++)
        {
            string name = _probe.GetPortName(i);

            if (!Util.IsValidPort(name))
            {
                _ports.Add((null, name));
                continue;
            }

            var dev = MidiIn.Create();

            if (useCallback)
                dev.MessageReceived = (_, msg) => OnMessageReceived(msg, name);

            dev.ErrorReceived = (_, msg) =>
                AddLog($"[{name}] Error: {msg}");

            dev.OpenPort(i);

            _ports.Add((dev, name));
            AddLog($"Port opened: {name}");
        }
    }

    void CloseAllPorts()
    {
        foreach (var p in _ports)
            p.device?.Dispose();

        _ports.Clear();
    }
    
    private string GetPrimaryDeviceName()
    {
        foreach (var p in _ports)
        {
            if (!string.IsNullOrEmpty(p.name))
                return p.name;
        }

        return "Unknown Device";
    }

    #endregion

    #region Logging

    void AddLog(string line)
    {
        Debug.Log(line);
        _logLines.Enqueue(line);

        while (_logLines.Count > 100)
            _logLines.TryDequeue(out _);
    }

    #endregion
}
