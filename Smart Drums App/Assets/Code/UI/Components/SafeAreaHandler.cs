using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaHandler : MonoBehaviour
{
    RectTransform rectTransform;
    Rect lastSafeArea;
    
    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    void Update()
    {
        if (Screen.safeArea != lastSafeArea)
        {
            ApplySafeArea();
        }
    }
    
    void ApplySafeArea()
    {
        Rect safeArea = Screen.safeArea;
        lastSafeArea = safeArea;
        
        Vector2 min = safeArea.position;
        Vector2 max = safeArea.position + safeArea.size;
        
        min.x /= Screen.width;
        min.y /= Screen.height;
        
        max.x /= Screen.width;
        max.y /= Screen.height;
        
        rectTransform.anchorMin = min;
        rectTransform.anchorMax = max;
    }
}
