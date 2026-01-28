using System.Collections;
using UnityEngine;

public class SplashScreenView : MonoBehaviour
{
    [SerializeField] float duration = 2f;
    [SerializeField] LoginScreenView loginScreen;

    void OnEnable()
    {
        StartCoroutine(SplashRoutine());
    }

    IEnumerator SplashRoutine()
    {
        yield return new WaitForSeconds(duration);
        
        loginScreen.Show();
        gameObject.SetActive(false);
    }
}
