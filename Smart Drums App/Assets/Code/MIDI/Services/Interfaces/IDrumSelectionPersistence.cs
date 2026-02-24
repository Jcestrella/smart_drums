public interface IDrumSelectionPersistence
{
    string GetSavedKitIdForModule(DrumModuleType moduleType);
    void SaveKitIdForModule(DrumModuleType moduleType, string kitId);

    string GetSavedKitIdForDevice(string deviceName);
    void SaveKitIdForDevice(string deviceName, string kitId);
}
