using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "SDA/MIDI/Drum Kit Registry")]
public class DrumKitRegistry : ScriptableObject
{
    public List<DrumKitDefinition> kits;

    public List<DrumKitDefinition> GetKitByModule(DrumModuleType moduleType)
    {
        return kits.Where(d => d.moduleType == moduleType).ToList();
    }

    public DrumKitDefinition GetKitByID(string id)
    {
        return kits.FirstOrDefault(d => d.id == id);
    }
    
    public List<DrumKitDefinition> GetAllKits()
    {
        return new List<DrumKitDefinition>(kits);
    }
}
