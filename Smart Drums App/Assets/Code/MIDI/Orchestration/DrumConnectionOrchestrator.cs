using System;
using UnityEngine;

public class DrumConnectionOrchestrator
{
    private readonly MidiDeviceManager _midiDeviceManager;
    private readonly IModuleResolver _moduleResolver;
    private readonly IDrumSelectionService _selectionService;

    public event Action<DrumKitDefinition> OnDrumReady;
    public event Action<DrumSelectionResult> OnDrumSelectionRequired;

    private DrumKitDefinition _currentKit;
    private ModuleResolutionResult _currentModuleResult;
    private string _currentDeviceName;
    
    private DrumSelectionResult _pendingSelection;

    public DrumConnectionOrchestrator(MidiDeviceManager midiDeviceManager, IModuleResolver moduleResolver,
        IDrumSelectionService selectionService)
    {
        _midiDeviceManager = midiDeviceManager;
        _moduleResolver = moduleResolver;
        _selectionService = selectionService;

        _midiDeviceManager.OnDeviceConnected += HandleDeviceConnected;
        _midiDeviceManager.OnDeviceDisconnected += HandleDeviceDisconnected;
    }

    private void HandleDeviceConnected(string deviceName)
    {
        Debug.Log("Device connected. Resolving module...");
        
        _currentDeviceName = deviceName;
        _currentModuleResult = _moduleResolver.Resolve(deviceName);
        Debug.Log($"Module resolved: {_currentModuleResult.ModuleType}");
        Debug.Log($"Device name: {_currentDeviceName}");
        Debug.Log($"Is recognized: {_currentModuleResult.IsRecognized}");
        var selectionResult = _selectionService.ResolveSelection(_currentModuleResult, deviceName);

        if (selectionResult.RequiresUserSelection)
        {
            Debug.Log($"User selection required.");
            _pendingSelection = selectionResult;
            OnDrumSelectionRequired?.Invoke(selectionResult);
            return;
        }
        
        SetCurrentKit(selectionResult.AutoSelectedKit);
    }

    private void HandleDeviceDisconnected()
    {
        Debug.Log("Device disconnected.");
        
        _currentKit = null;
        _currentModuleResult = null;
        _currentDeviceName = null;
    }

    public void ConfirmUserSelection(DrumKitDefinition selectedKit)
    {
        if (selectedKit == null)
            return;
        
        _selectionService.PersistSelection(_currentModuleResult, _currentDeviceName, selectedKit);
        
        SetCurrentKit(selectedKit);
    }

    private void SetCurrentKit(DrumKitDefinition kit)
    {
        _currentKit = kit;
        _pendingSelection = null;
        
        Debug.Log($"Drum ready: {kit.displayName}");
        
        OnDrumReady?.Invoke(kit);
    }

    public DrumKitDefinition GetCurrentKit()
    {
        return _currentKit;
    }
    
    public DrumSelectionResult GetPendingSelection()
    {
        return _pendingSelection;
    }
}