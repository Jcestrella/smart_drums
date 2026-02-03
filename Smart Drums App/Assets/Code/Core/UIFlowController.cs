using UnityEngine;

public class UIFlowController : MonoBehaviour
{
    [SerializeField] private UIScreen loginScreen;
    [SerializeField] private UIScreen mainMenuScreen;
    [SerializeField] private UIScreen connectVDrumScreen;
    [SerializeField] private UIScreen workoutScreen;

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

    public void StartWorkout()
    {
        mainMenuScreen.Hide();
        workoutScreen.Show();
    }
}
