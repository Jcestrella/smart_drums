using UnityEngine;

public static class ScreenOrientationHelper
{
    private const float DEFAULT_DPI = 160f;
    private const float TABLET_MIN_SIZE_DP = 600f;
    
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
        float dpi = Screen.dpi == 0 ? DEFAULT_DPI : Screen.dpi;
        float widthDp = Screen.width / (dpi / DEFAULT_DPI);
        float heightDp = Screen.height / (dpi / DEFAULT_DPI);

        bool isTablet = Mathf.Min(widthDp, heightDp) >= TABLET_MIN_SIZE_DP;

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
