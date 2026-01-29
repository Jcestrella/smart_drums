using UnityEngine;
 
public class StartWorkout : UIScreen{
    [SerializeField] private MidiDeviceManager midiDeviceManager;
    //[SerializeField] private DrumKitLayoutSO defaultLayout;

    public override void Show(){
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        if (midiDeviceManager.IsDeviceConnected)
        {

        }
        gameObject.SetActive(true);
        //drumKitView.Build(defaultLayout);
    }

    public override void Hide()    {
        Screen.orientation = ScreenOrientation.Portrait;
        gameObject.SetActive(false);
    }
}