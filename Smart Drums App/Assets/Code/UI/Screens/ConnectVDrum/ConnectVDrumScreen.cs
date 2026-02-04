using UnityEngine;

public class ConnectVDrumScreen : UIScreen
{
    [Header("Drum Kit")]
    [SerializeField] private DrumKitView drumKitView;
    [SerializeField] private DrumKitLayoutSO defaultLayout;
    
    [Header("Mapping Dialog")]
    [SerializeField] private GameObject mappingDialog;
    
    public override void Show()
    {
        ScreenOrientationHelper.SetOrientationBasedOnDeviceType();
        
        gameObject.SetActive(true);
        
        DrumMappingRepository.Load();
        drumKitView.Build(defaultLayout);
        drumKitView.ApplyMappings();
    }

    public override void Hide()
    {
        ScreenOrientationHelper.AllowAll();

        gameObject.SetActive(false);
    }
    
    void OnEnable()
    {
        if (DrumMappingController.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn += OnMidiNoteReceived;
        
        if (DrumMappingController.Instance == null) return;

        DrumMappingController.Instance.OnMappingStarted += ShowDialog;
        DrumMappingController.Instance.OnPadMapped += HideDialog;
        DrumMappingController.Instance.OnMappingCancelled += HideDialogCancelled;
    }
    
    void OnDisable()
    {
        if (MidiDeviceManager.Instance != null)
            MidiDeviceManager.Instance.OnNoteOn -= OnMidiNoteReceived;
        
        if (DrumMappingController.Instance == null) return;

        DrumMappingController.Instance.OnMappingStarted -= ShowDialog;
        DrumMappingController.Instance.OnPadMapped -= HideDialog;
        DrumMappingController.Instance.OnMappingCancelled -= HideDialogCancelled;
    }
    
    void OnMidiNoteReceived(int note, int velocity)
    {
        if (DrumMappingController.Instance != null &&
            DrumMappingController.Instance.IsMapping)
            return;
        
        if (DrumMappingRepository.TryGetPadByNote(note, out var pad))
        {
            drumKitView.HitPiece(pad);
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
