using UnityEngine;

public class ConnectVDrumScreen : UIScreen
{
    [SerializeField] private DrumKitView drumKitView;
    [SerializeField] private DrumKitLayoutSO defaultLayout;
    
    public override void Show()
    {
        float dpi = Screen.dpi == 0 ? 160 : Screen.dpi;
        float widthDp = Screen.width / (dpi / 160f);
        float heightDp = Screen.height / (dpi / 160f);

        bool isTablet = Mathf.Min(widthDp, heightDp) >= 600;

        if (isTablet)
        {
            ScreenOrientationHelper.AllowAll();
        }
        else
        {
            ScreenOrientationHelper.LandscapeOnly();
        }
        
        gameObject.SetActive(true);
        drumKitView.Build(defaultLayout);
    }

    public override void Hide()
    {
        ScreenOrientationHelper.AllowAll();

        gameObject.SetActive(false);
    }
}
