using System.Collections;
using UnityEngine;

public class UIScreen : MonoBehaviour
{
    public virtual void Show()
    {
        gameObject.SetActive(true);
        StartCoroutine(FadeIn());
    }
    
    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }

    IEnumerator FadeIn()
    {
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        
        for (float t = 0; t < 0.3f; t += Time.deltaTime)
        {
            canvasGroup.alpha = t / 0.3f;
            yield return null;
        }
        
        canvasGroup.alpha = 1;
    }
}
