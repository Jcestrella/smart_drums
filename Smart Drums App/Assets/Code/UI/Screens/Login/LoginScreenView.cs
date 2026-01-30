using UnityEngine;
using System.Collections;

public class LoginScreenView : UIScreen
{
    [SerializeField] private CanvasGroup contentGroup;
    [SerializeField] private float fadeOutDuration = 0.25f;
    [SerializeField] private float fadeInDuration = 0.35f;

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

    private IEnumerator FadeIn()
    {
        float elapsed = 0f;

        contentGroup.alpha = 0f;
        contentGroup.interactable = false;
        contentGroup.blocksRaycasts = false;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeInDuration);
            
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

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeOutDuration;
            contentGroup.alpha = 1f - t;
            yield return null;
        }

        contentGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}