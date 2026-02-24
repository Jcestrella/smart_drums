using UnityEngine;

public class ConnectVDrumScreen : UIScreen
{
    [Header("Drum Kit")]
    [SerializeField] private DrumKitView drumKitView;
    [SerializeField] private DrumKitLayoutSO defaultLayout;
    
    [Header("Drum Selection Dialog")]
    [SerializeField] private DrumSelectionDialog drumSelectionDialog;
    
    [Header("Mapping Dialog")]
    [SerializeField] private GameObject mappingDialog;
    
    private DrumConnectionOrchestrator _orchestrator;
    
    public override void Show()
    {
        ScreenOrientationHelper.SetOrientationBasedOnDeviceType();
        
        gameObject.SetActive(true);
    }

    public override void Hide()
    {
        ScreenOrientationHelper.AllowAll();

        gameObject.SetActive(false);
    }
    
    void Awake()
    {
        _orchestrator = AppBootstrapper.Instance.Orchestrator;
        Debug.Log("Connect screen orchestrator assigned in Awake: " + (_orchestrator != null));
    }
    
    void OnEnable()
    {
        Debug.Log("Connect screen orchestrator: " + (_orchestrator != null));
        if (_orchestrator != null)
        {
            _orchestrator.OnDrumSelectionRequired += HandleDrumSelectionRequired;
            _orchestrator.OnDrumReady += HandleDrumReady;
            
            // Sync state
            var currentKit = _orchestrator.GetCurrentKit();

            if (currentKit != null)
            {
                Debug.Log("Current kit: " + currentKit.displayName);
                HandleDrumReady(currentKit);
            }
            else
            {
                var pending = _orchestrator.GetPendingSelection();
                if (pending != null)
                {
                    HandleDrumSelectionRequired(pending);
                }
            }
        }
        
        if (DrumMappingController.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn += OnMidiNoteReceived;
        
        if (DrumMappingController.Instance == null) return;

        DrumMappingController.Instance.OnMappingStarted += ShowDialog;
        DrumMappingController.Instance.OnPadMapped += HideDialog;
        DrumMappingController.Instance.OnMappingCancelled += HideDialogCancelled;
    }
    
    void OnDisable()
    {
        if (_orchestrator != null)
        {
            _orchestrator.OnDrumSelectionRequired -= HandleDrumSelectionRequired;
            _orchestrator.OnDrumReady -= HandleDrumReady;
        }
        
        if (MidiDeviceManager.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn -= OnMidiNoteReceived;
        
        if (DrumMappingController.Instance == null) return;

        DrumMappingController.Instance.OnMappingStarted -= ShowDialog;
        DrumMappingController.Instance.OnPadMapped -= HideDialog;
        DrumMappingController.Instance.OnMappingCancelled -= HideDialogCancelled;
    }
    
    void HandleDrumSelectionRequired(DrumSelectionResult result)
    {
        Debug.Log("Candidate count: " + result.CandidateKits.Count);

        foreach (var kit in result.CandidateKits)
        {
            Debug.Log("KIT: " + kit.displayName);
        }
        
        drumSelectionDialog.Show(
            result.CandidateKits,
            OnDrumSelected
        );
    }

    void HandleDrumReady(DrumKitDefinition kit)
    {
        Debug.Log("Drum ready: " + kit.displayName);
        
        var layoutToUse = kit.Layout != null ? kit.Layout : defaultLayout;
        
        drumKitView.Build(layoutToUse);
        drumKitView.SetAllMapped();
        
        drumSelectionDialog.Hide();
    }

    public void OnDrumSelected(DrumKitDefinition selectedKit)
    {
        _orchestrator.ConfirmUserSelection(selectedKit);
    }
    
    void OnMidiNoteReceived(int note, int velocity)
    {
        Debug.Log("Note received: " + note);
        if (DrumMappingController.Instance != null &&
            DrumMappingController.Instance.IsMapping)
            return;
        
        if (DrumNoteResolver.TryResolve(note, out var pad))
        {
            Debug.Log("RESOLVED PAD: " + pad);
            drumKitView.HitPiece(pad);
        }
        else
        {
            Debug.Log("NO PAD FOUND FOR NOTE: " + note);
        }
    }
    
    void ShowDialog(DrumPadType pad)
    {
        mappingDialog.SetActive(true);
    }

    void HideDialog(DrumPadType _)
    {
        mappingDialog.SetActive(false);
    }
    
    void HideDialogCancelled()
    {
        mappingDialog.SetActive(false);
    }
    
    public void OnCancelMappingClicked()
    {
        DrumMappingController.Instance.CancelMapping();
    }
    
    public void OnResetMappingsClicked()
    {
        DrumMappingRepository.ClearAll();
        drumKitView.ResetAll();
    }
}
