using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginUIController : MonoBehaviour
{
    private const float LoginDelaySeconds = 1.5f;
    
    [Header("Modal")]
    [SerializeField] private GameObject modalDialog;
    
    [Header("Login Form")]
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;
    
    [SerializeField] private TMP_Text errorText;
    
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
        errorText.text = string.Empty;
        
        string email = emailInput.text.Trim();
        string password = passwordInput.text.Trim();

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ShowError(AuthMessages.EmailOrPasswordRequired);
            return;
        }
        
        SetLoading(true);
        
        LoginRequest request = new LoginRequest
        {
            email = email,
            password = password
        };
        
        ApiManager.Instance.SendRequest<LoginResponse>(ApiEndpoints.Login, "POST", request, OnLoginSuccess, OnLoginError);
    }

    private void OnLoginSuccess(LoginResponse response)
    {
        SetLoading(false);
        
        SessionManager.SetSession(response.idToken, response.refreshToken);
        flowController.ShowMainMenu();
    }

    private void OnLoginError(string error)
    {
        SetLoading(false);
        Debug.LogError(error);

        if (error.Contains(ApiErrorCodes.UserNotFound))
        {
            ShowError(AuthMessages.UserNotFound);
        }
        else if (error.Contains(ApiErrorCodes.Unauthorized))
        {
            ShowError(AuthMessages.InvalidCredentials);
        }
        else
        {
            ShowError(AuthMessages.UnexpectedError);
        }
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

    private void SetLoading(bool isLoading)
    {
        loginButtonText.gameObject.SetActive(!isLoading);
        loginButtonSpinner.SetActive(isLoading);
        loginButton.interactable = !isLoading;
    }

    private void ShowError(string message)
    {
        errorText.text = message;
    }
}
