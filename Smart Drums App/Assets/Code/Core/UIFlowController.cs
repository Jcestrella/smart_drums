using UnityEngine;

public class UIFlowController : MonoBehaviour
{
    [SerializeField] private UIScreen loginScreen;
    [SerializeField] private UIScreen mainMenuScreen;
    [SerializeField] private UIScreen connectVDrumScreen;
    [SerializeField] private UIScreen workoutScreen;
    
    private UIScreen _currentScreen;

    void OnEnable()
    {
        ApiManager.OnForcedLogout += HandleForcedLogout;
    }

    void OnDisable()
    {
        ApiManager.OnForcedLogout -= HandleForcedLogout;
    }

    private void HandleForcedLogout()
    {
        ShowLogin();
    }
    
    void Show(UIScreen next)
    {
        if (_currentScreen == next)
            return;

        if (_currentScreen)
            _currentScreen.Hide();

        _currentScreen = next;
        _currentScreen.Show();
    }

    public void ShowLogin()
    {
        Show(loginScreen);
    }
    
    public void ShowMainMenu()
    {
        Show(mainMenuScreen);
    }
    
    public void ShowConnectVDrum()
    {
        Show(connectVDrumScreen);
    }

    public void StartWorkout()
    {
        Show(workoutScreen);
    }
}
