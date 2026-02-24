using UnityEngine;

public class ModuleResolver : IModuleResolver
{
    private readonly DrumModuleRegistry _registry;
    
    public ModuleResolver(DrumModuleRegistry registry)
    {
        _registry = registry;
    }

    public ModuleResolutionResult Resolve(string deviceName)
    {
        Debug.Log($"Trying to resolve module: {deviceName}");
        if (_registry == null)
        {
            Debug.LogError("DrumModuleRegistry is not assigned.");
            return new ModuleResolutionResult(false, DrumModuleType.Unknown);
        }
        
        var module = _registry.FindMatchingModule(deviceName);

        if (module == null)
        {
            return new ModuleResolutionResult(false, DrumModuleType.Unknown);
        }
        
        return new ModuleResolutionResult(true, module.moduleType);
    }
}
