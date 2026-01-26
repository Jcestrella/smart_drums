using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginUIController : MonoBehaviour
{
    private const float LOGIN_DELAY_SECONDS = 1.5f;
    
    [Header("Modal")]
    [SerializeField] private GameObject modalDialog;
    
    [Header("Login Button")]
    [SerializeField] Button loginButton;
    [SerializeField] TMP_Text loginButtonText;
    [SerializeField] GameObject loginButtonSpinner;
    [SerializeField] UIFlowController flowController;
    
    void Start()
    {
        modalDialog.SetActive(false);
        loginButtonSpinner.SetActive(false);
    }

    public void OnLoginClicked()
    {
        modalDialog.SetActive(true);
    }

    public void OnModalNextClicked()
    {
        modalDialog.SetActive(false);
        StartCoroutine(FakeLogin());
    }

    IEnumerator FakeLogin()
    {
        loginButton.interactable = false;
        loginButtonText.gameObject.SetActive(false);
        loginButtonSpinner.SetActive(true);
        
        yield return new WaitForSeconds(LOGIN_DELAY_SECONDS);
        
        loginButtonSpinner.SetActive(false);
        loginButtonText.gameObject.SetActive(true);
        loginButton.interactable = true;
        
        flowController.ShowMainMenu();
    }
}
