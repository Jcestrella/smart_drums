using UnityEngine;

public class DrumSelectionPersistenceService : IDrumSelectionPersistence
{
    private const string ModuleKeyPrefix = "DrumSelection_Module_";
    private const string DeviceKeyPrefix = "DrumSelection_Device_";

    public string GetSavedKitIdForModule(DrumModuleType moduleType)
    {
        return PlayerPrefs.GetString(ModuleKeyPrefix + moduleType, string.Empty);
    }

    public void SaveKitIdForModule(DrumModuleType moduleType, string kitId)
    {
        PlayerPrefs.SetString(ModuleKeyPrefix + moduleType, kitId);
        PlayerPrefs.Save();
    }

    public string GetSavedKitIdForDevice(string deviceName)
    {
        return PlayerPrefs.GetString(DeviceKeyPrefix + deviceName, string.Empty);
    }

    public void SaveKitIdForDevice(string deviceName, string kitId)
    {
        PlayerPrefs.SetString(DeviceKeyPrefix + deviceName, kitId);
        PlayerPrefs.Save();
    }
}