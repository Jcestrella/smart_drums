using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "DrumModuleRegistry", menuName = "SDA/MIDI/Drum Module Registry")]
public class DrumModuleRegistry : ScriptableObject
{
    public List<DrumModuleDefinition> modules;

    public DrumModuleDefinition FindMatchingModule(string deviceName)
    {
        Debug.Log("Searching for " + deviceName);
        Debug.Log("Modules found: " + modules.Count);
        return modules?.FirstOrDefault(module => module != null && module.Matches(deviceName));
    }
}
