using UnityEngine;

public class ConnectVDrumScreen : UIScreen
{
    [SerializeField] private DrumKitView drumKitView;
    [SerializeField] private DrumKitLayoutSO defaultLayout;
    
    public override void Show()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        gameObject.SetActive(true);
        drumKitView.Build(defaultLayout);
    }

    public override void Hide()
    {
        Screen.orientation = ScreenOrientation.Portrait;
        gameObject.SetActive(false);
    }
}
