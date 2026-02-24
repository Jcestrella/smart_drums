using UnityEngine;

[CreateAssetMenu(menuName = "SDA/MIDI/Drum Kit Definition")]
public class DrumKitDefinition : ScriptableObject
{
    [Header("Identity")]
    public string id;
    public string displayName;
    
    [Header("Module")]
    public DrumModuleType moduleType;

    [Header("Layout")] 
    [SerializeField]
    private DrumKitLayoutSO layout;
    public DrumKitLayoutSO Layout => layout;
}
