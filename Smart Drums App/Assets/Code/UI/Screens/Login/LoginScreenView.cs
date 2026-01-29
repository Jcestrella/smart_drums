using UnityEngine;
using System.Collections;

public class LoginScreenView : UIScreen
{
    [SerializeField] CanvasGroup contentGroup;
    [SerializeField] float FadeOutDuration = 0.25f;
    [SerializeField] float FadeInDuration = 0.35f;

    public override void Show()
    {
        ScreenOrientationHelper.AllowAll();
        gameObject.SetActive(true);
        StartCoroutine(FadeIn());
    }

    public override void Hide()
    {
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeIn()
    {
        float elapsed = 0f;

        contentGroup.alpha = 0f;
        contentGroup.interactable = false;
        contentGroup.blocksRaycasts = false;

        while (elapsed < FadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / FadeInDuration);
            
            float eased = Mathf.SmoothStep(0f, 1f, t);

            contentGroup.alpha = eased;
            yield return null;
        }

        contentGroup.alpha = 1f;
        contentGroup.interactable = true;
        contentGroup.blocksRaycasts = true;
    }

    IEnumerator FadeOut()
    {
        float elapsed = 0f;
        
        contentGroup.interactable = false;
        contentGroup.blocksRaycasts = false;

        while (elapsed < FadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / FadeOutDuration;
            contentGroup.alpha = 1f - t;
            yield return null;
        }

        contentGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}