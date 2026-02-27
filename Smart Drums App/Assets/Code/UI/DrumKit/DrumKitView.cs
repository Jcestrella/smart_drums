using System.Collections.Generic;
using UnityEngine;

public class DrumKitView : MonoBehaviour
{
    [SerializeField] private DrumPieceView piecePrefab;

    private readonly Dictionary<DrumPadType, DrumPieceView> _pieces = new();

    public void Build(DrumKitLayoutSO layout)
    {
        Clear();

        foreach (var p in layout.pieces)
        {
            var piece = Instantiate(piecePrefab, transform);
            var rt = piece.GetComponent<RectTransform>();

            rt.anchoredPosition = p.anchoredPosition;
            rt.sizeDelta = p.size;

            piece.Setup(p.sprite, p.padType);
            _pieces.Add(p.padType, piece);
        }
    }

    /// <summary>
    /// Call this when a drum is hit (MIDI)
    /// </summary>
    public void HitPiece(DrumPadType padType)
    {
        if (_pieces.TryGetValue(padType, out var piece))
            piece.OnHit();
    }

    void OnEnable()
    {
        if (DrumMappingController.Instance == null) return;

        DrumMappingController.Instance.OnMappingStarted += LockExcept;
        DrumMappingController.Instance.OnPadMapped += OnPadMapped;
        DrumMappingController.Instance.OnPadMapped += UnlockAll;
        DrumMappingController.Instance.OnPadUnmapped += OnPadUnmapped;
        DrumMappingController.Instance.OnMappingCancelled += UnlockAllOnCancel;
    }

    void OnDisable()
    {
        if (DrumMappingController.Instance == null) return;

        DrumMappingController.Instance.OnMappingStarted -= LockExcept;
        DrumMappingController.Instance.OnPadMapped -= OnPadMapped;
        DrumMappingController.Instance.OnPadMapped -= UnlockAll;
        DrumMappingController.Instance.OnPadUnmapped -= OnPadUnmapped;
        DrumMappingController.Instance.OnMappingCancelled -= UnlockAllOnCancel;
    }

    private void OnPadMapped(DrumPadType pad)
    {
        if (_pieces.TryGetValue(pad, out var piece))
            piece.SetMapped();
    }
    
    void OnPadUnmapped(DrumPadType pad)
    {
        if (_pieces.TryGetValue(pad, out var piece))
        {
            piece.ResetMapping();
        }
    }

    private void LockExcept(DrumPadType pad)
    {
        foreach (var kv in _pieces)
            kv.Value.SetInteractable(kv.Key == pad);
    }

    private void UnlockAll(DrumPadType _)
    {
        foreach (var piece in _pieces.Values)
            piece.SetInteractable(true);
    }
    
    void UnlockAllOnCancel()
    {
        UnlockAll(default);
    }

    private void Clear()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        _pieces.Clear();
    }

    public void ResetAll()
    {
        foreach (var piece in _pieces.Values)
            piece.ResetMapping();
    }
    
    public void ApplyMappings()
    {
        foreach (var kv in _pieces)
        {
            var pad = kv.Key;
            var piece = kv.Value;

            if (DrumMappingRepository.TryGetNoteByPad(pad, out _))
            {
                piece.SetMapped();
            }
        }
    }

    public void SetAllMapped()
    {
        foreach (var piece in _pieces.Values)
            piece.SetMapped();
    }
    
    public void SetInteractable(bool value)
    {
        foreach (var piece in _pieces.Values)
            piece.SetInteractable(value);
    }

    public Transform GetPadTransform(DrumPadType padType)
    {
        if (_pieces.TryGetValue(padType, out var piece))
            return piece.transform;

        return null;
    }

    #region Workout
    public void WorkoutHit(DrumPadType padType)
    {
        if (_pieces.TryGetValue(padType, out var piece))
        {
            piece.OnWorkoutHit();
        }
    }
    
    public void EnterWorkoutMode()
    {
        foreach (var piece in _pieces.Values)
        {
            piece.SetWorkoutMode();
        }
    }
    #endregion
}
