using UnityEngine;
using TMPro;

public class BluetoothDialog : MonoBehaviour{
    [SerializeField] private GameObject cancelButton;
    [SerializeField] private GameObject okButton;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;

    public void SetDeviceName(string text){
        title.text="Paired.";
        description.text="Device "+text+" is paired.";
        okButton.SetActive(true);
        cancelButton.SetActive(false);
    }
    public void Reset(){
        this.title.text="Pairing.";
        this.description.text="Trying to connect to a Bluetooth V-Drums.";
        okButton.SetActive(false);
        cancelButton.SetActive(true);
    }

    public void Show(){
        this.gameObject.SetActive(true);
    }

    public void Hide(){
        this.gameObject.SetActive(false);
    }

    void Start(){
        this.Reset();
    }
    public void OnCancelPressed()
    {
        Hide();
        MidiBluethoothDevicesManager.Instance.OnClickCancelBluetoothScan();
    }
    
    public void OnOkPressed()
    {
        Hide();
    }
}
