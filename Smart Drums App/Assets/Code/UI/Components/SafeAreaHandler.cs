using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaHandler : MonoBehaviour
{
    private RectTransform _rectTransform;
    private Rect _lastSafeArea;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    private void Update()
    {
        if (Screen.safeArea != _lastSafeArea)
        {
            ApplySafeArea();
        }
    }

    private void ApplySafeArea()
    {
        Rect safeArea = Screen.safeArea;
        _lastSafeArea = safeArea;
        
        Vector2 min = safeArea.position;
        Vector2 max = safeArea.position + safeArea.size;
        
        min.x /= Screen.width;
        min.y /= Screen.height;
        
        max.x /= Screen.width;
        max.y /= Screen.height;
        
        _rectTransform.anchorMin = min;
        _rectTransform.anchorMax = max;
    }
}
