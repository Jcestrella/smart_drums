using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "SDA/MIDI/Drum Module")]
public class DrumModuleDefinition : ScriptableObject
{
    [Header("Identity")] public DrumModuleType moduleType;

    [Tooltip("Strings that may appear in the MIDI device name.")]
    public List<string> deviceNameMatchers;

    public bool Matches(string deviceName)
    {
        Debug.Log("Searching for matches " + deviceName);
        if (string.IsNullOrEmpty(deviceName))
            return false;
        
        Debug.Log(deviceName);
        
        return deviceNameMatchers.Any(matcher =>
            !string.IsNullOrEmpty(matcher) && deviceName.ToLower().Contains(matcher.ToLower()));
    }
}