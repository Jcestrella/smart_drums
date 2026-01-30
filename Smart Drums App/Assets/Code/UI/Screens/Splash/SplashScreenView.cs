using System.Collections;
using UnityEngine;

public class SplashScreenView : MonoBehaviour
{
    [SerializeField] private float duration = 2f;
    [SerializeField] private LoginScreenView loginScreen;

    private void OnEnable()
    {
        ScreenOrientationHelper.AllowAll();
        
        StartCoroutine(SplashRoutine());
    }

    private IEnumerator SplashRoutine()
    {
        yield return new WaitForSeconds(duration);
        
        loginScreen.Show();
        gameObject.SetActive(false);
    }
}
