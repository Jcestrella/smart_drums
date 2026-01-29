public class MainMenuScreen : UIScreen
{
    public override void Show()
    {
        ScreenOrientationHelper.AllowAll();
        gameObject.SetActive(true);
    }

    public override void Hide()
    {
        gameObject.SetActive(false);
    }
}