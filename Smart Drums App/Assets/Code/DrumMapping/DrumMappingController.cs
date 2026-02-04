using System;
using UnityEngine;

public class DrumMappingController : MonoBehaviour
{
    public static DrumMappingController Instance { get; private set; }

    public event Action<DrumPadType> OnPadMapped;
    public event Action<DrumPadType> OnMappingStarted;
    public event Action OnMappingCancelled;
    public event Action<DrumPadType> OnPadUnmapped;
    
    private MappingState _state = MappingState.Idle;
    private DrumPadType _currentPad;
    
    public bool IsMapping => _state == MappingState.WaitingForHit;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
    }
    
    void Start()
    {
        TrySubscribe();
    }

    void OnEnable()
    {
        TrySubscribe();
    }

    void OnDisable()
    {
        if (MidiDeviceManager.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn -= OnMidiNoteReceived;
    }
    
    void TrySubscribe()
    {
        if (MidiDeviceManager.Instance == null)
        {
            Debug.LogWarning("MidiDeviceManager not ready yet");
            return;
        }

        MidiDeviceManager.Instance.OnNoteOn -= OnMidiNoteReceived; // safety
        MidiDeviceManager.Instance.OnNoteOn += OnMidiNoteReceived;
    }

    public void StartMapping(DrumPadType pad)
    {
        if (_state != MappingState.Idle)
            return;
        
        _currentPad = pad;
        _state = MappingState.WaitingForHit;

        OnMappingStarted?.Invoke(pad);
        
        Debug.Log($"Waiting for hit on physical drum for {pad}");
    }

    void OnMidiNoteReceived(int note, int velocity)
    {
        if (_state != MappingState.WaitingForHit)
            return;
        
        if (DrumMappingRepository.TryGetPadByNote(note, out var oldPad))
        {
            if (oldPad != _currentPad)
            {
                DrumMappingRepository.Remove(oldPad);
                OnPadUnmapped?.Invoke(oldPad);
                
                Debug.Log($"Removed previous mapping: {oldPad}");
            }
        }

        DrumMappingRepository.Save(_currentPad, note);

        _state = MappingState.Idle;

        OnPadMapped?.Invoke(_currentPad);

        Debug.Log($"Mapped {_currentPad} to MIDI note {note}");
    }
    
    public void CancelMapping()
    {
        if (_state != MappingState.WaitingForHit)
            return;

        _state = MappingState.Idle;
        Debug.Log("Mapping cancelled");

        OnMappingCancelled?.Invoke();
    }
}