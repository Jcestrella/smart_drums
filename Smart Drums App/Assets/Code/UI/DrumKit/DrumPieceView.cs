using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DrumPieceView : MonoBehaviour
{
    [SerializeField] private Image icon;
    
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

    private string pieceId;
    
    private bool isMapped;
    private Coroutine flashRoutine;

    public void Setup(Sprite sprite, string id)
    {
        pieceId = id;
        icon.sprite = sprite;
        icon.color = normalColor;
        isMapped = false;

        if (!label) return;
        label.text = id;
        label.color = labelNormalColor;
    }
    
    /// <summary>
    /// Called when this drum is hit (click or MIDI)
    /// </summary>
    public void OnHit()
    {
        if (!isMapped)
        {
            Map();
        }
        else
        {
            PlayHitFeedback();
        }
    }
    
    private void Map()
    {
        isMapped = true;
        icon.color = mappedColor;
        
        if (label)
            label.color = labelMappedColor;
    }

    private void PlayHitFeedback()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(Flash());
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
        OnHit();
    }
    
    public void ResetMapping()
    {
        isMapped = false;
        icon.color = normalColor;
        
        if (label)
            label.color = labelNormalColor;
    }
}
