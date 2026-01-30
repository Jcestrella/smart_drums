using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginUIController : MonoBehaviour
{
    private const float LoginDelaySeconds = 1.5f;
    
    [Header("Modal")]
    [SerializeField] private GameObject modalDialog;
    
    [Header("Login Button")]
    [SerializeField] private Button loginButton;
    [SerializeField] private TMP_Text loginButtonText;
    [SerializeField] private GameObject loginButtonSpinner;
    [SerializeField] private UIFlowController flowController;

    private void Start()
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

    private IEnumerator FakeLogin()
    {
        loginButton.interactable = false;
        loginButtonText.gameObject.SetActive(false);
        loginButtonSpinner.SetActive(true);
        
        yield return new WaitForSeconds(LoginDelaySeconds);
        
        loginButtonSpinner.SetActive(false);
        loginButtonText.gameObject.SetActive(true);
        loginButton.interactable = true;
        
        flowController.ShowMainMenu();
    }
}
