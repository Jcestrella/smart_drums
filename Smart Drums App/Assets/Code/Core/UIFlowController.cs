using UnityEngine;

public class UIFlowController : MonoBehaviour
{
    [SerializeField] private UIScreen loginScreen;
    [SerializeField] private UIScreen mainMenuScreen;
    [SerializeField] private UIScreen connectVDrumScreen;
    
    public void ShowMainMenu()
    {
        loginScreen.Hide();
        connectVDrumScreen.Hide();
        mainMenuScreen.Show();
    }
    
    public void ShowConnectVDrum()
    {
        mainMenuScreen.Hide();
        connectVDrumScreen.Show();
    }
}
