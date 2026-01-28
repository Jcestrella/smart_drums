using UnityEngine;

public class UIFlowController : MonoBehaviour
{
    [SerializeField] UIScreen loginScreen;
    [SerializeField] UIScreen mainMenuScreen;
    [SerializeField] UIScreen connectVDrumScreen;
    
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
