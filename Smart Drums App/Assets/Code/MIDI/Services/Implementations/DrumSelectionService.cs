using UnityEngine;

public class DrumSelectionService : IDrumSelectionService
{
    private readonly DrumKitRegistry _kitRegistry;
    private readonly IDrumSelectionPersistence _persistence;

    public DrumSelectionService(DrumKitRegistry kitRegistry, IDrumSelectionPersistence persistence)
    {
        _kitRegistry = kitRegistry;
        _persistence = persistence;
    }

    public DrumSelectionResult ResolveSelection(ModuleResolutionResult moduleResult, string deviceName)
    {
        // CASE 1: Module recognized
        if (moduleResult.IsRecognized)
        {
            var savedKitId = _persistence.GetSavedKitIdForModule(moduleResult.ModuleType);

            if (!string.IsNullOrEmpty(savedKitId))
            {
                var savedKit = _kitRegistry.GetKitByID(savedKitId);

                if (savedKit != null)
                    return DrumSelectionResult.Auto(savedKit);
            }

            var kitsForModule = _kitRegistry.GetKitByModule(moduleResult.ModuleType);

            return kitsForModule.Count == 1
                ? DrumSelectionResult.Auto(kitsForModule[0])
                : DrumSelectionResult.RequireSelection(kitsForModule);
        }

        // CASE 2: Module not recognized
        var savedDeviceKitId = _persistence.GetSavedKitIdForDevice(deviceName);

        if (!string.IsNullOrEmpty(savedDeviceKitId))
        {
            var savedKit = _kitRegistry.GetKitByID(savedDeviceKitId);
            if (savedKit != null)
                return DrumSelectionResult.Auto(savedKit);
        }

        return DrumSelectionResult.RequireSelection(_kitRegistry.GetAllKits());
    }

    public void PersistSelection(ModuleResolutionResult moduleResult, string deviceName, DrumKitDefinition selectedKit)
    {
        if (moduleResult.IsRecognized)
        {
            _persistence.SaveKitIdForModule(moduleResult.ModuleType, selectedKit.id);
        }
        else
        {
            _persistence.SaveKitIdForDevice(deviceName, selectedKit.id);
        }
    }
}