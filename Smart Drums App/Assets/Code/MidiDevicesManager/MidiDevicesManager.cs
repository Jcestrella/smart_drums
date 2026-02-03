using RtMidi;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using TMPro;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class MidiDeviceManager : MonoBehaviour{   
    public static MidiDeviceManager Instance { get; private set; }

    #region Exposed attributes
    [SerializeField] bool _useCallback = false;
    [SerializeField] public TMP_Text PortInfo;
    [SerializeField] public TMP_Text LastNote;
    [SerializeField] public GameObject ConnectivityIndicator;
    [SerializeField] public bool IsDeviceConnected;
    #endregion

    MidiIn _probe;
    ConcurrentQueue<string> _logLines = new ConcurrentQueue<string>();

    private void Awake(){
        // Check if an instance already exists
        if (Instance != null && Instance != this){
            Destroy(this.gameObject);
        }else{
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    void Start()
    {
        _probe = MidiIn.Create();
        _probe.ErrorReceived = (type, text) => AddLog($"[Probe] Error {type}: {text}");

        try
        {
            using (AndroidJavaClass jc = new AndroidJavaClass("com.yellowlab.rtmidi.MidiDeviceOpenedListener"))
            {
                Debug.Log(">>> Ok: Unity found the class in the DEX");
                OpenAvailablePorts();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError(">>> ERROR: Unity could not find the class: " + e.Message);
        }

    }

    void Update(){
        int currentSystemCount = _probe.PortCount;
        IsDeviceConnected=currentSystemCount>0;
        if (ConnectivityIndicator){
            ConnectivityIndicator.SetActive(IsDeviceConnected);
        }
        if (_ports.Count != currentSystemCount)
        {
            List<string> currentOnlineDeviceNames = new List<string>();
            for (int i = 0; i < currentSystemCount; i++)
            {
                currentOnlineDeviceNames.Add(_probe.GetPortName(i));
            }
            foreach (var activePort in _ports)
            {
                if (!currentOnlineDeviceNames.Contains(activePort.name))
                {
                    string msg = $"Device disconnected: {activePort.name}";
                    AddLog(msg);
                    if (PortInfo) PortInfo.text = msg;
                }
            }
            CloseAllPorts();
            OpenAvailablePorts();
        }

        if (!_useCallback)
            foreach (var p in _ports) PollPort(p.device, p.name);
    }

    #region MIDI message callback
    void OnMessageReceived(ReadOnlySpan<byte> msg, string name)
    {
        var status = (byte)(msg[0] >> 4);
        var channel = (byte)(msg[0] & 0xf);
        var note = msg.Length > 1 ? msg[1] : 0;
        var value = msg.Length > 2 ? msg[2] : 0;

        var text = status switch
        {
            0x8 => $"Note-Off {note}",
            0x9 => msg[2] > 0 ? $"Note-On {note} ({value})" : $"Note-Off {note}",
            0xa => $"Aftertouch {note} ({value})",
            0xb => $"CC {note} ({value})",
            0xe => $"Pitch-Bend {(value * 128 + note) / 16383.0f}",
            _ => null
        };

        if (text != null) AddLog($"{name} ch:{channel} {text}");
        if (LastNote){
            LastNote.text = $"{name} ch:{channel} {text}";
        }
    }
    #endregion

    #region MIDI message polling
    unsafe void PollPort(MidiIn dev, string name)
    {
        if (dev == null) return;
        var buffer = (Span<byte>)(stackalloc byte[32]);
        double time;
        while (true)
        {
            var read = dev.GetMessage(buffer, out time);
            if (read.Length == 0) return;
            OnMessageReceived(read, name);
        }
    }
    #endregion

    #region MIDI port open/close

    List<(MidiIn device, string name)> _ports = new List<(MidiIn, string)>();

    void OpenAvailablePorts()
    {
        for (var i = 0; i < _probe.PortCount; i++)
        {
            var name = _probe.GetPortName(i);
            if (!Util.IsValidPort(name))
            {
                _ports.Add((null, name));
                continue;
            }

            var dev = MidiIn.Create();
            if (_useCallback)
                dev.MessageReceived = (t, msg) => OnMessageReceived(msg, name);
            dev.ErrorReceived = (t, msg) => OnError(name, t, msg);
            dev.OpenPort(i);

            _ports.Add((dev, name));
            AddLog($"Port opened: {name}");
            if (PortInfo)
            {
                PortInfo.text = $"Port opened: {name}";
            }
        }
    }

    void CloseAllPorts()
    {
        foreach (var p in _ports) p.device?.Dispose();
        _ports.Clear();
    }

    void OnError(string name, ErrorType type, string message)
      => AddLog($"[{name}] Error {type}: {message}");

    #endregion

    #region Logging
    [CreateProperty] public string InfoText => string.Join("\n", _logLines);

    void AddLog(string line)
    {
        Debug.Log(line);
        _logLines.Enqueue(line);
        string temp;
        while (_logLines.Count > 100) _logLines.TryDequeue(out temp);
    }

    #endregion
}
