using UnityEngine;

public class UIFlowController : MonoBehaviour
{
    [SerializeField] UIScreen loginScreen;
    [SerializeField] UIScreen mainMenuScreen;
    
    public void ShowMainMenu()
    {
        loginScreen.Hide();
        mainMenuScreen.Show();
    }
}
