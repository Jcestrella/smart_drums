using UnityEngine;

public class ConnectVDrumScreen : UIScreen
{
    [SerializeField] private DrumKitView drumKitView;
    [SerializeField] private DrumKitLayoutSO defaultLayout;
    
    public override void Show()
    {
        ScreenOrientationHelper.SetOrientationBasedOnDeviceType();
        
        gameObject.SetActive(true);
        drumKitView.Build(defaultLayout);
    }

    public override void Hide()
    {
        ScreenOrientationHelper.AllowAll();

        gameObject.SetActive(false);
    }
}
