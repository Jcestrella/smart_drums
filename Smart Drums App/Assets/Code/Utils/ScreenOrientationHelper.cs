using UnityEngine;

public static class ScreenOrientationHelper
{
    private const float DefaultDPI = 160f;
    private const float TabletMinSizeDp = 600f;
    
    public static void AllowAll()
    {
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = true;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;

        Screen.orientation = ScreenOrientation.AutoRotation;
    }
    
    public static void LandscapeOnly()
    {
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;

        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Screen.orientation = ScreenOrientation.AutoRotation;
    }
    
    public static void SetOrientationBasedOnDeviceType()
    {
        float dpi = Screen.dpi == 0 ? DefaultDPI : Screen.dpi;
        float widthDp = Screen.width / (dpi / DefaultDPI);
        float heightDp = Screen.height / (dpi / DefaultDPI);

        bool isTablet = Mathf.Min(widthDp, heightDp) >= TabletMinSizeDp;

        if (isTablet)
        {
            AllowAll();
        }
        else
        {
            LandscapeOnly();
        }
    }
}
