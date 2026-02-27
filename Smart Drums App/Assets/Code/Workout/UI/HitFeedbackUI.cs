using System.Collections;
using TMPro;
using UnityEngine;

public class HitFeedbackUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;

    public void Show(string message, Color color)
    {
        text.text = message;
        text.color = new Color(color.r, color.g, color.b, 0.5f);
        StartCoroutine(Animate(color));
    }

    private IEnumerator Animate(Color baseColor)
    {
        float duration = 0.4f;

        float t = 0;

        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / duration);
            
            text.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
            transform.localScale = Vector3.Lerp(Vector3.one * 1.1f, Vector3.one, t / duration);
            
            yield return null;
        }
        
        Destroy(gameObject);
    }
}
