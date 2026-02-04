using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DrumPieceView : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Button button;
    
    [Header("Colors")]
    [SerializeField] private Color normalColor;
    [SerializeField] private Color mappedColor;
    
    [Header("Hit Feedback")]
    [SerializeField] private float flashAlpha = 0.4f;
    [SerializeField] private float flashDuration = 0.15f;
    
    [Header("Label")]
    [SerializeField] private TMPro.TextMeshProUGUI label;
    [SerializeField] private Color labelNormalColor;
    [SerializeField] private Color labelMappedColor;
    
    [Header("Workout")]
    [SerializeField] private float hitHoldTime = 0.12f;
    private Coroutine _workoutRoutine;

    private DrumPadType _padType;
    
    private bool _isMapped;
    private Coroutine _flashRoutine;

    void Awake()
    {
        if (button == null)
            Debug.LogError("Button not assigned in DrumPieceView", this);

        button.onClick.AddListener(OnClick);
    }
    
    public void Setup(Sprite sprite, DrumPadType padType)
    {
        _padType = padType;
        icon.sprite = sprite;
        icon.color = normalColor;
        _isMapped = false;

        if (!label) return;
        label.text = DrumPadLabels.Get(padType);
        label.color = labelNormalColor;
    }
    
    /// <summary>
    /// Called when this drum is hit (click or MIDI)
    /// </summary>
    public void OnHit()
    {
        if (!_isMapped)
            return;

        PlayHitFeedback();
    }
    
    public void SetMapped()
    {
        _isMapped = true;
        icon.color = mappedColor;
        
        if (label)
            label.color = labelMappedColor;
    }

    private void PlayHitFeedback()
    {
        if (_flashRoutine != null)
            StopCoroutine(_flashRoutine);

        _flashRoutine = StartCoroutine(Flash());
    }
    
    private IEnumerator Flash()
    {
        Color c = icon.color;

        c.a = flashAlpha;
        icon.color = c;

        yield return new WaitForSeconds(flashDuration);

        c.a = 1f;
        icon.color = c;
    }

    public void OnClick()
    {
        DrumMappingController.Instance.StartMapping(_padType);
    }
    
    public void SetInteractable(bool value)
    {
        if (button)
            button.interactable = value;
    }
    
    public void ResetMapping()
    {
        _isMapped = false;
        icon.color = normalColor;
        
        if (label)
            label.color = labelNormalColor;
    }

    #region Workout
    public void OnWorkoutHit()
    {
        if (_workoutRoutine != null)
            StopCoroutine(_workoutRoutine);

        _workoutRoutine = StartCoroutine(WorkoutHitRoutine());
    }
    
    private IEnumerator WorkoutHitRoutine()
    {
        icon.color = mappedColor;
        yield return new WaitForSeconds(hitHoldTime);
        icon.color = normalColor;
    }
    
    public void SetWorkoutMode()
    {
        icon.color = normalColor;
    }
    #endregion
}
