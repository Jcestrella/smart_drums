using UnityEngine;

public class MainMenuScreen : UIScreen
{
    [SerializeField] private GameObject noConnectedDialog;
    [SerializeField] private UIFlowController flowController;

    public override void Show()
    {
        ScreenOrientationHelper.AllowAll();
        gameObject.SetActive(true);
    }

    public override void Hide()
    {
        gameObject.SetActive(false);
    }

    public void StartWorkoutPressed()
    {
        if(MidiDeviceManager.Instance.IsDeviceConnected){
            flowController.StartWorkout();
        }else{
            noConnectedDialog.SetActive(true);
        }
    }

    public void OnNoConnectedDialogOkClicked(){
        noConnectedDialog.SetActive(false);
    }

}